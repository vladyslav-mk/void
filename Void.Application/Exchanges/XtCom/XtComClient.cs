using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Models;
using Void.Application.Exchanges.XtCom.Contracts;

namespace Void.Application.Exchanges.XtCom;

public sealed class XtComClient : IExchangeClient
{
    private readonly IXtComExchange exchange;
    private readonly IMemoryCache cache;
    private readonly IMapper mapper;

    public XtComClient(IXtComExchange exchange, IMemoryCache cache, IMapper mapper)
    {
        this.exchange = exchange;
        this.cache = cache;
        this.mapper = mapper;
    }

    public Task<IEnumerable<Ticker>> GetAllTickers(CancellationToken cancellationToken = default)
    {
        const string key = nameof(XtComClient) + nameof(GetAllTickers);

        return cache.GetOrCreateAsync(key, async (cacheEntry) =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));

            var response = await exchange.GetTheBestPendingOrderTicker(cancellationToken);
            return mapper.Map<IEnumerable<Ticker>>(response.Result);
        })!;
    }

    public Task<OrderBook?> GetOrderBook(string symbol, CancellationToken cancellationToken = default)
    {
        const string key = nameof(XtComClient) + nameof(GetOrderBook);

        return cache.GetOrCreateAsync(key + symbol, async (cacheEntry) =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));

            var originalSymbol = await GetOriginalSymbol(symbol);
            if (originalSymbol is null)
                return null;

            var response = await exchange.GetDepthData(originalSymbol.Symbol, limit: 20, cancellationToken);
            return mapper.Map<OrderBook>(response.Result);
        });
    }

    private async Task<XtComSymbol?> GetOriginalSymbol(string symbol, CancellationToken cancellationToken = default)
    {
        const string key = nameof(XtComClient) + nameof(GetOriginalSymbol);

        var originalSymbols = await cache.GetOrCreateAsync(key, async (cacheEntry) =>
        {
            cacheEntry.SetPriority(CacheItemPriority.NeverRemove);

            var response = await exchange.GetSymbolInformation(cancellationToken);
            return response.Result.Symbols.Where(x => x.TradingEnabled);
        })!;

        return originalSymbols!.FirstOrDefault(x => $"{x.BaseCurrency}{x.QuoteCurrency}".ToUpper() == symbol);
    }
}
