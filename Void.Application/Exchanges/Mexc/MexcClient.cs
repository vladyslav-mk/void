using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Models;

namespace Void.Application.Exchanges.Mexc;

public sealed class MexcClient : IExchangeClient
{
    private readonly IMexcExchange exchange;
    private readonly IMemoryCache cache;
    private readonly IMapper mapper;

    public MexcClient(IMexcExchange exchange, IMemoryCache cache, IMapper mapper)
    {
        this.exchange = exchange;
        this.cache = cache;
        this.mapper = mapper;
    }

    public Task<IEnumerable<Symbol>> GetAllSymbols(CancellationToken cancellationToken = default)
    {
        const string key = nameof(MexcClient) + nameof(GetAllSymbols);

        return cache.GetOrCreateAsync(key, async (cacheEntry) =>
        {
            cacheEntry.SetPriority(CacheItemPriority.NeverRemove);

            var response = await exchange.GetExchangeInformation(cancellationToken);
            var arbitrageSymbols = response.Symbols.Where(x => x.IsSpotTradingAllowed);
            return mapper.Map<IEnumerable<Symbol>>(arbitrageSymbols);
        })!;
    }

    public Task<IEnumerable<Ticker>> GetAllTickers(CancellationToken cancellationToken = default)
    {
        const string key = nameof(MexcClient) + nameof(GetAllTickers);

        return cache.GetOrCreateAsync(key, async (cacheEntry) =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));

            var response = await exchange.GetSymbolOrderBookTicker(cancellationToken);
            return mapper.Map<IEnumerable<Ticker>>(response);
        })!;
    }

    public Task<OrderBook> GetOrderBook(string symbol, CancellationToken cancellationToken = default)
    {
        const string key = nameof(MexcClient) + nameof(GetOrderBook);

        return cache.GetOrCreateAsync(key + symbol, async (cacheEntry) =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));

            var response = await exchange.GetOrderBook(symbol, limit: 20, cancellationToken);
            return mapper.Map<OrderBook>(response);
        })!;
    }
}
