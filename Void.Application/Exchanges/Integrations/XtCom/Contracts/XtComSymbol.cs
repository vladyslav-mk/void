namespace Void.Application.Exchanges.XtCom.Contracts;

public record XtComSymbol
{
    public required string Symbol { get; init; }

    public required string BaseCurrency { get; init; }

    public required string QuoteCurrency { get; init; }

    public required bool TradingEnabled { get; init; }
}
