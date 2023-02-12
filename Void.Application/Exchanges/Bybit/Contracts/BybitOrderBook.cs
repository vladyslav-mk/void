namespace Void.Application.Exchanges.Bybit.Contracts;

public record BybitOrderBook
{
    public required string[][] Asks { get; init; }

    public required string[][] Bids { get; init; }
}
