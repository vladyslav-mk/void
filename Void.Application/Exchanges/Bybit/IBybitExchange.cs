using Refit;
using Void.Application.Exchanges.Bybit.Contracts;

namespace Void.Application.Exchanges.Bybit;

public interface IBybitExchange
{
    [Get("/public/symbols")]
    Task<BybitWrapper<SymbolList>> GetAllSymbols();

    [Get("/public/quote/depth")]
    Task<BybitWrapper<OrderBook>> GetOrderBook(string symbol);

    [Get("/public/quote/ticker/24hr")]
    Task<BybitWrapper<TickerList>> GetAllTickers();
}
