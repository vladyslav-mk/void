namespace Void.Application.Exchanges.Models;

public record Ticker(string Symbol, decimal BidPrice, decimal AskPrice)
{
    private Ticker() : this(Symbol: string.Empty, BidPrice: default, AskPrice: default) { }

    public decimal GetProfitPercentage(decimal bidPrice)
    {
        if (AskPrice == decimal.Zero)
            return decimal.Zero;

        return bidPrice * 100m / AskPrice - 100m;
    }
}
