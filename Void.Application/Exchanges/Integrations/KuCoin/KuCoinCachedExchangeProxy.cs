using Microsoft.Extensions.Caching.Memory;
using Void.Application.Exchanges.KuCoin.Contracts;

namespace Void.Application.Exchanges.KuCoin;

public class KuCoinCachedExchangeProxy : IKuCoinExchange
{
    private readonly IKuCoinExchange exchange;
    private readonly IMemoryCache cache;

    public KuCoinCachedExchangeProxy(IKuCoinExchange exchange, IMemoryCache cache)
    {
        this.exchange = exchange;
        this.cache = cache;
    }

    public Task<KuCoinWrapper<IEnumerable<KuCoinSymbol>>> GetSymbolsList(CancellationToken cancellationToken = default)
    {
        const string key = nameof(KuCoinCachedExchangeProxy) + nameof(GetSymbolsList);

        return cache.GetOrCreateAsync(key, cacheEntry =>
        {
            cacheEntry.SetPriority(CacheItemPriority.NeverRemove);
            return exchange.GetSymbolsList(cancellationToken);
        })!;
    }

    public Task<KuCoinWrapper<KuCoinTickerList>> GetAllTickers(CancellationToken cancellationToken = default)
    {
        const string key = nameof(KuCoinCachedExchangeProxy) + nameof(GetAllTickers);

        return cache.GetOrCreateAsync(key, cacheEntry =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));
            return exchange.GetAllTickers(cancellationToken);
        })!;
    }

    public Task<KuCoinWrapper<KuCoinOrderBook>> GetPartOrderBook(string symbol, CancellationToken cancellationToken = default)
    {
        const string key = nameof(KuCoinCachedExchangeProxy) + nameof(GetPartOrderBook);

        return cache.GetOrCreateAsync(key + symbol, cacheEntry =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));
            return exchange.GetPartOrderBook(symbol, cancellationToken);
        })!;
    }
}
