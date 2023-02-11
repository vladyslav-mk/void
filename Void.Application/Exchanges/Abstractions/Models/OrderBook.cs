namespace Void.Application.Exchanges.Abstractions.Models;

public class OrderBook
{
    public required IEnumerable<Order> Bids { get; init; }

    public required IEnumerable<Order> Asks { get; init; }
}
