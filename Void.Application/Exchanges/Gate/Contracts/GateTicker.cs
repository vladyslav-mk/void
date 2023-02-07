using System.Text.Json.Serialization;

namespace Void.Application.Exchanges.Gate.Contracts;

public record GateTicker
{
    [JsonPropertyName("currency_pair")]
    public string CurrencyPair { get; init; } = default!;

    [JsonPropertyName("highest_bid")]
    public string HighestBid { get; init; } = default!;

    [JsonPropertyName("lowest_ask")]
    public string LowestAsk { get; init; } = default!;
}
