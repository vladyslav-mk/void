namespace Void.Application.Exchanges.Bybit.Contracts;

public record BybitTickerList
{
    public required IEnumerable<BybitTicker> List { get; init; }
}
