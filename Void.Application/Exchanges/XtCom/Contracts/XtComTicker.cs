using System.Text.Json.Serialization;

namespace Void.Application.Exchanges.XtCom.Contracts;

public record XtComTicker
{
    [JsonPropertyName("s")]
    public required string Symbol { get; init; }

    [JsonPropertyName("bp")]
    public required string BidPrice { get; init; }

    [JsonPropertyName("ap")]
    public required string AskPrice { get; init; }
}
