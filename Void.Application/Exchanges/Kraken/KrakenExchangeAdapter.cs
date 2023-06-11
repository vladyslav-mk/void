using AutoMapper;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Models;

namespace Void.Application.Exchanges.Kraken;

public class KrakenExchangeAdapter : IExchange
{
    private readonly IKrakenExchange exchange;
    private readonly IMapper mapper;

    public KrakenExchangeAdapter(IKrakenExchange exchange, IMapper mapper)
    {
        this.exchange = exchange;
        this.mapper = mapper;
    }

    public async Task<IEnumerable<Ticker>> GetAllTickers(CancellationToken cancellationToken = default)
    {
        var response = await exchange.GetTickerInformation(cancellationToken);
        return mapper.Map<IEnumerable<Ticker>>(response.Result);
    }

    public async Task<OrderBook?> GetOrderBook(string symbol, CancellationToken cancellationToken = default)
    {
        var response = await exchange.GetOrderBook(symbol, cancellationToken);
        return mapper.Map<OrderBook>(response.Result.Values.First());
    }
}
