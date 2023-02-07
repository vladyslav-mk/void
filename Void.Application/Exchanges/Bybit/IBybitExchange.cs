using Refit;
using Void.Application.Exchanges.Bybit.Contracts;

namespace Void.Application.Exchanges.Bybit;

public interface IBybitExchange
{
    [Get("/public/symbols")]
    Task<BybitWrapper<BybitSymbolList>> GetAllSymbols(CancellationToken cancellationToken = default);

    [Get("/public/quote/depth")]
    Task<BybitWrapper<BybitOrderBook>> GetOrderBook(string symbol, CancellationToken cancellationToken = default);

    [Get("/public/quote/ticker/24hr")]
    Task<BybitWrapper<BybitTickerList>> GetAllTickers(CancellationToken cancellationToken = default);
}
