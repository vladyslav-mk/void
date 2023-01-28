using System.Text.Json.Serialization;

namespace Void.Application.Exchanges.Gate.Contracts;

public record OrderBook(string[][] Asks, string[][] Bids);

public record CurrencyPair
{
    public string Id { get; init; } = default!;

    [JsonPropertyName("base")]
    public string BaseCoin { get; init; } = default!;

    [JsonPropertyName("quote")]
    public string QuoteCoin { get; init; } = default!;

    public string ComparisonName => BaseCoin + QuoteCoin;
}

public record Ticker
{
    [JsonPropertyName("currency_pair")]
    public string CurrencyPair { get; init; } = default!;

    [JsonPropertyName("highest_bid")]
    public string HighestBid { get; init; } = default!;

    [JsonPropertyName("lowest_ask")]
    public string LowestAsk { get; init; } = default!;

    public string ComparisonName => CurrencyPair.Replace("_", string.Empty);
}
