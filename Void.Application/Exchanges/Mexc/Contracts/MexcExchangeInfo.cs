namespace Void.Application.Exchanges.Mexc.Contracts;

public record MexcExchangeInfo
{
    public required IEnumerable<MexcSymbol> Symbols { get; init; }
}
