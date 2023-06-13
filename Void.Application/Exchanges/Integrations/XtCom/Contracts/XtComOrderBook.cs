namespace Void.Application.Exchanges.XtCom.Contracts;

public record XtComOrderBook
{
    public required IEnumerable<IEnumerable<string>> Bids { get; init; }

    public required IEnumerable<IEnumerable<string>> Asks { get; init; }
}
