using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Globalization;
using Void.Application.Exchanges.Bybit;
using Void.Application.Exchanges.Gate;

namespace Void.Application.Brains;

public sealed class TickerCollector : BackgroundService
{
    private readonly ILogger<TickerCollector> logger;
    private readonly IGateExchange gateExchange;
    private readonly IBybitExchange bybitExchange;

    public TickerCollector(
        ILogger<TickerCollector> logger,
        IGateExchange gateExchange,
        IBybitExchange bybitExchange)
    {
        this.logger = logger;
        this.gateExchange = gateExchange;
        this.bybitExchange = bybitExchange;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Background service has been started...");
        
        var pairsBybitGate = await GetPairNames(stoppingToken);
        await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);

        try
        {
            while (stoppingToken.IsCancellationRequested is false)
            {
                logger.LogInformation("Background service iteration.");

                var processTask = Process(pairsBybitGate, minProfitPercentage: 5m, budget: 100m, stoppingToken);
                var delayTask = Task.Delay(delay: TimeSpan.FromSeconds(5), stoppingToken);

                await Task.WhenAll(processTask, delayTask);
            }
        }
        catch (TaskCanceledException)
        {
            logger.LogInformation("Background service has been stopped...");
        }
    }

    private async Task Process(HashSet<string> pairNames, decimal minProfitPercentage, decimal budget, CancellationToken cancellationToken)
    {
        var (bybitTickers, gateTickers) = await GetTickers(pairNames, cancellationToken);
        await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);

        var count = bybitTickers.Length;

        for (int i = 0; i < bybitTickers.Length; i++)
        {
            var bybitTicker = bybitTickers[i];
            var gateTicker = gateTickers.First(x => x.ComparisonName == bybitTicker.ComparisonName);

            var bybitBid = decimal.Parse(bybitTicker.BestBid);
            var bybitAsk = decimal.Parse(bybitTicker.BestAsk);

            var gateBid = decimal.Parse(gateTicker.HighestBid);
            var gateAsk = decimal.Parse(gateTicker.LowestAsk);

            var percentageGateBybit = GetProfitPercentage(bybitBid, gateAsk);
            var percentageBybitGate = GetProfitPercentage(gateBid, bybitAsk);

            if (Math.Max(percentageBybitGate, percentageGateBybit) < minProfitPercentage)
                continue;

            var (orderBookBybitGate, orderBookGateBybit) = await GetOrderBooks(bybitTicker, gateTicker, cancellationToken);
            await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);

            IEnumerable<Order> asksPrint = null!;
            IEnumerable<Order> bidsPrint = null!;
            string pair = null!;
            decimal profit = default!;

            if (percentageBybitGate >= minProfitPercentage)
            {
                pair = bybitTicker.ComparisonName;
                profit = orderBookBybitGate.CalculateProfit(budget);
                asksPrint = orderBookBybitGate.Asks.Take(17).Reverse();
                bidsPrint = orderBookBybitGate.Bids.Take(16);
                var asks = string.Concat(asksPrint.Select(x => $"{x.Price}\t{x.Amount}\n"));
                var bids = string.Concat(bidsPrint.Select(x => $"{x.Price}\t{x.Amount}\n"));

                logger.LogWarning($"[{i}/{count}]\n" + "direction: bybit >> gate\npair: {Pair}\nprofit ≈ {Profit}\nasks:\n{Asks}\nbids:\n{Bids}\n", pair, profit, asks, bids);
            }

            if (percentageGateBybit >= minProfitPercentage)
            {
                pair = gateTicker.ComparisonName;
                profit = orderBookGateBybit.CalculateProfit(budget);
                asksPrint = orderBookGateBybit.Asks.Take(17).Reverse();
                bidsPrint = orderBookGateBybit.Bids.Take(16);
                var asks = string.Concat(asksPrint.Select(x => $"{x.Price}\t{x.Amount}\n"));
                var bids = string.Concat(bidsPrint.Select(x => $"{x.Price}\t{x.Amount}\n"));

                logger.LogWarning($"[{i}/{count}]\n" + "direction: gate >> bybit\npair: {Pair}\nprofit ≈ {Profit}\nasks:\n{Asks}\nbids:\n{Bids}\n", pair, profit, asks, bids);
            }

            //string docPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            //using (StreamWriter outputFile = new(Path.Combine(docPath, "OrderBood.txt"), append: false))
            //{
            //    var ci = CultureInfo.CreateSpecificCulture("de-DE");

            //    outputFile.WriteLine($"pair: {pair}\nprofit: {profit.ToString(ci)}\n");

            //    foreach (var x in asksPrint)
            //        outputFile.WriteLine($"{x.Price.ToString(ci)}\t{x.Amount.ToString(ci)}");

            //    outputFile.WriteLine();

            //    foreach (var x in bidsPrint)
            //        outputFile.WriteLine($"{x.Price.ToString(ci)}\t{x.Amount.ToString(ci)}");
            //}
        }
    }

    private async Task<(OrderBook, OrderBook)> GetOrderBooks(
        Exchanges.Bybit.Contracts.Ticker bybitTicker, Exchanges.Gate.Contracts.Ticker gateTicker, CancellationToken cancellationToken)
    {
        var bybitOrderBookTask = bybitExchange.GetOrderBook(bybitTicker.Name, cancellationToken: cancellationToken);
        var gateOrderBookTask = gateExchange.GetOrderBook(gateTicker.CurrencyPair, cancellationToken: cancellationToken);

        await Task.WhenAll(bybitOrderBookTask, gateOrderBookTask);
        var (bybitOrderBook, gateOrderBook) = ((await bybitOrderBookTask).Result, await gateOrderBookTask);

        var bybitBids = bybitOrderBook.Bids.Select(x => new Order { Price = decimal.Parse(x[0]), Amount = decimal.Parse(x[1]) });
        var bybitAsks = bybitOrderBook.Asks.Select(x => new Order { Price = decimal.Parse(x[0]), Amount = decimal.Parse(x[1]) });

        var gateBids = gateOrderBook.Bids.Select(x => new Order { Price = decimal.Parse(x[0]), Amount = decimal.Parse(x[1]) });
        var gateAsks = gateOrderBook.Asks.Select(x => new Order { Price = decimal.Parse(x[0]), Amount = decimal.Parse(x[1]) });

        var orderBookBybitGate = new OrderBook(gateBids, bybitAsks);
        var orderBookGateBybit = new OrderBook(bybitBids, gateAsks);
        return (orderBookBybitGate, orderBookGateBybit);
    }

    private static decimal GetProfitPercentage(decimal bid, decimal ask) => (bid * 100 / ask) - 100;

    private async Task<(Exchanges.Bybit.Contracts.Ticker[], Exchanges.Gate.Contracts.Ticker[])> GetTickers(HashSet<string> pairNames, CancellationToken cancellationToken)
    {
        var bybitTickersTask = bybitExchange.GetAllTickers(cancellationToken);
        var gateTickersTask = gateExchange.GetAllTickers(cancellationToken);

        await Task.WhenAll(bybitTickersTask, gateTickersTask);
        (var bybitTickers, var gateTickers) = ((await bybitTickersTask).Result.List, await gateTickersTask);

        bybitTickers = bybitTickers.Where(x => pairNames.Contains(x.ComparisonName)).ToArray();
        gateTickers = gateTickers.Where(x => pairNames.Contains(x.ComparisonName)).ToArray();

        return (bybitTickers, gateTickers);
    }

    private async Task<HashSet<string>> GetPairNames(CancellationToken cancellationToken)
    {
        var bybitPairsTask = bybitExchange.GetAllSymbols(cancellationToken);
        var gatePairsTask = gateExchange.GetAllCurrencyPairs(cancellationToken);

        await Task.WhenAll(bybitPairsTask, gatePairsTask);
        (var bybitPairs, var gatePairs) = ((await bybitPairsTask).Result.List, await gatePairsTask);

        var bybitPairNames = bybitPairs.Select(x => x.ComparisonName);
        var gatePairNames = gatePairs.Select(x => x.ComparisonName);

        var result = new HashSet<string>(bybitPairNames.Intersect(gatePairNames));
        return result;
    }
}
