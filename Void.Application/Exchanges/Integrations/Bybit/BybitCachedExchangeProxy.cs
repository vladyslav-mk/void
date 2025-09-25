using Microsoft.Extensions.Caching.Memory;
using Void.Application.Exchanges.Bybit.Contracts;

namespace Void.Application.Exchanges.Bybit;

public class BybitCachedExchangeProxy : IBybitExchange
{
    private readonly IBybitExchange exchange;
    private readonly IMemoryCache cache;

    public BybitCachedExchangeProxy(IBybitExchange exchange, IMemoryCache cache)
    {
        this.exchange = exchange;
        this.cache = cache;
    }

    public Task<BybitWrapper<BybitTickerList>> GetAllTickers(CancellationToken cancellationToken = default)
    {
        const string key = nameof(BybitCachedExchangeProxy) + nameof(GetAllTickers);

        return cache.GetOrCreateAsync(key, cacheEntry =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));
            return exchange.GetAllTickers(cancellationToken);
        })!;
    }

    public Task<BybitWrapper<BybitOrderBook>> GetOrderBook(string symbol, CancellationToken cancellationToken = default)
    {
        const string key = nameof(BybitCachedExchangeProxy) + nameof(GetOrderBook);

        return cache.GetOrCreateAsync(key + symbol, cacheEntry =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));
            return exchange.GetOrderBook(symbol, cancellationToken);
        })!;
    }
}