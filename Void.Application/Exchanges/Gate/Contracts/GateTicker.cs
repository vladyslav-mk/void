using System.Text.Json.Serialization;

namespace Void.Application.Exchanges.Gate.Contracts;

public record GateTicker
{
    [JsonPropertyName("currency_pair")]
    public required string CurrencyPair { get; init; }

    [JsonPropertyName("highest_bid")]
    public required string HighestBid { get; init; }

    [JsonPropertyName("lowest_ask")]
    public required string LowestAsk { get; init; }
}
