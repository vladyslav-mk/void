namespace Void.Application.Exchanges.Coinstore.Contracts;

public record CoinstoreTicker
{
    public required string Symbol { get; init; }

    public required string Bid { get; init; }

    public required string Ask { get; init; }
}
