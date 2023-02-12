using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Models;

namespace Void.Application.Exchanges.KuCoin;

public sealed class KuCoinClient : IExchangeClient
{
    private readonly IKuCoinExchange exchange;
    private readonly IMemoryCache cache;
    private readonly IMapper mapper;

    public KuCoinClient(IKuCoinExchange exchange, IMemoryCache cache, IMapper mapper)
	{
        this.exchange = exchange;
        this.cache = cache;
        this.mapper = mapper;
    }

    public Task<IEnumerable<Symbol>> GetAllSymbols(CancellationToken cancellationToken = default)
    {
        const string key = nameof(KuCoinClient) + nameof(GetAllSymbols);
        
        return cache.GetOrCreateAsync(key, async (cacheEntry) =>
        {
            cacheEntry.SetPriority(CacheItemPriority.NeverRemove);

            var response = await exchange.GetSymbolsList(cancellationToken);
            var symbols = response.Data.Where(x => !x.IsMarginEnabled && x.EnableTrading);
            return mapper.Map<IEnumerable<Symbol>>(symbols);
        })!;
    }

    public Task<IEnumerable<Ticker>> GetAllTickers(CancellationToken cancellationToken = default)
    {
        const string key = nameof(KuCoinClient) + nameof(GetAllTickers);

        return cache.GetOrCreateAsync(key, async (cacheEntry) =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));

            var response = await exchange.GetAllTickers(cancellationToken);
            return mapper.Map<IEnumerable<Ticker>>(response.Data.Ticker);
        })!;
    }

    public Task<OrderBook> GetOrderBook(string symbol, CancellationToken cancellationToken = default)
    {
        const string key = nameof(KuCoinClient) + nameof(GetOrderBook);

        return cache.GetOrCreateAsync(key + symbol, async (cacheEntry) =>
        {
            cacheEntry.SetAbsoluteExpiration(TimeSpan.FromSeconds(30));

            var originalSymbol = await GetOriginalSymbol(symbol, cancellationToken);
            var response = await exchange.GetPartOrderBook(originalSymbol, cancellationToken);
            return mapper.Map<OrderBook>(response.Data);
        })!;
    }

    private async Task<string> GetOriginalSymbol(string symbol, CancellationToken cancellationToken = default)
    {
        var symbols = await GetAllSymbols(cancellationToken);
        var originalSymbol = symbols.First(x => symbol.StartsWith(x.Base) && symbol.EndsWith(x.Quote));
        return $"{originalSymbol.Base}-{originalSymbol.Quote}";
    }
}
