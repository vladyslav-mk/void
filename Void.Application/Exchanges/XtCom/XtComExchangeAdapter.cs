using AutoMapper;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Models;

namespace Void.Application.Exchanges.XtCom;

public sealed class XtComExchangeAdapter : IExchange
{
    private readonly IXtComExchange exchange;
    private readonly IMapper mapper;

    public XtComExchangeAdapter(IXtComExchange exchange, IMapper mapper)
    {
        this.exchange = exchange;
        this.mapper = mapper;
    }

    public async Task<IEnumerable<Ticker>> GetAllTickers(CancellationToken cancellationToken = default)
    {
        var response = await exchange.GetTheBestPendingOrderTicker(cancellationToken);
        return mapper.Map<IEnumerable<Ticker>>(response.Result);
    }

    public async Task<OrderBook?> GetOrderBook(string symbol, CancellationToken cancellationToken = default)
    {
        var originalSymbol = await RestoreOriginalSymbol(symbol);
        if (originalSymbol is null)
            return null;

        var response = await exchange.GetDepthData(originalSymbol, cancellationToken);
        return mapper.Map<OrderBook>(response.Result);
    }

    private async Task<string?> RestoreOriginalSymbol(string symbol, CancellationToken cancellationToken = default)
    {
        var response = await exchange.GetSymbolInformation(cancellationToken);
        var originalSymbols = response.Result.Symbols.Where(x => x.TradingEnabled);

        return originalSymbols!.FirstOrDefault(x => $"{x.BaseCurrency}{x.QuoteCurrency}".ToUpper() == symbol)?.Symbol;
    }
}
