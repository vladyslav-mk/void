namespace Void.Application.Exchanges.Gate.Contracts;

public record GateOrderBook
{
    public required IEnumerable<IEnumerable<string>> Bids { get; init; }

    public required IEnumerable<IEnumerable<string>> Asks { get; init; }
}
