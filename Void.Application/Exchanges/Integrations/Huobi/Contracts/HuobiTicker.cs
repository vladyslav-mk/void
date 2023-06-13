namespace Void.Application.Exchanges.Huobi.Contracts;

public record HuobiTicker
{
    public required string Symbol { get; init; }

    public required decimal Bid { get; init; }

    public required decimal Ask { get; init; }
}
