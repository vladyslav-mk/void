using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Contracts;

namespace Void.Application.Exchanges.Mexc;

public class MexcClient : IExchangeClient
{
    private readonly IMexcExchange exchange;
    private readonly IMemoryCache cache;
    private readonly IMapper mapper;

    public MexcClient(IMexcExchange exchange, IMemoryCache cache, IMapper mapper)
    {
        this.exchange = exchange;
        this.cache = cache;
        this.mapper = mapper;
    }

    public async Task<IEnumerable<Symbol>> GetAllSymbols(CancellationToken cancellationToken = default)
    {
        var exchangeInfo = await cache.GetOrCreateAsync(nameof(MexcClient) + nameof(GetAllSymbols), async (entry) =>
        {
            await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);

            entry.SetPriority(CacheItemPriority.NeverRemove);
            return await exchange.GetExchangeInformation(cancellationToken);
        });

        return mapper.Map<IEnumerable<Symbol>>(exchangeInfo!.Symbols.Where(x => x.IsSpotTradingAllowed));
    }

    public async Task<IEnumerable<Ticker>> GetAllTickers(CancellationToken cancellationToken = default)
    {
        var tickers = await cache.GetOrCreateAsync(nameof(MexcClient) + nameof(GetAllTickers), async (entry) =>
        {
            await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);

            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30);
            return await exchange.GetSymbolOrderBookTicker(cancellationToken);
        });

        return mapper.Map<IEnumerable<Ticker>>(tickers);
    }

    public async Task<OrderBook> GetOrderBook(string symbol, CancellationToken cancellationToken = default)
    {
        var orderBook = await cache.GetOrCreateAsync(nameof(MexcClient) + nameof(GetOrderBook) + symbol, async (entry) =>
        {
            await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);

            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30);
            return await exchange.GetOrderBook(symbol, cancellationToken: cancellationToken);
        });

        return mapper.Map<OrderBook>(orderBook!);
    }
}
