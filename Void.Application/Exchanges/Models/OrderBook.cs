namespace Void.Application.Exchanges.Models;

public record OrderBook(IEnumerable<Order> Bids, IEnumerable<Order> Asks)
{
    private OrderBook() : this(Bids: Enumerable.Empty<Order>(), Asks: Enumerable.Empty<Order>()) { }
}
