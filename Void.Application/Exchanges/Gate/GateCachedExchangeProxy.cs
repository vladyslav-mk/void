using Microsoft.Extensions.Caching.Memory;
using Void.Application.Exchanges.Gate.Contracts;

namespace Void.Application.Exchanges.Gate;

public class GateCachedExchangeProxy : IGateExchange
{
    private readonly IGateExchange exchange;
    private readonly IMemoryCache cache;

    public GateCachedExchangeProxy(IGateExchange exchange, IMemoryCache cache)
    {
        this.exchange = exchange;
        this.cache = cache;
    }

    public Task<IEnumerable<GateCurrencyPair>> GetAllCurrencyPairs(CancellationToken cancellationToken = default)
    {
        const string key = nameof(GateCachedExchangeProxy) + nameof(GetAllCurrencyPairs);

        return cache.GetOrCreateAsync(key, cacheEntry =>
        {
            cacheEntry.SetPriority(CacheItemPriority.NeverRemove);
            return exchange.GetAllCurrencyPairs(cancellationToken);
        })!;
    }

    public Task<IEnumerable<GateTicker>> GetAllTickers(CancellationToken cancellationToken = default)
    {
        const string key = nameof(GateCachedExchangeProxy) + nameof(GetAllTickers);

        return cache.GetOrCreateAsync(key, cacheEntry =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));
            return exchange.GetAllTickers(cancellationToken);
        })!;
    }

    public Task<GateOrderBook> GetOrderBook(string currencyPair, CancellationToken cancellationToken = default)
    {
        const string key = nameof(GateCachedExchangeProxy) + nameof(GetOrderBook);

        return cache.GetOrCreateAsync(key + currencyPair, cacheEntry =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));
            return exchange.GetOrderBook(currencyPair, cancellationToken);
        })!;
    }
}