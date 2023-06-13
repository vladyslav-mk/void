namespace Void.Application.Exchanges.Okx.Contracts;

public record OkxOrderBook
{
    public required IEnumerable<IEnumerable<string>> Bids { get; init; }

    public required IEnumerable<IEnumerable<string>> Asks { get; init; }
}
