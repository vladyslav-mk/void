using Microsoft.Extensions.Caching.Memory;
using Void.Application.Exchanges.Bitrue.Contracts;

namespace Void.Application.Exchanges.Bitrue;

public class BitrueCachedExchangeProxy : IBitrueExchange
{
    private readonly IBitrueExchange exchange;
    private readonly IMemoryCache cache;

    public BitrueCachedExchangeProxy(IBitrueExchange exchange, IMemoryCache cache)
    {
        this.exchange = exchange;
        this.cache = cache;
    }

    public Task<IEnumerable<BitrueTicker>> GetDailyTickerPriceChangeStatistics(CancellationToken cancellationToken = default)
    {
        const string key = nameof(BitrueCachedExchangeProxy) + nameof(GetDailyTickerPriceChangeStatistics);

        return cache.GetOrCreateAsync(key, cacheEntry =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));
            return exchange.GetDailyTickerPriceChangeStatistics(cancellationToken);
        })!;
    }

    public Task<BitrueOrderBook> GetOrderBook(string symbol, CancellationToken cancellationToken = default)
    {
        const string key = nameof(BitrueCachedExchangeProxy) + nameof(GetOrderBook);

        return cache.GetOrCreateAsync(key + symbol, cacheEntry =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));
            return exchange.GetOrderBook(symbol, cancellationToken);
        })!;
    }
}