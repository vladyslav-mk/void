namespace Void.Application.Exchanges.Hotbit.Contracts;

public record HotbitTickerWrapper
{
    public required IEnumerable<HotbitTicker> Ticker { get; init; }
}
