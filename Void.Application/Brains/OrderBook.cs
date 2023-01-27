namespace Void.Application.Brains;

public class OrderBook
{
    public IEnumerable<Order> Orders { get; init; }

    public OrderBook()
    {
        Orders = Array.Empty<Order>();
    }

    public OrderBook(IEnumerable<Order> orders)
    {
        Orders = orders;
    }

    public decimal CalculateAffordableAmount(decimal budget)
    {
        decimal cumulativeAmount = decimal.Zero, cumulativeTotal = decimal.Zero;

        bool isUnfinished;
        var last = Orders.AsEnumerable().GetEnumerator();

        while ((isUnfinished = last.MoveNext()) && (cumulativeTotal + last.Current.Total) < budget)
        {
            cumulativeAmount += last.Current.Amount;
            cumulativeTotal += last.Current.Total;
        }

        if (isUnfinished)
        {
            var surplus = budget - cumulativeTotal;
            cumulativeAmount += last.Current.Amount * surplus / last.Current.Total;
        }

        return cumulativeAmount;
    }
}

public record Order
{
    public decimal Price { get; init; }

    public decimal Amount { get; init; }

    public decimal Total => Price * Amount;
}
