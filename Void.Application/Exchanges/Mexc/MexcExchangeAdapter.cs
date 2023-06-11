using AutoMapper;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Models;

namespace Void.Application.Exchanges.Mexc;

public sealed class MexcExchangeAdapter : IExchange
{
    private readonly IMexcExchange exchange;
    private readonly IMapper mapper;

    public MexcExchangeAdapter(IMexcExchange exchange, IMapper mapper)
    {
        this.exchange = exchange;
        this.mapper = mapper;
    }

    public async Task<IEnumerable<Ticker>> GetAllTickers(CancellationToken cancellationToken = default)
    {
        var response = await exchange.GetSymbolOrderBookTicker(cancellationToken);
        return mapper.Map<IEnumerable<Ticker>>(response);
    }

    public async Task<OrderBook?> GetOrderBook(string symbol, CancellationToken cancellationToken = default)
    {
        var response = await exchange.GetOrderBook(symbol, cancellationToken);
        return mapper.Map<OrderBook>(response);
    }
}
