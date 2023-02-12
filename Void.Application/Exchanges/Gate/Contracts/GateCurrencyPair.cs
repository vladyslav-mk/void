using System.Text.Json.Serialization;

namespace Void.Application.Exchanges.Gate.Contracts;

public class GateCurrencyPair
{
    public required string Id { get; init; }

    [JsonPropertyName("base")]
    public required string BaseCoin { get; init; }

    [JsonPropertyName("quote")]
    public required string QuoteCoin { get; init; }
}
