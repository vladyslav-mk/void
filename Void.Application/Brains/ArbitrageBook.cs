using System.Diagnostics.CodeAnalysis;
using Void.Application.Exchanges.Abstractions.Models;

namespace Void.Application.Brains;

public class ArbitrageBook
{
    public required IEnumerable<Order> Bids { get; init; }

    public required IEnumerable<Order> Asks { get; init; }

    [SetsRequiredMembers]
    public ArbitrageBook(IEnumerable<Order> bids, IEnumerable<Order> asks)
        => (Bids, Asks) = (bids, asks);

    public decimal CalculateProfit(decimal budget)
    {
        var amount = CalculateAffordableAmount(budget);
        var total = CalculateExpectedTotal(amount);

        return total - budget;
    }

    public decimal CalculateProfitPercentage(decimal budget)
    {
        var profit = CalculateProfit(budget);
        var revenue = budget + profit;

        if (revenue is decimal.Zero)
            return decimal.Zero;
        
        return (revenue - budget) / revenue * 100;
    }

    public decimal CalculateAffordableAmount(decimal budget)
    {
        decimal cumulativeAmount = decimal.Zero, cumulativeTotal = decimal.Zero;

        bool isUnfinished;
        var last = Asks.AsEnumerable().GetEnumerator();

        while ((isUnfinished = last.MoveNext()) && cumulativeTotal + last.Current.Total <= budget)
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

        while ((isUnfinished = last.MoveNext()) && cumulativeAmount + last.Current.Amount <= amount)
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

    public decimal CalculatePotentialProfit()
    {
        var budget = CalculateProfitableBudget();
        return CalculateProfit(budget);
    }

    public decimal CalculatePotentialProfitPercentage()
    {
        var budget = CalculateProfitableBudget();
        return CalculateProfitPercentage(budget);
    }

    public decimal CalculateProfitableBudget()
    {
        var lastBid = Bids.AsEnumerable().GetEnumerator();
        decimal bidCumulativeAmount = decimal.Zero, lastBidPrice = decimal.Zero;

        while (lastBid.MoveNext() && lastBid.Current.Price > Asks.FirstOrDefault()?.Price)
        {
            bidCumulativeAmount += lastBid.Current.Amount;
            lastBidPrice = lastBid.Current.Price;
        }

        bool isUnfinished;
        var lastAsk = Asks.AsEnumerable().GetEnumerator();
        decimal askCumulativeAmount = decimal.Zero, askCumulativeTotal = decimal.Zero;

        while ((isUnfinished = lastAsk.MoveNext())
            && askCumulativeAmount + lastAsk.Current.Amount <= bidCumulativeAmount
            && lastAsk.Current.Price < lastBidPrice)
        {
            askCumulativeAmount += lastAsk.Current.Amount;
            askCumulativeTotal += lastAsk.Current.Total;
        }

        if (isUnfinished)
        {
            var dearth = bidCumulativeAmount - askCumulativeAmount;
            askCumulativeTotal += dearth * lastAsk.Current.Price;
        }

        return askCumulativeTotal;
    }
}
