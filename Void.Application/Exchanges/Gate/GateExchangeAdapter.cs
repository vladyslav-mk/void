using AutoMapper;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Models;

namespace Void.Application.Exchanges.Gate;

public sealed class GateExchangeAdapter : IExchange
{
    private readonly IGateExchange exchange;
    private readonly IMapper mapper;

    public GateExchangeAdapter(IGateExchange exchange, IMapper mapper)
    {
        this.exchange = exchange;
        this.mapper = mapper;
    }

    public async Task<IEnumerable<Ticker>> GetAllTickers(CancellationToken cancellationToken = default)
    {
        var response = await exchange.GetAllTickers(cancellationToken);
        return mapper.Map<IEnumerable<Ticker>>(response);
    }

    public async Task<OrderBook?> GetOrderBook(string symbol, CancellationToken cancellationToken = default)
    {
        var originalSymbol = await RestoreOriginalSymbol(symbol, cancellationToken);
        if (originalSymbol is null)
            return null;

        var response = await exchange.GetOrderBook(originalSymbol, cancellationToken);
        return mapper.Map<OrderBook>(response);
    }

    private async Task<string?> RestoreOriginalSymbol(string baseSymbol, CancellationToken cancellationToken = default)
    {
        var originalSymbols = await exchange.GetAllCurrencyPairs(cancellationToken);
        return originalSymbols.FirstOrDefault(x => $"{x.BaseCoin}{x.QuoteCoin}" == baseSymbol)?.Id;
    }
}
