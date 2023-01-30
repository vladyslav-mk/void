using Refit;
using Void.Application.Exchanges.Bybit.Contracts;

namespace Void.Application.Exchanges.Bybit;

public interface IBybitExchange
{
    [Get("/public/symbols")]
    Task<BybitWrapper<SymbolList>> GetAllSymbols(CancellationToken cancellationToken = default);

    [Get("/public/quote/depth")]
    Task<BybitWrapper<OrderBook>> GetOrderBook(string symbol, CancellationToken cancellationToken = default);

    [Get("/public/quote/ticker/24hr")]
    Task<BybitWrapper<TickerList>> GetAllTickers(CancellationToken cancellationToken = default);
}
