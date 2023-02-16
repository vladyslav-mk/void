using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Models;
using Void.Application.Exchanges.BitMart.Contracts;

namespace Void.Application.Exchanges.BitMart;

public class BitMartClient : IExchangeClient
{
    private readonly IBitMartExchange exchange;
    private readonly IMemoryCache cache;
    private readonly IMapper mapper;

    public BitMartClient(IBitMartExchange exchange, IMemoryCache cache, IMapper mapper)
	{
        this.exchange = exchange;
        this.cache = cache;
        this.mapper = mapper;
    }

    public Task<IEnumerable<Ticker>> GetAllTickers(CancellationToken cancellationToken = default)
    {
        const string key = nameof(BitMartClient) + nameof(GetAllTickers);

        return cache.GetOrCreateAsync(key, async (entry) =>
        {
            entry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));

            var response = await exchange.GetTickerOfAllPairs(cancellationToken);
            return mapper.Map<IEnumerable<Ticker>>(response.Data.Tickers);
        })!;
    }

    public Task<OrderBook?> GetOrderBook(string symbol, CancellationToken cancellationToken = default)
    {
        const string key = nameof(BitMartClient) + nameof(GetOrderBook);

        return cache.GetOrCreateAsync(key + symbol, async (cacheEntry) =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));

            var originalSymbol = await GetOriginalSymbol(symbol, cancellationToken);
            if (originalSymbol is null)
                return null;

            var response = await exchange.GetDepth(
                originalSymbol.Symbol,
                precision: originalSymbol.PriceMaxPrecision,
                size: 20,
                cancellationToken);
            
            return mapper.Map<OrderBook>(response.Data);
        })!;
    }

    private async Task<BitMartSymbol?> GetOriginalSymbol(string symbol, CancellationToken cancellationToken = default)
    {
        const string key = nameof(BitMartClient) + nameof(GetOriginalSymbol);

        var originalSymbols = await cache.GetOrCreateAsync(key, async (cacheEntry) =>
        {
            cacheEntry.SetPriority(CacheItemPriority.NeverRemove);

            var response = await exchange.GetListOfTradingPairDetails(cancellationToken);
            return response.Data.Symbols;
        });

        return originalSymbols!.FirstOrDefault(x => $"{x.BaseCurrency}{x.QuoteCurrency}" == symbol);
    }
}
