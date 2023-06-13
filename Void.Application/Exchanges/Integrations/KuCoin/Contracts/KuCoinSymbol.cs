namespace Void.Application.Exchanges.KuCoin.Contracts;

public record KuCoinSymbol
{
    public required string Symbol { get; init; }

    public required string BaseCurrency { get; init; }

    public required string QuoteCurrency { get; init; }

    public required bool IsMarginEnabled { get; init; }

    public required bool EnableTrading { get; init; }
}
