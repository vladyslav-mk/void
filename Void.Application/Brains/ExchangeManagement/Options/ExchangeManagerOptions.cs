namespace Void.Application.Brains.ExchangeManagement.Options;

public record ExchangeManagerOptions()
{
    public required decimal MinProfit { get; init; }
    public required decimal MinProfitPercentage { get; init; }
    public required decimal MaxProfitPercentage { get; init; }
    public required IEnumerable<string> ExcludedSymbols { get; init; }
}
