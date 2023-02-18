namespace Void.Application.Exchanges.Hotbit.Contracts;

public record HotbitTicker
{
    public required string Symbol { get; init; }

    public required string Buy { get; init; }

    public required string Sell { get; init; }
}
