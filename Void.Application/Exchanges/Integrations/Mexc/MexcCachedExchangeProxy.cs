using Microsoft.Extensions.Caching.Memory;
using Void.Application.Exchanges.Mexc.Contracts;

namespace Void.Application.Exchanges.Mexc;

public class MexcCachedExchangeProxy : IMexcExchange
{
    private readonly IMexcExchange exchange;
    private readonly IMemoryCache cache;

    public MexcCachedExchangeProxy(IMexcExchange exchange, IMemoryCache cache)
    {
        this.exchange = exchange;
        this.cache = cache;
    }

    public Task<IEnumerable<MexcTicker>> GetSymbolOrderBookTicker(CancellationToken cancellationToken = default)
    {
        const string key = nameof(MexcCachedExchangeProxy) + nameof(GetSymbolOrderBookTicker);

        return cache.GetOrCreateAsync(key, cacheEntry =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));
            return exchange.GetSymbolOrderBookTicker(cancellationToken);
        })!;
    }

    public Task<MexcOrderBook> GetOrderBook(string symbol, CancellationToken cancellationToken = default)
    {
        const string key = nameof(MexcCachedExchangeProxy) + nameof(GetOrderBook);

        return cache.GetOrCreateAsync(key + symbol, cacheEntry =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));
            return exchange.GetOrderBook(symbol, cancellationToken);
        })!;
    }
}
