namespace Void.Application.Exchanges.Bybit.Contracts;

public record BybitTickerList
{
    public BybitTicker[] List { get; init; } = default!;
}
