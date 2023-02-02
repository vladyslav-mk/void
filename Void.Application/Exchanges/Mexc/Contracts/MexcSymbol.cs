namespace Void.Application.Exchanges.Mexc.Contracts;

public record MexcSymbol()
{
    public string Symbol { get; init; } = default!;

    public string BaseAsset { get; init; } = default!;

    public string QuoteAsset { get; init; } = default!;

    public string[] OrderTypes { get; init; } = Array.Empty<string>();
}
