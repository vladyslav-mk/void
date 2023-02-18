using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Models;
using Void.Application.Exchanges.DigiFinex.Contracts;

namespace Void.Application.Exchanges.DigiFinex;

public class DigiFinexClient : IExchangeClient
{
    private readonly IDigiFinexExchange exchange;
    private readonly IMemoryCache cache;
    private readonly IMapper mapper;

    public DigiFinexClient(IDigiFinexExchange exchange, IMemoryCache cache, IMapper mapper)
    {
        this.exchange = exchange;
        this.cache = cache;
        this.mapper = mapper;
    }

    public Task<IEnumerable<Ticker>> GetAllTickers(CancellationToken cancellationToken = default)
    {
        const string key = nameof(DigiFinexClient) + nameof(GetAllTickers);

        return cache.GetOrCreateAsync(key, async cacheEntry =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));

            var response = await exchange.GetTickerPrice(cancellationToken);
            var tickers = response.Ticker.Where(x => x.Buy.HasValue && x.Sell.HasValue);
            return mapper.Map<IEnumerable<Ticker>>(tickers);
        })!;
    }

    public Task<OrderBook?> GetOrderBook(string symbol, CancellationToken cancellationToken = default)
    {
        const string key = nameof(DigiFinexClient) + nameof(GetOrderBook);

        return cache.GetOrCreateAsync(key + symbol, async (cacheEntry) =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));

            var originalSymbol = await GetOriginalSymbol(symbol, cancellationToken);
            if (originalSymbol is null)
                return null;

            var response = await exchange.GetOrderBook(originalSymbol.Symbol, limit: 100, cancellationToken);
            return mapper.Map<OrderBook>(response);
        });
    }

    private async Task<DigiFinexSymbol?> GetOriginalSymbol(string symbol, CancellationToken cancellationToken = default)
    {
        const string key = nameof(DigiFinexClient) + nameof(GetOriginalSymbol);

        var originalSymbols = await cache.GetOrCreateAsync(key, cacheEntry =>
        {
            cacheEntry.SetPriority(CacheItemPriority.NeverRemove);

            return exchange.GetSpotTradingPairSymbol(cancellationToken);
        });

        return originalSymbols!.SymbolList.FirstOrDefault(x => $"{x.BaseAsset}{x.QuoteAsset}" == symbol);
    }
}
