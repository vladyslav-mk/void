using System.Diagnostics.CodeAnalysis;

namespace Void.Application.Brains;

public record ArbitrageReferral
{
    public required string Symbol { get; init; }

    public required bool FromFooToBar { get; init; }

    public required decimal ProfitPercentage { get; init; }

    [SetsRequiredMembers]
    public ArbitrageReferral(string symbol, bool fromFooToBar, decimal profitPercentage)
    {
        Symbol = symbol;
        FromFooToBar = fromFooToBar;
        ProfitPercentage = profitPercentage;
    }
}
