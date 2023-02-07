namespace Void.Application.Exchanges.Bybit.Contracts;

public record BybitSymbolList
{
    public BybitSymbol[] List { get; init; } = default!;
}
