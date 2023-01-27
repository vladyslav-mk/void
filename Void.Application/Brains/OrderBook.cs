namespace Void.Application.Brains;

public class OrderBook
{
    public IEnumerable<Order> Bids { get; init; }

    public IEnumerable<Order> Asks { get; init; }

    public decimal CalculateProfit(decimal budget)
    {
        var amount = CalculateAffordableAmount(budget);
        var total = CalculateExpectedTotal(amount);
        
        return total - budget;
    }

    public OrderBook()
    {
        Bids = Array.Empty<Order>();
        Asks = Array.Empty<Order>();
    }

    public OrderBook(IEnumerable<Order> bids, IEnumerable<Order> asks)
    {
        Bids = bids;
        Asks = asks;
    }

    public decimal CalculateAffordableAmount(decimal budget)
    {
        decimal cumulativeAmount = decimal.Zero, cumulativeTotal = decimal.Zero;

        bool isUnfinished;
        var last = Asks.AsEnumerable().GetEnumerator();

        while ((isUnfinished = last.MoveNext()) && (cumulativeTotal + last.Current.Total) < budget)
        {
            cumulativeAmount += last.Current.Amount;
            cumulativeTotal += last.Current.Total;
        }

        if (isUnfinished)
        {
            var surplus = budget - cumulativeTotal;
            cumulativeAmount += surplus / last.Current.Price;
        }

        return cumulativeAmount;
    }

    public decimal CalculateExpectedTotal(decimal amount)
    {
        decimal cumulativeAmount = decimal.Zero, cumulativeTotal = decimal.Zero;

        bool isUnfinished;
        var last = Bids.AsEnumerable().GetEnumerator();

        while ((isUnfinished = last.MoveNext()) && (cumulativeAmount + last.Current.Amount) < amount)
        {
            cumulativeAmount += last.Current.Amount;
            cumulativeTotal += last.Current.Total;
        }

        if (isUnfinished)
        {
            var dearth = amount - cumulativeAmount;
            cumulativeTotal += dearth * last.Current.Price;
        }

        return cumulativeTotal;
    }
}

public record Order
{
    public decimal Price { get; init; }

    public decimal Amount { get; init; }

    public decimal Total => Price * Amount;
}
