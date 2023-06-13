using Microsoft.Extensions.DependencyInjection;
using Refit;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Bitrue;

namespace Void.Application.Exchanges.Integrations.Bitrue.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddBitrueExchange(this IServiceCollection services)
    {
        services.AddRefitClient<IBitrueExchange>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://openapi.bitrue.com/api/v1"));
        services.Decorate<IBitrueExchange, BitrueCachedExchangeProxy>();
        services.AddTransient<IExchange, BitrueExchangeAdapter>();
    }
}
