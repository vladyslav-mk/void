using Void.Application.Exchanges.Abstractions.Contracts;

namespace Void.Application.Exchanges.Abstractions;

public interface IExchangeClient
{
    Task<Symbol[]> GetAllSymbols(CancellationToken cancellationToken = default);
}
