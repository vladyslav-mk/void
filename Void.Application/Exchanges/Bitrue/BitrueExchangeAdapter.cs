using AutoMapper;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Models;

namespace Void.Application.Exchanges.Bitrue;

public class BitrueExchangeAdapter : IExchange
{
    private readonly IBitrueExchange exchange;
    private readonly IMapper mapper;

    public BitrueExchangeAdapter(IBitrueExchange exchange, IMapper mapper)
    {
        this.exchange = exchange;
        this.mapper = mapper;
    }

    public async Task<IEnumerable<Ticker>> GetAllTickers(CancellationToken cancellationToken = default)
    {
        var response = await exchange.GetDailyTickerPriceChangeStatistics(cancellationToken);
        return mapper.Map<IEnumerable<Ticker>>(response);
    }

    public async Task<OrderBook?> GetOrderBook(string symbol, CancellationToken cancellationToken = default)
    {
        var response = await exchange.GetOrderBook(symbol, cancellationToken);
        return mapper.Map<OrderBook>(response);
    }
}
