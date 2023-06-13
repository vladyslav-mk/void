using System.Text.Json.Serialization;

namespace Void.Application.Exchanges.Bybit.Contracts;

public record BybitTicker()
{
    [JsonPropertyName("s")]
    public required string Symbol { get; init; }

    [JsonPropertyName("bp")]
    public required string BidPrice { get; init; }

    [JsonPropertyName("ap")]
    public required string AskPrice { get; init; }
}
