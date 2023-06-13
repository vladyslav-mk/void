using System.Text.Json.Serialization;

namespace Void.Application.Exchanges.Okx.Contracts;

public record OkxSymbol
{
    [JsonPropertyName("instId")]
    public required string Id { get; init; }

    [JsonPropertyName("baseCcy")]
    public required string BaseCurrency { get; init; }

    [JsonPropertyName("quoteCcy")]
    public required string QuoteCurrency { get; init; }
}
