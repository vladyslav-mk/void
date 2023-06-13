using System.Text.Json.Serialization;

namespace Void.Application.Exchanges.Okx.Contracts;

public record OkxTicker
{
    public required string InstId { get; init; }

    [JsonPropertyName("bidPx")]
    public required string BidPrice { get; init; }

    [JsonPropertyName("askPx")]
    public required string AskPrice { get; init; }
}
