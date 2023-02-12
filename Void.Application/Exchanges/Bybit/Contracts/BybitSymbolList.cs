namespace Void.Application.Exchanges.Bybit.Contracts;

public record BybitSymbolList
{
    public required IEnumerable<BybitSymbol> List { get; init; }
}
