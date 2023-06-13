using System.Text.Json.Serialization;

namespace Void.Application.Exchanges.BitMart.Contracts;

public record BitMartTicker
{
    public required string Symbol { get; init; }

    [JsonPropertyName("best_bid")]
    public required string BestBid { get; init; }

    [JsonPropertyName("best_ask")]
    public required string BestAsk { get; init; }
}
