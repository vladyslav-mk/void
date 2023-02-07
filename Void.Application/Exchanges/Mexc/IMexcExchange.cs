using Refit;
using Void.Application.Exchanges.Mexc.Contracts;

namespace Void.Application.Exchanges.Mexc;

public interface IMexcExchange
{
    [Get("/exchangeInfo")]
    Task<MexcExchangeInfo> GetExchangeInformation(CancellationToken cancellationToken = default);

    [Get("/ticker/bookTicker")]
    Task<IEnumerable<MexcTicker>> GetSymbolOrderBookTicker(CancellationToken cancellationToken = default);

    [Get("/depth")]
    Task<MexcOrderBook> GetOrderBook(string symbol, int limit = 20, CancellationToken cancellationToken = default);
}
