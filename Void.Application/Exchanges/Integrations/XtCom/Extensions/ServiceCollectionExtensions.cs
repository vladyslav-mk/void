using Microsoft.Extensions.DependencyInjection;
using Refit;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.XtCom;

namespace Void.Application.Exchanges.Integrations.XtCom.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddXtComExchange(this IServiceCollection services)
    {
        services.AddRefitClient<IXtComExchange>()
            .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://sapi.xt.com/v4"));
        services.Decorate<IXtComExchange, XtComCachedExchangeProxy>();
        services.AddTransient<IExchange, XtComExchangeAdapter>();
    }
}
