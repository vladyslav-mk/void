using AutoMapper;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Models;

namespace Void.Application.Exchanges.BitMart;

public class BitMartExchangeAdapter : IExchange
{
    private readonly IBitMartExchange exchange;
    private readonly IMapper mapper;

    public BitMartExchangeAdapter(IBitMartExchange exchange, IMapper mapper)
    {
        this.exchange = exchange;
        this.mapper = mapper;
    }

    public async Task<IEnumerable<Ticker>> GetAllTickers(CancellationToken cancellationToken = default)
    {
        var response = await exchange.GetTickerOfAllPairs(cancellationToken);
        return mapper.Map<IEnumerable<Ticker>>(response.Data.Tickers);
    }

    public async Task<OrderBook?> GetOrderBook(string symbol, CancellationToken cancellationToken = default)
    {
        var originalSymbol = await RestoreOriginalSymbol(symbol, cancellationToken);
        if (originalSymbol is null)
            return null;

        var responses = await exchange.GetDepth(originalSymbol, cancellationToken);
        return mapper.Map<OrderBook>(responses.Data);
    }

    public async Task<string?> RestoreOriginalSymbol(string baseSymbol, CancellationToken cancellationToken)
    {
        var response = await exchange.GetListOfTradingPairDetails(cancellationToken);
        var originalSymbols = response.Data.Symbols;
        
        return originalSymbols.FirstOrDefault(x => $"{x.BaseCurrency}{x.QuoteCurrency}" == baseSymbol)?.Symbol;
    }
}
