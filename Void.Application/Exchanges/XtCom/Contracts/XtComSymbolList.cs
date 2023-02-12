namespace Void.Application.Exchanges.XtCom.Contracts;

public record XtComSymbolList
{
    public required IEnumerable<XtComSymbol> Symbols { get; init; }
}
