namespace Void.Application.Exchanges.BitMart.Contracts;

public record BitMartTickerList
{
    public required IEnumerable<BitMartTicker> Tickers { get; init; }
}
