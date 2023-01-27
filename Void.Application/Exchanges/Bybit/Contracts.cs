namespace Void.Application.Exchanges.Bybit.Contracts;

public record BybitWrapper<T>(T Result);

public record Order(string[][] Asks, string[][] Bids);

public record SymbolList(Symbol[] List);

public record Symbol()
{
    public string Name { get; init; } = default!;

    public string BaseCoin { get; init; } = default!;

    public string QuoteCoin { get; init; } = default!;

    public string ComparisonName => BaseCoin + QuoteCoin;
}