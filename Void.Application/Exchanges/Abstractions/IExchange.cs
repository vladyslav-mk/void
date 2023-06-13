using Void.Application.Exchanges.Models;

namespace Void.Application.Exchanges.Abstractions;

public interface IExchange
{
    Task<IEnumerable<Ticker>> GetAllTickers(CancellationToken cancellationToken = default);
    Task<OrderBook?> GetOrderBook(string symbol, CancellationToken cancellationToken = default);
}
