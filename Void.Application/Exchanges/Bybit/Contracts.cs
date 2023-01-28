using System.Text.Json.Serialization;

namespace Void.Application.Exchanges.Bybit.Contracts;

public record BybitWrapper<T>(T Result);

public record OrderBook(string[][] Asks, string[][] Bids);

public record SymbolList(Symbol[] List);

public record TickerList(Ticker[] List);

public record Symbol()
{
    public string Name { get; init; } = default!;

    public string BaseCoin { get; init; } = default!;

    public string QuoteCoin { get; init; } = default!;

    public string ComparisonName => BaseCoin + QuoteCoin;
}

public record Ticker()
{
    [JsonPropertyName("s")]
    public string Name { get; init; } = default!;

    [JsonPropertyName("bp")]
    public string BestBid { get; init; } = default!;

    [JsonPropertyName("ap")]
    public string BestAsk { get; init; } = default!;

    public string ComparisonName => Name;
}
