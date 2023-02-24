using Microsoft.AspNetCore.Mvc;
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
    [ApiController]
    [Route("api/arbitrage")]
    public class ArbitrageController : ControllerBase
    {
        private readonly IServiceProvider serviceProvider;

        public ArbitrageController(IServiceProvider serviceProvider)
        {
            this.serviceProvider = serviceProvider;
        }

        [HttpGet("expected-total")]
        [ProducesResponseType(typeof(decimal), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<decimal>> GetExpectedTotal(
            string symbol, decimal amount, Exchange exchange, CancellationToken cancellationToken)
        {
            var arbitrageBook = await GetArbitrageBook(symbol, exchange, cancellationToken);

            if (arbitrageBook is null)
                return NotFound(symbol);

            return Ok(arbitrageBook.CalculateExpectedTotal(amount));
        }

        [HttpGet("affordable-amount")]
        [ProducesResponseType(typeof(decimal), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<decimal>> GetAffordableAmount(
            string symbol, decimal budget, Exchange exchange, CancellationToken cancellationToken)
        {
            var arbitrageBook = await GetArbitrageBook(symbol, exchange, cancellationToken);

            if (arbitrageBook is null)
                return NotFound(symbol);

            return Ok(arbitrageBook.CalculateAffordableAmount(budget));
        }

        private async Task<ArbitrageBook?> GetArbitrageBook(
            string symbol, Exchange exchange, CancellationToken cancellationToken)
        {
            var client = GetExchangeClient(exchange);

            var symbols = await client.GetAllTickers(cancellationToken);
            if (symbols.Any(x => x.Symbol == symbol))
            {
                var orderBook = await client.GetOrderBook(symbol, cancellationToken);
                return orderBook is not null ? new ArbitrageBook(orderBook.Bids, orderBook.Asks) : null;
            }
            return null;
        }

        public enum Exchange
        {
            BitMart,
            Bitrue,
            Bybit,
            Coinstore,
            Gate,
            Hotbit,
            Huobi,
            Kraken,
            KuCoin,
            Mexc,
            Okx,
            XtCom,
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

            var services = serviceProvider.GetServices<IExchangeClient>();
            return services.First(x => x.GetType() == clientType);
        }
    }
}
