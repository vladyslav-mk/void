using Microsoft.Extensions.DependencyInjection;
using Refit;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.KuCoin;

namespace Void.Application.Exchanges.Integrations.KuCoin.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddKuCoinExchange(this IServiceCollection services)
    {
        services.AddRefitClient<IKuCoinExchange>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.kucoin.com/api"));
        services.Decorate<IKuCoinExchange, KuCoinCachedExchangeProxy>();
        services.AddTransient<IExchange, KuCoinExchangeAdapter>();
    }
}
