using Void.Application.Brains;

namespace Void.Application.Tests.OrderBookTests;

public class CalculateAffordableAmount
{
    public class CalculateAffordableAmountTestData : TheoryData<IEnumerable<Order>, decimal, decimal>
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
        var orderBook = new OrderBook(orders);

        // Act
        var affordableAmount = orderBook.CalculateAffordableAmount(budget);

        // Assert
        Assert.Equal(expected, affordableAmount, precision: 6);
    }
}
