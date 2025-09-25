namespace Void.Application.Brains.Arbitrage.Models;

public class ArbitrageOutput
{
    private readonly Type fooExchangeType;
    private readonly Type barExchangeType;
    private readonly ArbitrageBook arbitrageBook;
    private readonly ArbitrageReferral arbitrageReferral;

    public ArbitrageOutput(
        Type fooExchangeType,
        Type barExchangeType,
        ArbitrageBook arbitrageBook,
        ArbitrageReferral arbitrageReferral)
    {
        this.fooExchangeType = fooExchangeType;
        this.barExchangeType = barExchangeType;
        this.arbitrageBook = arbitrageBook;
        this.arbitrageReferral = arbitrageReferral;
    }

    public override string ToString()
    {
        var fooExchangeName = fooExchangeType.Name.Replace("ExchangeAdapter", string.Empty);
        var barExchangeName = barExchangeType.Name.Replace("ExchangeAdapter", string.Empty);

        var symbol = arbitrageReferral.Symbol;
        var budget = arbitrageBook.CalculateProfitableBudget();
        var profit = arbitrageBook.CalculateProfit(budget);
        var potentialProfitPercentage = arbitrageBook.CalculatePotentialProfitPercentage();
        var percentage = arbitrageReferral.ProfitPercentage;
        var direction = arbitrageReferral.FromFooToBar
            ? $"{fooExchangeName} >> {barExchangeName}"
            : $"{barExchangeName} >> {fooExchangeName}";

        var bids = string.Concat(arbitrageBook.Bids.Take(5).Select(x => $"\t{x.Price:0.00000000}$ - {x.Amount:0.########}\n"));
        var asks = string.Concat(arbitrageBook.Asks.Take(5).Reverse().Select(x => $"\t{x.Price:0.00000000}$ - {x.Amount:0.########}\n"));

        return
            $"{symbol} | " +
            $"{direction} | " +
            $"{budget:0.00$} = " +
            $"{profit:+0.00$;-0.00$} " +
            $"({percentage:+0.00;-0.00}% => {potentialProfitPercentage:+0.00;-0.00}%)\n\n" +
            $"\tasks:\n{asks}\n" +
            $"\tbids:\n{bids}\n";
    }
}