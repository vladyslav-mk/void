using System.Text.Json.Serialization;

namespace Void.Application.Exchanges.Coinstore.Contracts;

public record CoinstoreOrderBook
{
    [JsonPropertyName("b")]
    public required IEnumerable<IEnumerable<object>> Bids { get; init; }

    [JsonPropertyName("a")]
    public required IEnumerable<IEnumerable<object>> Asks { get; init; }
}
