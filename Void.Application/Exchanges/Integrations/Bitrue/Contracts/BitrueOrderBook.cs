namespace Void.Application.Exchanges.Bitrue.Contracts;

public record BitrueOrderBook
{
    public required IEnumerable<IEnumerable<object>> Bids { get; init; }

    public required IEnumerable<IEnumerable<object>> Asks { get; init; }
}
