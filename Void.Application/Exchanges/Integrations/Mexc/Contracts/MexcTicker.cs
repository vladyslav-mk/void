namespace Void.Application.Exchanges.Mexc.Contracts;

public record MexcTicker
{
    public required string Symbol { get; init; }

    public required string BidPrice { get; init; }

    public required string AskPrice { get; init; }
}
