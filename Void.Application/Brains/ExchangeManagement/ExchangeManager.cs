using Microsoft.Extensions.Options;
using Void.Application.Brains.Arbitrage.Models;
using Void.Application.Brains.ExchangeManagement.Options;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Models;

namespace Void.Application.Brains;

public class ExchangeManager
{
    private readonly IOptionsMonitor<ExchangeManagerOptions> options;
    
    public IExchange FooExchange { get; private init; }
    public IExchange BarExchange { get; private init; }

    public ExchangeManager(
        IExchange fooExchange,
        IExchange barExchange,
        IOptionsMonitor<ExchangeManagerOptions> options)
    {
        FooExchange = fooExchange;
        BarExchange = barExchange;
        this.options = options;
    }

    public async Task<IEnumerable<(Ticker Foo, Ticker Bar)>> GetPairedTickers(CancellationToken cancellationToken = default)
    {
        var fooExchangeTickersTask = FooExchange.GetAllTickers(cancellationToken);
        var barExchangeTickersTask = BarExchange.GetAllTickers(cancellationToken);

        await Task.WhenAll(fooExchangeTickersTask, barExchangeTickersTask);
        var (fooExchangeTickers, barExchangeTickers) = (await fooExchangeTickersTask, await barExchangeTickersTask);

        return fooExchangeTickers
            .Join(barExchangeTickers, x => x.Symbol, x => x.Symbol, (x, y) => (Foo: x, Bar: y));
    }

    public IEnumerable<ArbitrageReferral> GetArbitrageReferrals(IEnumerable<(Ticker Foo, Ticker Bar)> pairedTickers)
    {
        foreach (var (fooTicker, barTicker) in pairedTickers)
        {
            var symbol = fooTicker.Symbol;
            
            if (options.CurrentValue.ExcludedSymbols.Contains(symbol))
                continue;

            if (!symbol.EndsWith("USDT"))
                continue;

            if (IsLongOrShortPosition(symbol))
                continue;

            var fooBarProfitPercentage = fooTicker.GetProfitPercentage(barTicker.BidPrice);
            var barFooProfitPercentage = barTicker.GetProfitPercentage(fooTicker.BidPrice);

            if (fooBarProfitPercentage > barFooProfitPercentage
                && fooBarProfitPercentage >= options.CurrentValue.MinProfitPercentage
                && fooBarProfitPercentage <= options.CurrentValue.MaxProfitPercentage)
                yield return new ArbitrageReferral(symbol, FromFooToBar: true, fooBarProfitPercentage);

            if (barFooProfitPercentage > fooBarProfitPercentage
                && barFooProfitPercentage >= options.CurrentValue.MinProfitPercentage
                && barFooProfitPercentage <= options.CurrentValue.MaxProfitPercentage)
                yield return new ArbitrageReferral(symbol, FromFooToBar: false, barFooProfitPercentage);
        }
    }

    public async Task<ArbitrageBook?> GetArbitrageBook(
        ArbitrageReferral referral, CancellationToken cancellationToken = default)
    {
        var fooExchangeOrderBookTask = FooExchange.GetOrderBook(referral.Symbol, cancellationToken);
        var barExchangeOrderBookTask = BarExchange.GetOrderBook(referral.Symbol, cancellationToken);

        await Task.WhenAll(fooExchangeOrderBookTask, barExchangeOrderBookTask);
        var (fooExchangeOrderBook, barExchangeOrderBook) = (await fooExchangeOrderBookTask, await barExchangeOrderBookTask);

        if (fooExchangeOrderBook is null || barExchangeOrderBook is null)
            return null;

        var arbitrageBook = referral.FromFooToBar
            ? new ArbitrageBook(barExchangeOrderBook.Bids, fooExchangeOrderBook.Asks)
            : new ArbitrageBook(fooExchangeOrderBook.Bids, barExchangeOrderBook.Asks);

        var potentialProfit = arbitrageBook.CalculatePotentialProfit();

        if (potentialProfit < options.CurrentValue.MinProfit)
            return null;

        var potentialProfitPercentage = arbitrageBook.CalculatePotentialProfitPercentage();

        if (potentialProfitPercentage < options.CurrentValue.MinProfitPercentage)
            return null;
        
        if (potentialProfitPercentage > options.CurrentValue.MaxProfitPercentage)
            return null;

        return arbitrageBook;
    }

    public static bool IsLongOrShortPosition(string symbol)
    {
        for (int i = 0; i < symbol.Length - 1; i++)
        {
            if (char.IsDigit(symbol[i]) && (symbol[i + 1] == 'L' || symbol[i + 1] == 'S'))
                return true;
        }
        return false;
    }
}
