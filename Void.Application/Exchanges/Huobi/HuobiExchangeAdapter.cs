using AutoMapper;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Models;

namespace Void.Application.Exchanges.Huobi;

public class HuobiExchangeAdapter : IExchange
{
    private readonly IHuobiExchange exchange;
    private readonly IMapper mapper;

    public HuobiExchangeAdapter(IHuobiExchange exchange, IMapper mapper)
    {
        this.exchange = exchange;
        this.mapper = mapper;
    }

    public async Task<IEnumerable<Ticker>> GetAllTickers(CancellationToken cancellationToken = default)
    {
        var response = await exchange.GetLatestTickersForAllPairs(cancellationToken);
        return mapper.Map<IEnumerable<Ticker>>(response.Data);
    }

    public async Task<OrderBook?> GetOrderBook(string symbol, CancellationToken cancellationToken = default)
    {
        var response = await exchange.GetMarketDepth(symbol.ToLower(), cancellationToken: cancellationToken);
        return mapper.Map<OrderBook>(response.Tick);
    }
}
