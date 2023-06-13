using Newtonsoft.Json;

namespace Void.Application.Exchanges.Kraken.Contracts;

public record KrakenTicker
{
    public string BidPrice => Bid.ElementAt(0);

    public string AskPrice => Ask.ElementAt(0);

    [JsonProperty("b")]
    public required IEnumerable<string> Bid { get; init; }

    [JsonProperty("a")]
    public required IEnumerable<string> Ask { get; init; }
}
