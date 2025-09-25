using Microsoft.Extensions.Caching.Memory;
using Void.Application.Exchanges.BitMart.Contracts;

namespace Void.Application.Exchanges.BitMart;

public class BitMartCachedExchangeProxy : IBitMartExchange
{
    private readonly IBitMartExchange exchange;
    private readonly IMemoryCache cache;

    public BitMartCachedExchangeProxy(IBitMartExchange exchange, IMemoryCache cache)
    {
        this.exchange = exchange;
        this.cache = cache;
    }

    public Task<BitMartWrapper<BitMartSymbolList>> GetListOfTradingPairDetails(CancellationToken cancellationToken = default)
    {
        const string key = nameof(BitMartCachedExchangeProxy) + nameof(GetListOfTradingPairDetails);

        return cache.GetOrCreateAsync(key, cacheEntry =>
        {
            cacheEntry.SetPriority(CacheItemPriority.NeverRemove);;
            return exchange.GetListOfTradingPairDetails(cancellationToken);
        })!;
    }

    public Task<BitMartWrapper<BitMartTickerList>> GetTickerOfAllPairs(CancellationToken cancellationToken = default)
    {
        const string key = nameof(BitMartCachedExchangeProxy) + nameof(GetTickerOfAllPairs);

        return cache.GetOrCreateAsync(key, cacheEntry =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));
            return exchange.GetTickerOfAllPairs(cancellationToken);
        })!;
    }

    public Task<BitMartWrapper<BitMartOrderBook>> GetDepth(string symbol, CancellationToken cancellationToken = default)
    {
        const string key = nameof(BitMartCachedExchangeProxy) + nameof(GetDepth);

        return cache.GetOrCreateAsync(key + symbol, cacheEntry =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));
            return exchange.GetDepth(symbol, cancellationToken);
        })!;
    }
}
