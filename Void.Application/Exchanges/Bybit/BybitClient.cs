using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Contracts;

namespace Void.Application.Exchanges.Bybit;

public class BybitClient : IExchangeClient
{
    private readonly IBybitExchange exchange;
    private readonly IMemoryCache cache;
    private readonly IMapper mapper;

    public BybitClient(IBybitExchange exchange, IMemoryCache cache, IMapper mapper)
    {
        this.exchange = exchange;
        this.cache = cache;
        this.mapper = mapper;
    }
    
    public async Task<IEnumerable<Symbol>> GetAllSymbols(CancellationToken cancellationToken = default)
    {
        var symbols = await cache.GetOrCreateAsync(nameof(BybitClient) + nameof(GetAllSymbols), async (entry) =>
        {
            await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);

            entry.SetPriority(CacheItemPriority.NeverRemove);
            return await exchange.GetAllSymbols(cancellationToken);
        });

        return mapper.Map<IEnumerable<Symbol>>(symbols!.Result.List);
    }

    public async Task<IEnumerable<Ticker>> GetAllTickers(CancellationToken cancellationToken = default)
    {
        var tickers = await cache.GetOrCreateAsync(nameof(BybitClient) + nameof(GetAllTickers), async (entry) =>
        {
            await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);

            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30);
            return await exchange.GetAllTickers(cancellationToken);
        });

        return mapper.Map<IEnumerable<Ticker>>(tickers!.Result.List);
    }

    public async Task<OrderBook> GetOrderBook(string symbol, CancellationToken cancellationToken = default)
    {
        var orderBook = await cache.GetOrCreateAsync(nameof(BybitClient) + nameof(GetOrderBook) + symbol, async (entry) =>
        {
            await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);

            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30);
            return await exchange.GetOrderBook(symbol, cancellationToken);
        });

        return mapper.Map<OrderBook>(orderBook!.Result);
    }
}
