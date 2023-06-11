using AutoMapper;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Models;

namespace Void.Application.Exchanges.Coinstore;

public class CoinstoreExchangeAdapter : IExchange
{
    private readonly ICoinstoreExchange exchange;
    private readonly IMapper mapper;

    public CoinstoreExchangeAdapter(ICoinstoreExchange exchange, IMapper mapper)
    {
        this.exchange = exchange;
        this.mapper = mapper;
    }

    public async Task<IEnumerable<Ticker>> GetAllTickers(CancellationToken cancellationToken = default)
    {
        var response = await exchange.GetTickers(cancellationToken);
        return mapper.Map<IEnumerable<Ticker>>(response.Data);
    }

    public async Task<OrderBook?> GetOrderBook(string symbol, CancellationToken cancellationToken = default)
    {
        var response = await exchange.GetOrderBook(symbol, cancellationToken);
        return mapper.Map<OrderBook>(response.Data);
    }
}
