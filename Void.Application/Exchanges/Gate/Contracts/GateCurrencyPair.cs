using System.Text.Json.Serialization;

namespace Void.Application.Exchanges.Gate.Contracts;

public class GateCurrencyPair
{
    public string Id { get; init; } = default!;

    [JsonPropertyName("base")]
    public string BaseCoin { get; init; } = default!;

    [JsonPropertyName("quote")]
    public string QuoteCoin { get; init; } = default!;
}
