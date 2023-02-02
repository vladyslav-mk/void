using Refit;
using Void.Application.Exchanges.Mexc.Contracts;

namespace Void.Application.Exchanges.Mexc;

public interface IMexcExchange
{
    [Get("/exchangeInfo")]
    Task<MexcSymbol[]> GetExchangeInfo(CancellationToken cancellationToken = default);
}
