using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Contracts;

namespace Void.Application.Exchanges.Gate;

public class GateClient : IExchangeClient
{
    private readonly IGateExchange exchange;
    private readonly IMemoryCache cache;
    private readonly IMapper mapper;
    private readonly Dictionary<string, string> symbolNameMappingTable = new();

    public GateClient(IGateExchange exchange, IMemoryCache cache, IMapper mapper)
    {
        this.exchange = exchange;
        this.cache = cache;
        this.mapper = mapper;
    }

    public async Task<IEnumerable<Symbol>> GetAllSymbols(CancellationToken cancellationToken = default)
    {
        var currencyPairs = await cache.GetOrCreateAsync(nameof(GateClient) + nameof(GetAllSymbols), async (entry) =>
        {
            await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);

            entry.SetPriority(CacheItemPriority.NeverRemove);
            return await exchange.GetAllCurrencyPairs(cancellationToken);
        });

        var symbols = new List<Symbol>();
        foreach (var pair in currencyPairs!)
        {
            var symbol =  mapper.Map<Symbol>(pair);
            symbols.Add(symbol);

            if (symbolNameMappingTable.ContainsKey(symbol.Name))
                continue;

            symbolNameMappingTable[symbol.Name] = pair.Id;
        }

        return symbols;
    }

    public async Task<IEnumerable<Ticker>> GetAllTickers(CancellationToken cancellationToken = default)
    {
        var tickers = await cache.GetOrCreateAsync(nameof(GateClient) + nameof(GetAllTickers), async (entry) =>
        {
            await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);

            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30);
            return await exchange.GetAllTickers(cancellationToken);
        });

        return mapper.Map<IEnumerable<Ticker>>(tickers);
    }

    public async Task<OrderBook> GetOrderBook(string symbol, CancellationToken cancellationToken = default)
    {
        var orderBook = await cache.GetOrCreateAsync(nameof(GateClient) + nameof(GetOrderBook) + symbol, async (entry) =>
        {
            await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);

            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30);
            return await exchange.GetOrderBook(symbolNameMappingTable[symbol], cancellationToken: cancellationToken);
        });

        return mapper.Map<OrderBook>(orderBook);
    }
}
