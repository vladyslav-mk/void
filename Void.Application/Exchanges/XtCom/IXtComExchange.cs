using Refit;
using Void.Application.Exchanges.XtCom.Contracts;

namespace Void.Application.Exchanges.XtCom;

public interface IXtComExchange
{
    [Get("/public/symbol")]
    Task<XtComWrapper<XtComSymbolList>> GetSymbolInformation(CancellationToken cancellationToken = default);

    [Get("/public/ticker/book")]
    Task<XtComWrapper<IEnumerable<XtComTicker>>> GetTheBestPendingOrderTicker(CancellationToken cancellationToken = default);

    [Get("/public/depth")]
    Task<XtComWrapper<XtComOrderBook>> GetDepthData(string symbol, int limit = 20, CancellationToken cancellationToken = default);
}
