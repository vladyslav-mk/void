using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Void.Application.Brains.Enumerations;
using Void.Application.Brains.ExchangeManagement.Abstractions;
using Void.Application.Brains.ExchangeManagement.Options;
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

namespace Void.Application.Brains.ExchangeManagement;

public class ExchangeManagementRegistry : IExchangeManagementRegistry
{
    private readonly IServiceProvider serviceProvider;

    public ExchangeManagementRegistry(IServiceProvider serviceProvider)
    {
        this.serviceProvider = serviceProvider;
    }

    public IEnumerable<ExchangeManager> GetAllManagers()
    {
        var exchanges = serviceProvider.GetServices<IExchange>().ToArray();
        var options = serviceProvider.GetRequiredService<IOptionsMonitor<ExchangeManagerOptions>>();

        for (int i = 0; i < exchanges.Length - 1; i++)
        {
            for (int j = i + 1; j < exchanges.Length; j++)
            {
                yield return new(exchanges[i], exchanges[j], options);
            }
        }
    }

    public IExchange FindExchange(Exchange exchangeName)
    {
        var exchangeType = exchangeName switch
        {
            Exchange.BitMart => typeof(BitMartExchangeAdapter),
            Exchange.Bitrue => typeof(BitrueExchangeAdapter),
            Exchange.Bybit => typeof(BybitExchangeAdapter),
            Exchange.Coinstore => typeof(CoinstoreExchangeAdapter),
            Exchange.Gate => typeof(GateExchangeAdapter),
            Exchange.Huobi => typeof(HuobiExchangeAdapter),
            Exchange.Kraken => typeof(KrakenExchangeAdapter),
            Exchange.KuCoin => typeof(KuCoinExchangeAdapter),
            Exchange.Mexc => typeof(MexcExchangeAdapter),
            Exchange.Okx => typeof(OkxExchangeAdapter),
            Exchange.XtCom => typeof(XtComExchangeAdapter),
            _ => throw new NotImplementedException()
        };

        return serviceProvider.GetServices<IExchange>()
            .First(x => x.GetType() == exchangeType);
    }
}
