using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Contracts;

namespace Void.Application.Brains;

public sealed class Collector : BackgroundService
{
    private readonly IServiceProvider serviceProvider;
    private readonly CollectorOptions options;
    private readonly ILogger<Collector> logger;

    public Collector(
        IServiceProvider serviceProvider,
        IOptions<CollectorOptions> options,
        ILogger<Collector> logger)
    {
        this.serviceProvider = serviceProvider;
        this.options = options.Value;
        this.logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Background service has been started...");

        try
        {
            while (stoppingToken.IsCancellationRequested is false)
            {
                logger.LogInformation("Background service iteration.");

                foreach (var manager in GetExchangeManagers())
                {
                    var commonSymbols = await manager.GetCommonSymbols(stoppingToken);
                    var pairedTickers = await manager.GetPairedTickers(commonSymbols, stoppingToken);
                    
                    foreach (var (fooTicker, barTicker) in pairedTickers)
                    {
                        var fooBarProfitPercentage = fooTicker.GetProfitPercentage(barTicker.BidPrice);
                        var barFooProfitPercentage = barTicker.GetProfitPercentage(fooTicker.BidPrice);

                        if (Math.Max(fooBarProfitPercentage, barFooProfitPercentage) < options.MinProfitPercentage)
                            continue;

                        var (fooClientOrderBook, barClientOrderBook) = await manager.GetOrderBooks(fooTicker.Symbol, stoppingToken);

                        var isFooBar = fooBarProfitPercentage > options.MinProfitPercentage;

                        var orderBook = isFooBar
                            ? new OrderBook(barClientOrderBook.Bids, fooClientOrderBook.Asks)
                            : new OrderBook(fooClientOrderBook.Bids, barClientOrderBook.Asks);

                        var fooClientName = manager.FooClient.GetType().Name.Replace("Client", string.Empty);
                        var barClientName = manager.BarClient.GetType().Name.Replace("Client", string.Empty);

                        var budget = options.Budget.ToString("0.00$");
                        var symbol = fooTicker.Symbol;
                        var profit = orderBook.CalculateProfit(options.Budget).ToString("+0.00$;-0.00$");
                        var direction = isFooBar
                            ? $"{fooClientName} >> {barClientName}"
                            : $"{barClientName} >> {fooClientName}";

                        logger.LogWarning("{Budget} | {Direction} => {Symbol} ≈ {Profit}\n", budget, direction, symbol, profit);
                    }
                }
            }
        }
        catch (TaskCanceledException)
        {
            logger.LogInformation("Background service has been stopped...");
        }
        catch (Exception e)
        {
            logger.LogError(e.Message, e);
        }
    }

    private IEnumerable<ExchangeManager> GetExchangeManagers()
    {
        var exchangeClients = serviceProvider.GetServices<IExchangeClient>();

        for (int i = 0; i < exchangeClients.Count() - 1; i++)
        {
            for (int j = i + 1; j < exchangeClients.Count(); j++)
            {
                yield return new(exchangeClients.ElementAt(i), exchangeClients.ElementAt(j));
            }
        }
    }
}
