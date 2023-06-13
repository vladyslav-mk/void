namespace Void.Application.Exchanges.KuCoin.Contracts;

public record KuCoinOrderBook
{
    public required IEnumerable<IEnumerable<string>> Bids { get; init; }

    public required IEnumerable<IEnumerable<string>> Asks { get; init; }
}
