using Refit;
using Void.Application.Exchanges.Okx.Contracts;

namespace Void.Application.Exchanges.Okx;

public interface IOkxExchange
{
    [Get("/public/instruments")]
    Task<OkxWrapper<IEnumerable<OkxSymbol>>> GetInstruments(string instType = "SPOT", CancellationToken cancellationToken = default);

    [Get("/market/tickers")]
    Task<OkxWrapper<IEnumerable<OkxTicker>>> GetTickers(string instType = "SPOT", CancellationToken cancellationToken = default);

    [Get("/market/books")]
    Task<OkxWrapper<IEnumerable<OkxOrderBook>>> GetOrderBook(string instId, [AliasAs("sz")] int size = 1, CancellationToken cancellationToken = default);
}
