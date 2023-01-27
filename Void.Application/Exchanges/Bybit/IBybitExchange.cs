using Refit;
using Void.Application.Exchanges.Bybit.Contracts;

namespace Void.Application.Exchanges.Bybit;

public interface IBybitExchange
{
    [Get("/public/symbols")]
    Task<BybitWrapper<SymbolList>> GetAllSymbols();

    [Get("/public/quote/depth")]
    Task<BybitWrapper<Order>> GetOrderBook(string symbol);
}
