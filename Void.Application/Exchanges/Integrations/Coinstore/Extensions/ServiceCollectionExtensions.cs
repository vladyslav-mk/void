using Microsoft.Extensions.DependencyInjection;
using Refit;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Coinstore;

namespace Void.Application.Exchanges.Integrations.Coinstore.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddCoinstoreExchange(this IServiceCollection services)
    {
        services.AddRefitClient<ICoinstoreExchange>()
            .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.coinstore.com/api/v1"));
        services.Decorate<ICoinstoreExchange, CoinstoreCachedExchangeProxy>();
        services.AddTransient<IExchange, CoinstoreExchangeAdapter>();
    }
}
