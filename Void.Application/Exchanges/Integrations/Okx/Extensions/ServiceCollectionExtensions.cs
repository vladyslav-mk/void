using Microsoft.Extensions.DependencyInjection;
using Refit;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Okx;

namespace Void.Application.Exchanges.Integrations.Okx.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddOkxExchange(this IServiceCollection services)
    {
        services.AddRefitClient<IOkxExchange>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://www.okx.com/api/v5"));
        services.Decorate<IOkxExchange, OkxCachedExchangeProxy>();
        services.AddTransient<IExchange, OkxExchangeAdapter>();
    }
}
