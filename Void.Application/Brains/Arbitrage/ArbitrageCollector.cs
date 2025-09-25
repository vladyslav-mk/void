using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Void.Application.Brains.Arbitrage.Models;
using Void.Application.Brains.ExchangeManagement.Abstractions;

namespace Void.Application.Brains;

public sealed class ArbitrageCollector : BackgroundService
{
    private readonly IExchangeManagementRegistry exchangeManagementRegistry;
    private readonly ILogger<ArbitrageCollector> logger;

    public ArbitrageCollector(
        IExchangeManagementRegistry exchangeManagementRegistry,
        ILogger<ArbitrageCollector> logger)
    {
        this.exchangeManagementRegistry = exchangeManagementRegistry;
        this.logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Background service has been started...");
        
        try
        {
            while (stoppingToken.IsCancellationRequested is false)
            {
                foreach (var manager in exchangeManagementRegistry.GetAllManagers())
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

                        logger.LogInformation("{Output}", output);
                    }
                }
            }
        }
        catch (OperationCanceledException)
        {
            logger.LogInformation("Background service has been stopped...");
            throw;
        }
    }
}
