namespace Void.Application.Exchanges.BitMart.Contracts;

public record BitMartSymbolList
{
    public required IEnumerable<BitMartSymbol> Symbols { get; init; }
}
