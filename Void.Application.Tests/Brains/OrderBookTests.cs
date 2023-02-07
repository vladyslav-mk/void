using Void.Application.Brains;
using Void.Application.Exchanges.Abstractions.Contracts;

namespace Void.Application.Tests.Brains;

public class OrderBookTests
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
        var orderBook = new OrderBook(bids: Array.Empty<Order>(), asks: orders);

        // Act
        var affordableAmount = orderBook.CalculateAffordableAmount(budget);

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
        var orderBook = new OrderBook(bids: orders, asks: Array.Empty<Order>());

        // Act
        var expectedTotal = orderBook.CalculateExpectedTotal(amount);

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
        var orderBook = new OrderBook(bids, asks);

        // Act
        var propfit = orderBook.CalculateProfit(budget);

        // Assert
        Assert.Equal(expected, propfit, precision: 6);
    }
}
