using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Models;

namespace Void.Application.Exchanges.Huobi;

public class HuobiClient : IExchangeClient
{
    private readonly IHuobiExchange exchange;
    private readonly IMemoryCache cache;
    private readonly IMapper mapper;

    public HuobiClient(IHuobiExchange exchange, IMemoryCache cache, IMapper mapper)
    {
        this.exchange = exchange;
        this.cache = cache;
        this.mapper = mapper;
    }

    public Task<IEnumerable<Ticker>> GetAllTickers(CancellationToken cancellationToken = default)
    {
        const string key = nameof(HuobiClient) + nameof(GetAllTickers);

        return cache.GetOrCreateAsync(key, async cacheEntry =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));

            var response = await exchange.GetLatestTickersForAllPairs(cancellationToken);
            return mapper.Map<IEnumerable<Ticker>>(response.Data);
        })!;
    }

    public Task<OrderBook?> GetOrderBook(string symbol, CancellationToken cancellationToken = default)
    {
        const string key = nameof(HuobiClient) + nameof(GetOrderBook);

        return cache.GetOrCreateAsync(key + symbol, async cacheEntry =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));

            var response = await exchange.GetMarketDepth(symbol.ToLower(), cancellationToken: cancellationToken);
            return mapper.Map<OrderBook>(response.Tick);
        });
    }
}
