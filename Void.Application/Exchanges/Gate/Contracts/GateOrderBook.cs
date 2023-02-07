namespace Void.Application.Exchanges.Gate.Contracts;

public record GateOrderBook
{
    public IEnumerable<IEnumerable<string>> Bids { get; init; } = Array.Empty<string[]>();

    public IEnumerable<IEnumerable<string>> Asks { get; init; } = Array.Empty<string[]>();
}
