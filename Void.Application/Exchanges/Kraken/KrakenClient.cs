using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Models;

namespace Void.Application.Exchanges.Kraken;

public class KrakenClient : IExchangeClient
{
    private readonly IKrakenExchange exchange;
    private readonly IMemoryCache cache;
    private readonly IMapper mapper;

    public KrakenClient(IKrakenExchange exchange, IMemoryCache cache, IMapper mapper)
    {
        this.exchange = exchange;
        this.cache = cache;
        this.mapper = mapper;
    }

    public Task<IEnumerable<Ticker>> GetAllTickers(CancellationToken cancellationToken = default)
    {
        const string key = nameof(KrakenClient) + nameof(GetAllTickers);

        return cache.GetOrCreateAsync(key, async cacheEntry =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));

            var response = await exchange.GetTickerInformation(cancellationToken);
            return mapper.Map<IEnumerable<Ticker>>(response.Result);
        })!;
    }

    public Task<OrderBook?> GetOrderBook(string symbol, CancellationToken cancellationToken = default)
    {
        const string key = nameof(KrakenClient) + nameof(GetOrderBook);

        return cache.GetOrCreateAsync(key + symbol, async (cacheEntry) =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));

            var response = await exchange.GetOrderBook(symbol, count: 100, cancellationToken);
            return mapper.Map<OrderBook>(response.Result.Values.First());
        });
    }
}
