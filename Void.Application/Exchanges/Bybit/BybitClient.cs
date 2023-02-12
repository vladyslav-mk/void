using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Models;

namespace Void.Application.Exchanges.Bybit;

public sealed class BybitClient : IExchangeClient
{
    private readonly IBybitExchange exchange;
    private readonly IMemoryCache cache;
    private readonly IMapper mapper;

    public BybitClient(IBybitExchange exchange, IMemoryCache cache, IMapper mapper)
    {
        this.exchange = exchange;
        this.cache = cache;
        this.mapper = mapper;
    }
    
    public Task<IEnumerable<Symbol>> GetAllSymbols(CancellationToken cancellationToken = default)
    {
        const string key = nameof(BybitClient) + nameof(GetAllSymbols);

        return cache.GetOrCreateAsync(key, async (cacheEntry) =>
        {
            cacheEntry.SetPriority(CacheItemPriority.NeverRemove);

            var response = await exchange.GetAllSymbols(cancellationToken);
            return mapper.Map<IEnumerable<Symbol>>(response.Result.List);
        })!;
    }

    public Task<IEnumerable<Ticker>> GetAllTickers(CancellationToken cancellationToken = default)
    {
        const string key = nameof(BybitClient) + nameof(GetAllTickers);

        return cache.GetOrCreateAsync(key, async (cacheEntry) =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));

            var response = await exchange.GetAllTickers(cancellationToken);
            return mapper.Map<IEnumerable<Ticker>>(response.Result.List);
        })!;
    }

    public Task<OrderBook> GetOrderBook(string symbol, CancellationToken cancellationToken = default)
    {
        const string key = nameof(BybitClient) + nameof(GetOrderBook);

        return cache.GetOrCreateAsync(key + symbol, async (cacheEntry) =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));

            var response = await exchange.GetOrderBook(symbol, cancellationToken);
            return mapper.Map<OrderBook>(response.Result);
        })!;
    }
}
