namespace Void.Application.Exchanges.Bybit.Contracts;

public record BybitTickerList
{
    public required BybitTicker[] List { get; init; }
}
