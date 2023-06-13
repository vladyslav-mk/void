using Void.Application.Brains.Arbitrage.Models;
using Void.Application.Brains.Enumerations;

namespace Void.Application.Brains.Arbitrage.Abstractions;

public interface IArbitrageBookRegistry
{
    Task<ArbitrageBook?> Find(string symbol, Exchange exchangeName, CancellationToken cancellationToken = default);
}
