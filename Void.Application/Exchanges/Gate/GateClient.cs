using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Models;
using Void.Application.Exchanges.Gate.Contracts;

namespace Void.Application.Exchanges.Gate;

public sealed class GateClient : IExchangeClient
{
    private readonly IGateExchange exchange;
    private readonly IMemoryCache cache;
    private readonly IMapper mapper;

    public GateClient(IGateExchange exchange, IMemoryCache cache, IMapper mapper)
    {
        this.exchange = exchange;
        this.cache = cache;
        this.mapper = mapper;
    }

    public Task<IEnumerable<Ticker>> GetAllTickers(CancellationToken cancellationToken = default)
    {
        const string key = nameof(GateClient) + nameof(GetAllTickers);

        return cache.GetOrCreateAsync(key, async (cacheEntry) =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));

            var response = await exchange.GetAllTickers(cancellationToken);
            return mapper.Map<IEnumerable<Ticker>>(response);
        })!;
    }

    public Task<OrderBook?> GetOrderBook(string symbol, CancellationToken cancellationToken = default)
    {
        const string key = nameof(GateClient) + nameof(GetOrderBook);

        return cache.GetOrCreateAsync(key + symbol, async (cacheEntry) =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));

            var originalSymbol = await GetOriginalSymbol(symbol, cancellationToken);
            if (originalSymbol is null)
                return null;

            var response = await exchange.GetOrderBook(originalSymbol.Id, limit: 20, cancellationToken);
            return mapper.Map<OrderBook>(response);
        });
    }

    private async Task<GateCurrencyPair?> GetOriginalSymbol(string symbol, CancellationToken cancellationToken = default)
    {
        const string key = nameof(GateClient) + nameof(GetOriginalSymbol);

        var originalSymbols = await cache.GetOrCreateAsync(key, cacheEntry =>
        {
            cacheEntry.SetPriority(CacheItemPriority.NeverRemove);

            return exchange.GetAllCurrencyPairs(cancellationToken);
        });

        return originalSymbols!.FirstOrDefault(x => $"{x.BaseCoin}{x.QuoteCoin}" == symbol);
    }
}
