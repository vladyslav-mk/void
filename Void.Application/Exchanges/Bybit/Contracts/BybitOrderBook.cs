namespace Void.Application.Exchanges.Bybit.Contracts;

public record BybitOrderBook
{
    public string[][] Asks { get; init; } = default!;

    public string[][] Bids { get; init; } = default!;
}
