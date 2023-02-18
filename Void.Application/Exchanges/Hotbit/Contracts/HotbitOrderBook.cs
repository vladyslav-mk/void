namespace Void.Application.Exchanges.Hotbit.Contracts;

public record HotbitOrderBook
{
    public required IEnumerable<IEnumerable<string>> Bids { get; init; }

    public required IEnumerable<IEnumerable<string>> Asks { get; init; }
}
