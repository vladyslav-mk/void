namespace Void.Application.Exchanges.Abstractions.Contracts;

public record Ticker
{
    public string Symbol { get; init; } = default!;

    public decimal BidPrice { get; init; }

    public decimal AskPrice { get; init; }

    public decimal GetProfitPercentage(decimal bidPrice)
    {
        if (AskPrice is decimal.Zero)
            return decimal.Zero;

        return (bidPrice * 100m / AskPrice) - 100m;
    }
}
