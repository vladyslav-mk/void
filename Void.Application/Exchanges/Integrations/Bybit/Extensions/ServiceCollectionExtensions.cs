using Microsoft.Extensions.DependencyInjection;
using Refit;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Bybit;

namespace Void.Application.Exchanges.Integrations.Bybit.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddBybitExchange(this IServiceCollection services)
    {
        services.AddRefitClient<IBybitExchange>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.bybit.com/spot/v3"));
        services.Decorate<IBybitExchange, BybitCachedExchangeProxy>();
        services.AddTransient<IExchange, BybitExchangeAdapter>();
    }
}
