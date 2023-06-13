using Microsoft.Extensions.Caching.Memory;
using Void.Application.Exchanges.Coinstore.Contracts;

namespace Void.Application.Exchanges.Coinstore;

public class CoinstoreCachedExchangeProxy : ICoinstoreExchange
{
    private readonly ICoinstoreExchange exchange;
    private readonly IMemoryCache cache;

    public CoinstoreCachedExchangeProxy(ICoinstoreExchange exchange, IMemoryCache cache)
    {
        this.exchange = exchange;
        this.cache = cache;
    }

    public Task<CoinstoreWrapper<IEnumerable<CoinstoreTicker>>> GetTickers(
        CancellationToken cancellationToken = default)
    {
        const string key = nameof(CoinstoreCachedExchangeProxy) + nameof(GetTickers);

        return cache.GetOrCreateAsync(key, cacheEntry =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));
            return exchange.GetTickers(cancellationToken);
        })!;
    }

    public Task<CoinstoreWrapper<CoinstoreOrderBook>> GetOrderBook(
        string symbol, CancellationToken cancellationToken = default)
    {
        const string key = nameof(CoinstoreCachedExchangeProxy) + nameof(GetOrderBook);

        return cache.GetOrCreateAsync(key + symbol, cacheEntry =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));
            return exchange.GetOrderBook(symbol, cancellationToken);
        })!;
    }
}
