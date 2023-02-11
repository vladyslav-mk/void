using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Models;

namespace Void.Application.Brains;

public class ExchangeManager
{
    private readonly ExchangeManagerOptions options;

    public IExchangeClient FooClient { get; init; }

    public IExchangeClient BarClient { get; init; }

    public ExchangeManager(IExchangeClient fooClient, IExchangeClient barClient, ExchangeManagerOptions options)
	{
        FooClient = fooClient;
        BarClient = barClient;
        
        this.options = options;
    }

    public async Task<HashSet<string>> GetCommonSymbols(CancellationToken cancellationToken = default)
    {
        var fooClientSymbolsTask = FooClient.GetAllSymbols(cancellationToken);
        var barClientSymbolsTask = BarClient.GetAllSymbols(cancellationToken);

        await Task.WhenAll(fooClientSymbolsTask, barClientSymbolsTask);
        (var fooClientSymbols, var barClientSymbols) = (await fooClientSymbolsTask, await barClientSymbolsTask);

        return new(fooClientSymbols.IntersectBy(barClientSymbols.Select(x => x.Name), x => x.Name).Select(x => x.Name));
    }

    public async Task<IEnumerable<(Ticker Foo, Ticker Bar)>> GetPairedTickers(
        HashSet<string> commonSymbols, CancellationToken cancellationToken = default)
    {
        var fooClientTickersTask = FooClient.GetAllTickers(cancellationToken);
        var barClientTickersTask = BarClient.GetAllTickers(cancellationToken);

        await Task.WhenAll(fooClientTickersTask, barClientTickersTask);
        var (fooClientTickers, barClientTickers) = (await fooClientTickersTask, await barClientTickersTask);

        fooClientTickers = fooClientTickers.Where(x => commonSymbols.Contains(x.Symbol)).OrderBy(x => x.Symbol);
        barClientTickers = barClientTickers.Where(x => commonSymbols.Contains(x.Symbol)).OrderBy(x => x.Symbol);

        return fooClientTickers.Zip(barClientTickers);
    }

    public IEnumerable<ArbitrageReferral> GetArbitrageReferrals(IEnumerable<(Ticker Foo, Ticker Bar)> pairedTickers)
    {
        foreach (var (fooTicker, barTicker) in pairedTickers)
        {
            var fooBarProfitPercentage = fooTicker.GetProfitPercentage(barTicker.BidPrice);
            var barFooProfitPercentage = barTicker.GetProfitPercentage(fooTicker.BidPrice);

            if (fooBarProfitPercentage > barFooProfitPercentage
                && fooBarProfitPercentage >= options.MinProfitPercentage
                && fooBarProfitPercentage <= options.MaxProfitPercentage)
                yield return new ArbitrageReferral(fooTicker.Symbol, fromFooToBar: true, fooBarProfitPercentage);

            if (barFooProfitPercentage > fooBarProfitPercentage
                && barFooProfitPercentage >= options.MinProfitPercentage
                && barFooProfitPercentage <= options.MaxProfitPercentage)
                yield return new ArbitrageReferral(barTicker.Symbol, fromFooToBar: false, barFooProfitPercentage);
        }
    }

    public async Task<ArbitrageBook> GetArbitrageBook(
        ArbitrageReferral referral, CancellationToken cancellationToken = default)
    {
        var fooClientOrderBookTask = FooClient.GetOrderBook(referral.Symbol, cancellationToken);
        var barClientOrderBookTask = BarClient.GetOrderBook(referral.Symbol, cancellationToken);

        await Task.WhenAll(fooClientOrderBookTask, barClientOrderBookTask);
        var (fooClientOrderBook, barClientOrderBook) = (await fooClientOrderBookTask, await barClientOrderBookTask);

        return referral.FromFooToBar
            ? new ArbitrageBook(barClientOrderBook.Bids, fooClientOrderBook.Asks)
            : new ArbitrageBook(fooClientOrderBook.Bids, barClientOrderBook.Asks);
    }
}
