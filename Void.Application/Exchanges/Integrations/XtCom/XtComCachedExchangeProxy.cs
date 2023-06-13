using Microsoft.Extensions.Caching.Memory;
using Void.Application.Exchanges.XtCom.Contracts;

namespace Void.Application.Exchanges.XtCom;

public class XtComCachedExchangeProxy : IXtComExchange
{
    private readonly IXtComExchange exchange;
    private readonly IMemoryCache cache;

    public XtComCachedExchangeProxy(IXtComExchange exchange, IMemoryCache cache)
    {
        this.exchange = exchange;
        this.cache = cache;
    }

    public Task<XtComWrapper<XtComSymbolList>> GetSymbolInformation(CancellationToken cancellationToken = default)
    {
        const string key = nameof(XtComCachedExchangeProxy) + nameof(GetSymbolInformation);

        return cache.GetOrCreateAsync(key, cacheEntry =>
        {
            cacheEntry.SetPriority(CacheItemPriority.NeverRemove);
            return exchange.GetSymbolInformation(cancellationToken);
        })!;
    }

    public Task<XtComWrapper<IEnumerable<XtComTicker>>> GetTheBestPendingOrderTicker(
        CancellationToken cancellationToken = default)
    {
        const string key = nameof(XtComCachedExchangeProxy) + nameof(GetTheBestPendingOrderTicker);

        return cache.GetOrCreateAsync(key, cacheEntry =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));
            return exchange.GetTheBestPendingOrderTicker(cancellationToken);
        })!;
    }

    public Task<XtComWrapper<XtComOrderBook>> GetDepthData(string symbol, CancellationToken cancellationToken = default)
    {
        const string key = nameof(XtComCachedExchangeProxy) + nameof(GetDepthData);

        return cache.GetOrCreateAsync(key + symbol, cacheEntry =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));
            return exchange.GetDepthData(symbol, cancellationToken);
        })!;
    }
}
