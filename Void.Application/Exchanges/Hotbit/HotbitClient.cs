using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Models;

namespace Void.Application.Exchanges.Hotbit;

public class HotbitClient : IExchangeClient
{
    private readonly IHotbitExchange exchange;
    private readonly IMemoryCache cache;
    private readonly IMapper mapper;

    public HotbitClient(IHotbitExchange exchange, IMemoryCache cache, IMapper mapper)
    {
        this.exchange = exchange;
        this.cache = cache;
        this.mapper = mapper;
    }

    public Task<IEnumerable<Ticker>> GetAllTickers(CancellationToken cancellationToken = default)
    {
        const string key = nameof(HotbitClient) + nameof(GetAllTickers);

        return cache.GetOrCreateAsync(key, async cacheEntry =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));

            var response = await exchange.GetAllTicker(cancellationToken);
            return mapper.Map<IEnumerable<Ticker>>(response.Ticker);
        })!;
    }

    public Task<OrderBook?> GetOrderBook(string symbol, CancellationToken cancellationToken = default)
    {
        const string key = nameof(HotbitClient) + nameof(GetOrderBook);

        return cache.GetOrCreateAsync(key + symbol, async cacheEntry =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));

            var response = await exchange.GetOrderDepth(symbol, cancellationToken: cancellationToken);
            return mapper.Map<OrderBook>(response.Result);
        });
    }
}
