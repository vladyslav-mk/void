using Void.Application.Exchanges.Abstractions.Contracts;

namespace Void.Application.Exchanges.Abstractions;

public interface IExchangeClient
{
    Task<IEnumerable<Symbol>> GetAllSymbols(CancellationToken cancellationToken = default);

    Task<IEnumerable<Ticker>> GetAllTickers(CancellationToken cancellationToken = default);

    Task<OrderBook> GetOrderBook(string symbol, CancellationToken cancellationToken = default);
}
