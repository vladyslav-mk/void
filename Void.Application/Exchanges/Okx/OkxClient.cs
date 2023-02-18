using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Models;
using Void.Application.Exchanges.Okx.Contracts;

namespace Void.Application.Exchanges.Okx;

public class OkxClient : IExchangeClient
{
    private readonly IOkxExchange exchange;
    private readonly IMemoryCache cache;
    private readonly IMapper mapper;

    public OkxClient(IOkxExchange exchange, IMemoryCache cache, IMapper mapper)
    {
        this.exchange = exchange;
        this.cache = cache;
        this.mapper = mapper;
    }

    public Task<IEnumerable<Ticker>> GetAllTickers(CancellationToken cancellationToken = default)
    {
        const string key = nameof(OkxClient) + nameof(GetAllTickers);

        return cache.GetOrCreateAsync(key, async (cacheEntry) =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));

            var response = await exchange.GetTickers(cancellationToken: cancellationToken);
            return mapper.Map<IEnumerable<Ticker>>(response.Data);
        })!;
    }

    public Task<OrderBook?> GetOrderBook(string symbol, CancellationToken cancellationToken = default)
    {
        const string key = nameof(OkxClient) + nameof(GetOrderBook);

        return cache.GetOrCreateAsync(key + symbol, async (cacheEntry) =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));

            var originalSymbol = await GetOriginalSymbol(symbol, cancellationToken);
            if (originalSymbol is null)
                return null;

            var response = await exchange.GetOrderBook(originalSymbol.Id, size: 100, cancellationToken);
            return mapper.Map<OrderBook>(response.Data.First());
        });
    }

    private async Task<OkxSymbol?> GetOriginalSymbol(string symbol, CancellationToken cancellationToken = default)
    {
        const string key = nameof(OkxClient) + nameof(GetOriginalSymbol);

        var originalSymbols = await cache.GetOrCreateAsync(key, async (cacheEntry) =>
        {
            cacheEntry.SetPriority(CacheItemPriority.NeverRemove);

            var response = await exchange.GetInstruments(cancellationToken: cancellationToken);
            return response.Data;
        })!;

        return originalSymbols!.FirstOrDefault(x => $"{x.BaseCurrency}{x.QuoteCurrency}" == symbol);
    }
}
