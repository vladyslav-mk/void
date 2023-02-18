namespace Void.Application.Exchanges.Huobi.Contracts;

public record HuobiOrderBook
{
    public required IEnumerable<IEnumerable<decimal>> Bids { get; init; }

    public required IEnumerable<IEnumerable<decimal>> Asks { get; init; }
}
