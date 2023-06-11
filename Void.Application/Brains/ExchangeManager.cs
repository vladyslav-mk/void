using Microsoft.Extensions.Options;
using System.Text.RegularExpressions;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Models;

namespace Void.Application.Brains;

public class ExchangeManager
{
    public IExchange FooExchange { get; init; }
    public IExchange BarExchange { get; init; }
    private readonly IOptionsMonitor<ExchangeManagerOptions> options;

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

        fooExchangeTickers = fooExchangeTickers.IntersectBy(barExchangeTickers.Select(x => x.Symbol), x => x.Symbol).OrderBy(x => x.Symbol);
        barExchangeTickers = barExchangeTickers.IntersectBy(fooExchangeTickers.Select(x => x.Symbol), x => x.Symbol).OrderBy(x => x.Symbol);

        return fooExchangeTickers.Zip(barExchangeTickers);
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

            if (new Regex("([0-9][L,S])", RegexOptions.Compiled).IsMatch(symbol))
                continue;

            var fooBarProfitPercentage = fooTicker.GetProfitPercentage(barTicker.BidPrice);
            var barFooProfitPercentage = barTicker.GetProfitPercentage(fooTicker.BidPrice);

            if (fooBarProfitPercentage > barFooProfitPercentage
                && fooBarProfitPercentage >= options.CurrentValue.MinProfitPercentage
                && fooBarProfitPercentage <= options.CurrentValue.MaxProfitPercentage)
                yield return new ArbitrageReferral(symbol, fromFooToBar: true, fooBarProfitPercentage);

            if (barFooProfitPercentage > fooBarProfitPercentage
                && barFooProfitPercentage >= options.CurrentValue.MinProfitPercentage
                && barFooProfitPercentage <= options.CurrentValue.MaxProfitPercentage)
                yield return new ArbitrageReferral(symbol, fromFooToBar: false, barFooProfitPercentage);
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
}
