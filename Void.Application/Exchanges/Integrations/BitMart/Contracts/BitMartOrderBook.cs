namespace Void.Application.Exchanges.BitMart.Contracts;

public record BitMartOrderBook
{
    public required IEnumerable<BitMartOrder> Buys { get; init; }

    public required IEnumerable<BitMartOrder> Sells { get; init; }
}
