using Microsoft.Extensions.DependencyInjection;
using Refit;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Mexc;

namespace Void.Application.Exchanges.Integrations.Mexc.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddMexcExchange(this IServiceCollection services)
    {
        services.AddRefitClient<IMexcExchange>()
            .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.mexc.com/api/v3"));
        services.Decorate<IMexcExchange, MexcCachedExchangeProxy>();
        services.AddTransient<IExchange, MexcExchangeAdapter>();
    }
}
