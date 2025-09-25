using Microsoft.Extensions.Caching.Memory;
using Void.Application.Exchanges.Huobi.Contracts;

namespace Void.Application.Exchanges.Huobi;

public class HuobiCachedExchangeProxy : IHuobiExchange
{
    private readonly IHuobiExchange exchange;
    private readonly IMemoryCache cache;

    public HuobiCachedExchangeProxy(IHuobiExchange exchange, IMemoryCache cache)
    {
        this.exchange = exchange;
        this.cache = cache;
    }

    public Task<HuobiDataWrapper<IEnumerable<HuobiTicker>>> GetLatestTickersForAllPairs(
        CancellationToken cancellationToken = default)
    {
        const string key = nameof(HuobiCachedExchangeProxy) + nameof(GetLatestTickersForAllPairs);

        return cache.GetOrCreateAsync(key, cacheEntry =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));
            return exchange.GetLatestTickersForAllPairs(cancellationToken);
        })!;
    }

    public Task<HuobiTickWrapper<HuobiOrderBook>> GetMarketDepth(
        string symbol, string type = "step0", CancellationToken cancellationToken = default)
    {
        const string key = nameof(HuobiCachedExchangeProxy) + nameof(GetMarketDepth);

        return cache.GetOrCreateAsync(key + symbol, cacheEntry =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));
            return exchange.GetMarketDepth(symbol.ToLower(), type, cancellationToken);
        })!;
    }
}