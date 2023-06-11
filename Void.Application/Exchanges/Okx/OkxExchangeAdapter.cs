using AutoMapper;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Models;

namespace Void.Application.Exchanges.Okx;

public class OkxExchangeAdapter : IExchange
{
    private readonly IOkxExchange exchange;
    private readonly IMapper mapper;

    public OkxExchangeAdapter(IOkxExchange exchange, IMapper mapper)
    {
        this.exchange = exchange;
        this.mapper = mapper;
    }

    public async Task<IEnumerable<Ticker>> GetAllTickers(CancellationToken cancellationToken = default)
    {
        var response = await exchange.GetTickers(cancellationToken: cancellationToken);
        return mapper.Map<IEnumerable<Ticker>>(response.Data);
    }

    public async Task<OrderBook?> GetOrderBook(string symbol, CancellationToken cancellationToken = default)
    {
        var originalSymbol = await RestoreOriginalSymbol(symbol, cancellationToken);
        if (originalSymbol is null)
            return null;

        var response = await exchange.GetOrderBook(originalSymbol, cancellationToken);
        return mapper.Map<OrderBook>(response.Data.First());
    }

    private async Task<string?> RestoreOriginalSymbol(string baseSymbol, CancellationToken cancellationToken = default)
    {
        var response = await exchange.GetInstruments(cancellationToken: cancellationToken);
        var originalSymbols = response.Data;

        return originalSymbols!.FirstOrDefault(x => $"{x.BaseCurrency}{x.QuoteCurrency}" == baseSymbol)?.Id;
    }
}
