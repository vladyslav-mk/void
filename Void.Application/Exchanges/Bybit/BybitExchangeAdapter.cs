using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Models;

namespace Void.Application.Exchanges.Bybit;

public sealed class BybitExchangeAdapter : IExchange
{
    private readonly IBybitExchange exchange;
    private readonly IMapper mapper;

    public BybitExchangeAdapter(IBybitExchange exchange, IMapper mapper)
    {
        this.exchange = exchange;
        this.mapper = mapper;
    }

    public async Task<IEnumerable<Ticker>> GetAllTickers(CancellationToken cancellationToken = default)
    {
        var response = await exchange.GetAllTickers(cancellationToken);
        return mapper.Map<IEnumerable<Ticker>>(response.Result.List);
    }

    public async Task<OrderBook?> GetOrderBook(string symbol, CancellationToken cancellationToken = default)
    {
        var response = await exchange.GetOrderBook(symbol, cancellationToken);
        return mapper.Map<OrderBook>(response.Result);
    }
}
