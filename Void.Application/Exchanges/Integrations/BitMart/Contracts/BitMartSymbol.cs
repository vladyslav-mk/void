using System.Text.Json.Serialization;

namespace Void.Application.Exchanges.BitMart.Contracts;

public record BitMartSymbol
{
    public required string Symbol { get; init; }

    [JsonPropertyName("base_currency")]
    public required string BaseCurrency { get; init; }

    [JsonPropertyName("quote_currency")]
    public required string QuoteCurrency { get; init; }

    [JsonPropertyName("price_max_precision")]
    public required int PriceMaxPrecision { get; init; }
}
