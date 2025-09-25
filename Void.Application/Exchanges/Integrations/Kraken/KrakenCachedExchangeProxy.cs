using Microsoft.Extensions.Caching.Memory;
using Void.Application.Exchanges.Kraken.Contracts;

namespace Void.Application.Exchanges.Kraken;

public class KrakenCachedExchangeProxy : IKrakenExchange
{
    private readonly IKrakenExchange exchange;
    private readonly IMemoryCache cache;

    public KrakenCachedExchangeProxy(IKrakenExchange exchange, IMemoryCache cache)
    {
        this.exchange = exchange;
        this.cache = cache;
    }

    public Task<KrakenWrapper<KrakenTicker>> GetTickerInformation(CancellationToken cancellationToken = default)
    {
        const string key = nameof(KrakenCachedExchangeProxy) + nameof(GetTickerInformation);

        return cache.GetOrCreateAsync(key, cacheEntry =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));
            return exchange.GetTickerInformation(cancellationToken);
        })!;
    }

    public Task<KrakenWrapper<KrakenOrderBook>> GetOrderBook(string pair, CancellationToken cancellationToken = default)
    {
        const string key = nameof(KrakenCachedExchangeProxy) + nameof(GetOrderBook);

        return cache.GetOrCreateAsync(key + pair, cacheEntry =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));
            return exchange.GetOrderBook(pair, cancellationToken);
        })!;
    }
}