using Microsoft.Extensions.DependencyInjection;
using Refit;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Huobi;

namespace Void.Application.Exchanges.Integrations.Huobi.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddHuobiExchange(this IServiceCollection services)
    {
        services.AddRefitClient<IHuobiExchange>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.huobi.pro"));
        services.Decorate<IHuobiExchange, HuobiCachedExchangeProxy>();
        services.AddTransient<IExchange, HuobiExchangeAdapter>();
    }
}
