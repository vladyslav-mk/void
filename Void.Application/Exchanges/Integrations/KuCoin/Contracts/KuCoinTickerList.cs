namespace Void.Application.Exchanges.KuCoin.Contracts;

public record KuCoinTickerList
{
    public required IEnumerable<KuCoinTicker> Ticker { get; init; }
}
