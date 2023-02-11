using Void.Application.Brains;
using Void.Application.Exchanges.Abstractions.Models;

namespace Void.Application.Tests.Brains;

public class ArbitrageBookTests
{
    private sealed class CalculateAffordableAmountTestData : TheoryData<IEnumerable<Order>, decimal, decimal>
    {
        public static IEnumerable<Order> Empty => Array.Empty<Order>();

        public static IEnumerable<Order> Regular => new[]
        {
            new Order { Price = 0.008586m, Amount = 19017m },
            new Order { Price = 0.008588m, Amount = 17466m },
            new Order { Price = 0.008590m, Amount = 71271m },
        };

        public CalculateAffordableAmountTestData()
        {
            Add(Empty, 0m, 0m);
            Add(Empty, 100m, 0m);
            Add(Regular, 0m, 0m);
            Add(Regular, 111m, 12928.022362m);
            Add(Regular, 888m, 103388.940629m);
            Add(Regular, 999m, 107754m);
        }
    }

    [Theory]
    [ClassData(typeof(CalculateAffordableAmountTestData))]
    public void CalculateAffordableAmount_Success(IEnumerable<Order> orders, decimal budget, decimal expected)
    {
        // Arrange
        var arbitrageBook = new ArbitrageBook(Array.Empty<Order>(), orders);

        // Act
        var affordableAmount = arbitrageBook.CalculateAffordableAmount(budget);

        // Assert
        Assert.Equal(expected, affordableAmount, precision: 6);
    }

    private sealed class CalculateExpectedTotalTestData : TheoryData<IEnumerable<Order>, decimal, decimal>
    {
        public static IEnumerable<Order> Empty => Array.Empty<Order>();

        public static IEnumerable<Order> Regular => new[]
        {
            new Order { Price = 0.009554m, Amount = 118m },
            new Order { Price = 0.009529m, Amount = 12424m },
            new Order { Price = 0.009520m, Amount = 1033m },
            new Order { Price = 0.009511m, Amount = 42055m },
            new Order { Price = 0.009510m, Amount = 116114m },
        };

        public CalculateExpectedTotalTestData()
        {
            Add(Empty, 0m, 0m);
            Add(Empty, 100m, 0m);
            Add(Regular, 0m, 0m);
            Add(Regular, 90466.938300m, 860.634216m);
            Add(Regular, 116.468670m, 1.112742m);
            Add(Regular, 516723.165138m, 1633.579073m);
        }
    }

    [Theory]
    [ClassData(typeof(CalculateExpectedTotalTestData))]
    public void CalculateExpectedTotal_Success(IEnumerable<Order> orders, decimal amount, decimal expected)
    {
        // Arrange
        var arbitrageBook = new ArbitrageBook(orders, Array.Empty<Order>());

        // Act
        var expectedTotal = arbitrageBook.CalculateExpectedTotal(amount);

        // Assert
        Assert.Equal(expected, expectedTotal, precision: 6);
    }

    private sealed class CalculateProfitTestData : TheoryData<IEnumerable<Order>, IEnumerable<Order>, decimal, decimal>
    {
        public CalculateProfitTestData()
        {
            Add(CalculateExpectedTotalTestData.Regular, CalculateAffordableAmountTestData.Regular, 500m, 53.967162m);
        }
    }

    [Theory]
    [ClassData(typeof(CalculateProfitTestData))]
    public void CalculateProfit_Success(
        IEnumerable<Order> bids, IEnumerable<Order> asks, decimal budget, decimal expected)
    {
        // Arrange
        var arbitrageBook = new ArbitrageBook(bids, asks);

        // Act
        var profit = arbitrageBook.CalculateProfit(budget);

        // Assert
        Assert.Equal(expected, profit, precision: 6);
    }

    private sealed class CalculateProfitableBudgetTestData : TheoryData<IEnumerable<Order>, IEnumerable<Order>, decimal>
    {
        public static IEnumerable<Order> Bids => new[]
        {
            new Order { Price = 0.009554m, Amount = 118m },
            new Order { Price = 0.009529m, Amount = 12424m },
            new Order { Price = 0.009520m, Amount = 1033m },
            new Order { Price = 0.009511m, Amount = 42055m },
            new Order { Price = 0.009510m, Amount = 116114m },
            new Order { Price = 0.009507m, Amount = 81712m },
            new Order { Price = 0.009506m, Amount = 47982m },
            new Order { Price = 0.008505m, Amount = 129851m },
        };

        public static IEnumerable<Order> Asks => new[]
        {
            new Order { Price = 0.008586m, Amount = 19017m },
            new Order { Price = 0.008588m, Amount = 17466m },
            new Order { Price = 0.008590m, Amount = 71271m },
            new Order { Price = 0.008594m, Amount = 1383m },
            new Order { Price = 0.008598m, Amount = 18181m },
            new Order { Price = 0.008599m, Amount = 14144m },
            new Order { Price = 0.008600m, Amount = 999m },
            new Order { Price = 0.008601m, Amount = 93261m },
            new Order { Price = 0.008602m, Amount = 5371m },
            new Order { Price = 0.008603m, Amount = 188649m },
        };

        public CalculateProfitableBudgetTestData()
        {
            Add(Bids, Asks, 2591.404494m);
        }
    }

    [Theory]
    [ClassData(typeof(CalculateProfitableBudgetTestData))]
    public void CalculateProfitableBudget_Success(
        IEnumerable<Order> bids, IEnumerable<Order> asks, decimal expected)
    {
        // Arrange
        var orderBook = new ArbitrageBook(bids, asks);

        // Act
        var budget = orderBook.CalculateProfitableBudget();

        // Assert
        Assert.Equal(expected, budget, precision: 6);
    }
}
