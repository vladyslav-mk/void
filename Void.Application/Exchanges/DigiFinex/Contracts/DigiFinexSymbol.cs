using System.Text.Json.Serialization;

namespace Void.Application.Exchanges.DigiFinex.Contracts;

public record DigiFinexSymbol
{
    public required string Symbol { get; init; }

    [JsonPropertyName("base_asset")]
    public required string BaseAsset { get; init; }

    [JsonPropertyName("quote_asset")]
    public required string QuoteAsset { get; init; }
}
