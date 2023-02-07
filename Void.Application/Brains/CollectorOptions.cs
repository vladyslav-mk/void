namespace Void.Application.Brains;

public record CollectorOptions
{
    public decimal MinProfitPercentage { get; init; }

    public decimal Budget { get; set; }
}
