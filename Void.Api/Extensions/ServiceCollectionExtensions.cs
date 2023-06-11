using Refit;
using Void.Application.Brains;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.BitMart;
using Void.Application.Exchanges.Bitrue;
using Void.Application.Exchanges.Bybit;
using Void.Application.Exchanges.Coinstore;
using Void.Application.Exchanges.Gate;
using Void.Application.Exchanges.Huobi;
using Void.Application.Exchanges.Kraken;
using Void.Application.Exchanges.KuCoin;
using Void.Application.Exchanges.Mexc;
using Void.Application.Exchanges.Okx;
using Void.Application.Exchanges.XtCom;

namespace Void.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddCollector(this IServiceCollection services, ConfigurationManager configuration)
    {
        services.AddHostedService<ArbitrageCollector>();
        services.Configure<ExchangeManagerOptions>(configuration.GetSection(nameof(ExchangeManagerOptions)));
    }

    public static void AddBitMartExchange(this IServiceCollection services)
    {
        services.AddRefitClient<IBitMartExchange>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api-cloud.bitmart.com/spot"));
        services.Decorate<IBitMartExchange, BitMartCachedExchangeProxy>();
        services.AddTransient<IExchange, BitMartExchangeAdapter>();
    }

    public static void AddBitrueExchange(this IServiceCollection services)
    {
        services.AddRefitClient<IBitrueExchange>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://openapi.bitrue.com/api/v1"));
        services.Decorate<IBitrueExchange, BitrueCachedExchangeProxy>();
        services.AddTransient<IExchange, BitrueExchangeAdapter>();
    }

    public static void AddBybitExchange(this IServiceCollection services)
    {
        services.AddRefitClient<IBybitExchange>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.bybit.com/spot/v3"));
        services.Decorate<IBybitExchange, BybitCachedExchangeProxy>();
        services.AddTransient<IExchange, BybitExchangeAdapter>();
    }

    public static void AddCoinstoreExchange(this IServiceCollection services)
    {
        services.AddRefitClient<ICoinstoreExchange>()
            .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.coinstore.com/api/v1"));
        services.Decorate<ICoinstoreExchange, CoinstoreCachedExchangeProxy>();
        services.AddTransient<IExchange, CoinstoreExchangeAdapter>();
    }

    public static void AddGateExchange(this IServiceCollection services)
    {
        services.AddRefitClient<IGateExchange>()
            .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.gateio.ws/api/v4"));
        services.Decorate<IGateExchange, GateCachedExchangeProxy>();
        services.AddTransient<IExchange, GateExchangeAdapter>();
    }

    public static void AddHuobiExchange(this IServiceCollection services)
    {
        services.AddRefitClient<IHuobiExchange>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.huobi.pro"));
        services.Decorate<IHuobiExchange, HuobiCachedExchangeProxy>();
        services.AddTransient<IExchange, HuobiExchangeAdapter>();
    }

    public static void AddKrakenExchange(this IServiceCollection services)
    {
        services.AddHttpClient<IKrakenExchange, KrakenHttpClient>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.kraken.com"));
        services.Decorate<IKrakenExchange, KrakenCachedExchangeProxy>();
        services.AddTransient<IExchange, KrakenExchangeAdapter>();
    }

    public static void AddKuCoinExchange(this IServiceCollection services)
    {
        services.AddRefitClient<IKuCoinExchange>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.kucoin.com/api"));
        services.Decorate<IKuCoinExchange, KuCoinCachedExchangeProxy>();
        services.AddTransient<IExchange, KuCoinExchangeAdapter>();
    }

    public static void AddMexcExchange(this IServiceCollection services)
    {
        services.AddRefitClient<IMexcExchange>()
            .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.mexc.com/api/v3"));
        services.Decorate<IMexcExchange, MexcCachedExchangeProxy>();
        services.AddTransient<IExchange, MexcExchangeAdapter>();
    }

    public static void AddOkxExchange(this IServiceCollection services)
    {
        services.AddRefitClient<IOkxExchange>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://www.okx.com/api/v5"));
        services.Decorate<IOkxExchange, OkxCachedExchangeProxy>();
        services.AddTransient<IExchange, OkxExchangeAdapter>();
    }

    public static void AddXtComExchange(this IServiceCollection services)
    {
        services.AddRefitClient<IXtComExchange>()
            .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://sapi.xt.com/v4"));
        services.Decorate<IXtComExchange, XtComCachedExchangeProxy>();
        services.AddTransient<IExchange, XtComExchangeAdapter>();
    }
}
