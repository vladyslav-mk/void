using Microsoft.Extensions.Caching.Memory;
using Void.Application.Exchanges.Okx.Contracts;

namespace Void.Application.Exchanges.Okx;

public class OkxCachedExchangeProxy : IOkxExchange
{
    private readonly IOkxExchange exchange;
    private readonly IMemoryCache cache;

    public OkxCachedExchangeProxy(IOkxExchange exchange, IMemoryCache cache)
    {
        this.exchange = exchange;
        this.cache = cache;
    }

    public Task<OkxWrapper<IEnumerable<OkxSymbol>>> GetInstruments(
        string instType = "SPOT", CancellationToken cancellationToken = default)
    {
        const string key = nameof(OkxCachedExchangeProxy) + nameof(GetInstruments);

        return cache.GetOrCreateAsync(key, cacheEntry =>
        {
            cacheEntry.SetPriority(CacheItemPriority.NeverRemove);
            return exchange.GetInstruments(instType, cancellationToken);
        })!;
    }

    public Task<OkxWrapper<IEnumerable<OkxTicker>>> GetTickers(
        string instType = "SPOT", CancellationToken cancellationToken = default)
    {
        const string key = nameof(OkxCachedExchangeProxy) + nameof(GetTickers);

        return cache.GetOrCreateAsync(key, cacheEntry =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));
            return exchange.GetTickers(instType, cancellationToken);
        })!;
    }

    public Task<OkxWrapper<IEnumerable<OkxOrderBook>>> GetOrderBook(
        string instId, CancellationToken cancellationToken = default)
    {
        const string key = nameof(OkxCachedExchangeProxy) + nameof(GetOrderBook);

        return cache.GetOrCreateAsync(key + instId, cacheEntry =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));
            return exchange.GetOrderBook(instId, cancellationToken);
        })!;
    }
}
