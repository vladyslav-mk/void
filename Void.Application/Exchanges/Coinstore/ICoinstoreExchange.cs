using Refit;
using Void.Application.Exchanges.Coinstore.Contracts;

namespace Void.Application.Exchanges.Coinstore;

public interface ICoinstoreExchange
{
    [Get("/market/tickers")]
    Task<CoinstoreWrapper<IEnumerable<CoinstoreTicker>>> GetTickers(CancellationToken cancellationToken = default);

    [Get("/market/depth/{symbol}")]
    Task<CoinstoreWrapper<CoinstoreOrderBook>> GetOrderBook(string symbol, int depth = 20, CancellationToken cancellationToken = default);
}
