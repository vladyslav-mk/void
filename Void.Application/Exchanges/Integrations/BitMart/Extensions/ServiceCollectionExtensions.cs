using Microsoft.Extensions.DependencyInjection;
using Refit;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.BitMart;

namespace Void.Application.Exchanges.Integrations.BitMart.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddBitMartExchange(this IServiceCollection services)
    {
        services.AddRefitClient<IBitMartExchange>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api-cloud.bitmart.com/spot"));
        services.Decorate<IBitMartExchange, BitMartCachedExchangeProxy>();
        services.AddTransient<IExchange, BitMartExchangeAdapter>();
    }
}
