using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Void.Application.Brains.ExchangeManagement;
using Void.Application.Brains.ExchangeManagement.Abstractions;
using Void.Application.Brains.ExchangeManagement.Options;

namespace Void.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddExchangeManagement(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddTransient<IExchangeManagementRegistry, ExchangeManagementRegistry>();
        services.Configure<ExchangeManagerOptions>(configuration.GetSection(nameof(ExchangeManagerOptions)));
    }
}
