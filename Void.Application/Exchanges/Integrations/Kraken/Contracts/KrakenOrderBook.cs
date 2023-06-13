namespace Void.Application.Exchanges.Kraken.Contracts;

public record KrakenOrderBook
{
    public required IEnumerable<IEnumerable<object>> Bids { get; init; }

    public required IEnumerable<IEnumerable<object>> Asks { get; init; }
}
