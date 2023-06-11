using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Void.Application.Exchanges.Abstractions;

namespace Void.Application.Brains;

public sealed class ArbitrageCollector : BackgroundService
{
    private readonly IServiceProvider serviceProvider;
    private readonly ILogger<ArbitrageCollector> logger;

    public ArbitrageCollector(IServiceProvider serviceProvider, ILogger<ArbitrageCollector> logger)
    {
        this.serviceProvider = serviceProvider;
        this.logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            while (stoppingToken.IsCancellationRequested is false)
            {
                foreach (var manager in GetExchangeManagers())
                {
                    var pairedTickers = await manager.GetPairedTickers(stoppingToken);

                    await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);

                    foreach (var arbitrageReferral in manager.GetArbitrageReferrals(pairedTickers))
                    {
                        var arbitrageBook = await manager.GetArbitrageBook(arbitrageReferral, stoppingToken);
                        if (arbitrageBook is null)
                            continue;

                        await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);

                        var output = new ArbitrageOutput(
                            manager.FooExchange.GetType(),
                            manager.BarExchange.GetType(),
                            arbitrageBook,
                            arbitrageReferral);

                        logger.LogWarning(output.ToString());
                    }
                }
            }
        }
        catch (TaskCanceledException)
        {
            logger.LogError("Background service has been stopped...");
        }
        catch (Exception e)
        {
            logger.LogError(e.Message, e);
        }
    }

    private IEnumerable<ExchangeManager> GetExchangeManagers()
    {
        var options = serviceProvider.GetRequiredService<IOptionsMonitor<ExchangeManagerOptions>>();
        var exchanges = serviceProvider.GetServices<IExchange>();
        var numberOfExchanges = exchanges.Count();

        for (int i = 0; i < numberOfExchanges - 1; i++)
        {
            for (int j = i + 1; j < numberOfExchanges; j++)
            {
                yield return new(exchanges.ElementAt(i), exchanges.ElementAt(j), options);
            }
        }
    }
}
