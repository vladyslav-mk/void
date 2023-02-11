namespace Void.Application.Brains;

public record ExchangeManagerOptions
{
    public decimal MinProfitPercentage { get; init; }

    public decimal MaxProfitPercentage { get; init; }
}
