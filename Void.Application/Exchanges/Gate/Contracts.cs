using System.Text.Json.Serialization;

namespace Void.Application.Exchanges.Gate.Contracts;

public record Order(string[][] Asks, string[][] Bids);

public record CurrencyPair
{
    public string Id { get; init; } = default!;

    [JsonPropertyName("base")]
    public string BaseCoin { get; init; } = default!;

    [JsonPropertyName("quote")]
    public string QuoteCoin { get; init; } = default!;

    public string ComparisonName => BaseCoin + QuoteCoin;
}
