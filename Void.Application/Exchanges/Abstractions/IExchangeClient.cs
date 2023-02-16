using Void.Application.Exchanges.Abstractions.Models;

namespace Void.Application.Exchanges.Abstractions;

public interface IExchangeClient
{
    Task<IEnumerable<Ticker>> GetAllTickers(CancellationToken cancellationToken = default);

    Task<OrderBook?> GetOrderBook(string symbol, CancellationToken cancellationToken = default);
}
