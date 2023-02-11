using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Void.Application.Exchanges.Abstractions;

namespace Void.Application.Brains;

public sealed class Collector : BackgroundService
{
    private readonly IServiceProvider serviceProvider;
    private readonly ExchangeManagerOptions options;
    private readonly ILogger<Collector> logger;

    public Collector(
        IServiceProvider serviceProvider,
        IOptions<ExchangeManagerOptions> options,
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

                    foreach (var referral in manager.GetArbitrageReferrals(pairedTickers))
                    {
                        var arbitrageBook = await manager.GetArbitrageBook(referral, stoppingToken);
                        
                        var fooClientName = manager.FooClient.GetType().Name.Replace("Client", string.Empty);
                        var barClientName = manager.BarClient.GetType().Name.Replace("Client", string.Empty);

                        var symbol = referral.Symbol;
                        var budget = arbitrageBook.CalculateProfitableBudget();
                        var profit = arbitrageBook.CalculateProfit(budget);
                        var revenue = budget + profit;
                        var resultPersentage = ((revenue - budget) / revenue) * 100;

                        if (resultPersentage < options.MinProfitPercentage)
                            continue;

                        var percentage = referral.ProfitPercentage;
                        var direction = referral.FromFooToBar
                            ? $"{fooClientName} >> {barClientName}"
                            : $"{barClientName} >> {fooClientName}";

                        var bids = string.Concat(arbitrageBook.Bids.Take(5).Select(x => $"\t{x.Price:0.00000000}$ - {x.Amount:0.########}\n"));
                        var asks = string.Concat(arbitrageBook.Asks.Take(5).Reverse().Select(x => $"\t{x.Price:0.00000000}$ - {x.Amount:0.########}\n"));

                        var output =
                            $"{budget:0.00$} | " +
                            $"{direction} => {symbol} ≈ {profit:+0.00$;-0.00$} " +
                            $"({percentage:+0.00;-0.00}% => {resultPersentage:+0.00;-0.00}%)\n\n" +
                            $"\tasks:\n{asks}\n" +
                            $"\tbids:\n{bids}\n";

                        logger.LogWarning(output);

                        var filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDoc‌​uments), "result.txt");
                        await File.WriteAllTextAsync(filePath, output, stoppingToken);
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
                yield return new(exchangeClients.ElementAt(i), exchangeClients.ElementAt(j), options);
            }
        }
    }
}
