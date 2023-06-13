using Microsoft.Extensions.DependencyInjection;
using Refit;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Gate;

namespace Void.Application.Exchanges.Integrations.Gate.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddGateExchange(this IServiceCollection services)
    {
        services.AddRefitClient<IGateExchange>()
            .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.gateio.ws/api/v4"));
        services.Decorate<IGateExchange, GateCachedExchangeProxy>();
        services.AddTransient<IExchange, GateExchangeAdapter>();
    }
}
