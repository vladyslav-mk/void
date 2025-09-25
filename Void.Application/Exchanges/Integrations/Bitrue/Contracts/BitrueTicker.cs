namespace Void.Application.Exchanges.Bitrue.Contracts;

public record BitrueTicker
{
    public required string Symbol { get; init; }

    public required string BidPrice { get; init; }

    public required string AskPrice { get; init; }
}
