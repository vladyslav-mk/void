using Microsoft.Extensions.DependencyInjection;
using Void.Application.Brains.Arbitrage.Abstractions;

namespace Void.Application.Brains.Arbitrage.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddArbitrage(this IServiceCollection services)
    {
        services.AddTransient<IArbitrageBookRegistry, ArbitrageBookRegistry>();
        services.AddHostedService<ArbitrageCollector>();
    }
}
