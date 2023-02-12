namespace Void.Application.Exchanges.Mexc.Contracts;

public record MexcSymbol()
{
    public required string Symbol { get; init; }

    public required string BaseAsset { get; init; }

    public required string QuoteAsset { get; init; }

    public required bool IsSpotTradingAllowed { get; init; }
}
