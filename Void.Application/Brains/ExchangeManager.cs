using Microsoft.Extensions.Options;
using System.Text.RegularExpressions;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Models;

namespace Void.Application.Brains;

public class ExchangeManager
{
    private readonly IOptionsMonitor<ExchangeManagerOptions> options;

    public IExchangeClient FooClient { get; init; }

    public IExchangeClient BarClient { get; init; }

    public ExchangeManager(
        IExchangeClient fooClient,
        IExchangeClient barClient,
        IOptionsMonitor<ExchangeManagerOptions> options)
    {
        FooClient = fooClient;
        BarClient = barClient;
        this.options = options;
    }

    public async Task<IEnumerable<(Ticker Foo, Ticker Bar)>> GetPairedTickers(CancellationToken cancellationToken = default)
    {
        var fooClientTickersTask = FooClient.GetAllTickers(cancellationToken);
        var barClientTickersTask = BarClient.GetAllTickers(cancellationToken);

        await Task.WhenAll(fooClientTickersTask, barClientTickersTask);
        var (fooClientTickers, barClientTickers) = (await fooClientTickersTask, await barClientTickersTask);

        fooClientTickers = fooClientTickers.IntersectBy(barClientTickers.Select(x => x.Symbol), x => x.Symbol).OrderBy(x => x.Symbol);
        barClientTickers = barClientTickers.IntersectBy(fooClientTickers.Select(x => x.Symbol), x => x.Symbol).OrderBy(x => x.Symbol);

        return fooClientTickers.Zip(barClientTickers);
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

            if (new Regex("([0-9][L,S])").IsMatch(symbol))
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
        var fooClientOrderBookTask = FooClient.GetOrderBook(referral.Symbol, cancellationToken);
        var barClientOrderBookTask = BarClient.GetOrderBook(referral.Symbol, cancellationToken);

        await Task.WhenAll(fooClientOrderBookTask, barClientOrderBookTask);
        var (fooClientOrderBook, barClientOrderBook) = (await fooClientOrderBookTask, await barClientOrderBookTask);

        if (fooClientOrderBook is null || barClientOrderBook is null)
            return null;

        var arbitrageBook = referral.FromFooToBar
            ? new ArbitrageBook(barClientOrderBook.Bids, fooClientOrderBook.Asks)
            : new ArbitrageBook(fooClientOrderBook.Bids, barClientOrderBook.Asks);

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
