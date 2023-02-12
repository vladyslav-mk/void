namespace Void.Application.Exchanges.Bybit.Contracts;

public record BybitSymbolList
{
    public required BybitSymbol[] List { get; init; }
}
