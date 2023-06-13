namespace Void.Application.Exchanges.KuCoin.Contracts;

public record KuCoinTicker
{
    public required string Symbol { get; init; }

    public required string Buy { get; init; }

    public required string Sell { get; init; }
}
