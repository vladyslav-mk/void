using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Contracts;

namespace Void.Application.Brains;

public class ExchangeManager
{
    public IExchangeClient FooClient { get; init; }

    public IExchangeClient BarClient { get; init; }

    public ExchangeManager(IExchangeClient fooClient, IExchangeClient barClient)
	{
        FooClient = fooClient;
        BarClient = barClient;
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

    public async Task<(OrderBook FooBook, OrderBook BarBook)> GetOrderBooks(
        string symbol, CancellationToken cancellationToken = default)
    {
        var fooClientOrderBookTask = FooClient.GetOrderBook(symbol, cancellationToken);
        var barClientOrderBookTask = BarClient.GetOrderBook(symbol, cancellationToken);

        await Task.WhenAll(fooClientOrderBookTask, barClientOrderBookTask);
        return (await fooClientOrderBookTask, await barClientOrderBookTask);
    }
}
