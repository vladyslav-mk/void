using Microsoft.AspNetCore.Mvc;
using Void.Api.Enumerations;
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

namespace Void.Api.Controllers
{
    public class ArbitrageControllerBase : ControllerBase
    {
        private readonly IServiceProvider serviceProvider;

        public ArbitrageControllerBase(IServiceProvider serviceProvider)
        {
            this.serviceProvider = serviceProvider;
        }

        protected async Task<ArbitrageBook?> GetArbitrageBook(
            string symbol, Exchange exchangeName, CancellationToken cancellationToken)
        {
            var exchange = GetExchange(exchangeName);
            var symbols = await exchange.GetAllTickers(cancellationToken);

            if (symbols.Any(x => x.Symbol == symbol))
            {
                var orderBook = await exchange.GetOrderBook(symbol, cancellationToken);
                if (orderBook is not null)
                    return new ArbitrageBook(orderBook.Bids, orderBook.Asks);
            }

            return null;
        }

        private IExchange GetExchange(Exchange exchangeName)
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
}