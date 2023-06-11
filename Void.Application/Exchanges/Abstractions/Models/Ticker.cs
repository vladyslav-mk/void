namespace Void.Application.Exchanges.Abstractions.Models;

public record Ticker
{
    public required string Symbol { get; init; }
    public required decimal BidPrice { get; init; }
    public required decimal AskPrice { get; init; }

    public decimal GetProfitPercentage(decimal bidPrice)
    {
        if (AskPrice == decimal.Zero)
            return decimal.Zero;

        return bidPrice * 100m / AskPrice - 100m;
    }
}
