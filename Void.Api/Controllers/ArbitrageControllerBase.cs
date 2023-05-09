using Microsoft.AspNetCore.Mvc;
using Void.Api.Enumerations;
using Void.Application.Brains;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.BitMart;
using Void.Application.Exchanges.Bitrue;
using Void.Application.Exchanges.Bybit;
using Void.Application.Exchanges.Coinstore;
using Void.Application.Exchanges.Gate;
using Void.Application.Exchanges.Hotbit;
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
            string symbol, Exchange exchange, CancellationToken cancellationToken)
        {
            var client = GetExchangeClient(exchange);
            var symbols = await client.GetAllTickers(cancellationToken);

            if (symbols.Any(x => x.Symbol == symbol))
            {
                var orderBook = await client.GetOrderBook(symbol, cancellationToken);
                if (orderBook is not null)
                    return new ArbitrageBook(orderBook.Bids, orderBook.Asks);
            }

            return null;
        }

        private IExchangeClient GetExchangeClient(Exchange exchange)
        {
            var clientType = exchange switch
            {
                Exchange.BitMart => typeof(BitMartClient),
                Exchange.Bitrue => typeof(BitrueClient),
                Exchange.Bybit => typeof(BybitClient),
                Exchange.Coinstore => typeof(CoinstoreClient),
                Exchange.Gate => typeof(GateClient),
                Exchange.Hotbit => typeof(HotbitClient),
                Exchange.Huobi => typeof(HuobiClient),
                Exchange.Kraken => typeof(KrakenClient),
                Exchange.KuCoin => typeof(KuCoinClient),
                Exchange.Mexc => typeof(MexcClient),
                Exchange.Okx => typeof(OkxClient),
                Exchange.XtCom => typeof(XtComClient),
                _ => throw new NotImplementedException()
            };

            return serviceProvider.GetServices<IExchangeClient>()
                .First(x => x.GetType() == clientType);
        }
    }
}