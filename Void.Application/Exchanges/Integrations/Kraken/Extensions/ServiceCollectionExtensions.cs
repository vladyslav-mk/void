using Microsoft.Extensions.DependencyInjection;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Kraken;

namespace Void.Application.Exchanges.Integrations.Kraken.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddKrakenExchange(this IServiceCollection services)
    {
        services.AddHttpClient<IKrakenExchange, KrakenHttpClient>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.kraken.com"));
        services.Decorate<IKrakenExchange, KrakenCachedExchangeProxy>();
        services.AddTransient<IExchange, KrakenExchangeAdapter>();
    }
}
