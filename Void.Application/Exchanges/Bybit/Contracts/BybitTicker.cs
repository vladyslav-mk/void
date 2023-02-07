using System.Text.Json.Serialization;

namespace Void.Application.Exchanges.Bybit.Contracts;

public record BybitTicker()
{
    [JsonPropertyName("s")]
    public string Symbol { get; init; } = default!;

    [JsonPropertyName("bp")]
    public string BidPrice { get; init; } = default!;

    [JsonPropertyName("ap")]
    public string AskPrice { get; init; } = default!;
}
