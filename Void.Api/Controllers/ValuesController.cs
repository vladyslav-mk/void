using Microsoft.AspNetCore.Mvc;
using System.Threading;
using Void.Application.Brains;
using Void.Application.Exchanges.Bybit;
using Void.Application.Exchanges.Gate;

namespace Void.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ValuesController : ControllerBase
{
	private readonly IGateExchange gateExchange;
	private readonly IBybitExchange bybitExchange;

	public ValuesController(
		IGateExchange gateExchange,
		IBybitExchange bybitExchange)
	{
		this.gateExchange = gateExchange;
		this.bybitExchange = bybitExchange;
	}

	[HttpGet("list")]
	public async Task<ActionResult> Get(CancellationToken cancellationToken)
    {
        var bybitPairsTask = bybitExchange.GetAllSymbols(cancellationToken);
        var gatePairsTask = gateExchange.GetAllCurrencyPairs(cancellationToken);

        await Task.WhenAll(bybitPairsTask, gatePairsTask);
        (var bybitPairs, var gatePairs) = ((await bybitPairsTask).Result.List, await gatePairsTask);

        return Ok(bybitPairs.IntersectBy(gatePairs.Select(x => x.ComparisonName), x => x.ComparisonName).ToArray());
    }

	[HttpGet]
	public async Task<ActionResult> Get(decimal budget, string comparisonName, CancellationToken cancellationToken)
    {
        var bybitTickersTask = bybitExchange.GetAllTickers(cancellationToken);
		var gateTickersTask = gateExchange.GetAllTickers(cancellationToken);

		await Task.WhenAll(bybitTickersTask, gateTickersTask);
		(var bybitTickers, var gateTickers) = ((await bybitTickersTask).Result.List, await gateTickersTask);

        bybitTickers = bybitTickers.IntersectBy(gateTickers.Select(x => x.ComparisonName), x => x.ComparisonName).ToArray();
        gateTickers = gateTickers.IntersectBy(bybitTickers.Select(x => x.ComparisonName), x => x.ComparisonName).ToArray();

		var bybitTicker = bybitTickers.First(x => x.ComparisonName == comparisonName);
		var gateTicker = gateTickers.First(x => x.ComparisonName == bybitTicker.ComparisonName);

		var bybitOrderBookTask = bybitExchange.GetOrderBook(bybitTicker.Name, cancellationToken);
		var gateOrderBookTask = gateExchange.GetOrderBook(gateTicker.CurrencyPair, cancellationToken: cancellationToken);

		await Task.WhenAll(bybitOrderBookTask, gateOrderBookTask);
		(var bybitOrderBook, var gateOrderBook) = ((await bybitOrderBookTask).Result, await gateOrderBookTask);

		var bybitBid = bybitTicker.BestBid;
        var bybitAsk = bybitTicker.BestAsk;

        var gateBid = gateTicker.HighestBid;
        var gateAsk = gateTicker.LowestAsk;

		var bybitBids = bybitOrderBook.Bids.Select(x => new Order { Price = decimal.Parse(x[0]), Amount = decimal.Parse(x[1]) });
		var bybitAsks = bybitOrderBook.Asks.Select(x => new Order { Price = decimal.Parse(x[0]), Amount = decimal.Parse(x[1]) });

        var gateBids = gateOrderBook.Bids.Select(x => new Order { Price = decimal.Parse(x[0]), Amount = decimal.Parse(x[1]) });
        var gateAsks = gateOrderBook.Asks.Select(x => new Order { Price = decimal.Parse(x[0]), Amount = decimal.Parse(x[1]) });

		var orderBookBybitGate = new OrderBook(bybitBids, gateAsks);
		var orderBookGateBybit = new OrderBook(gateBids, bybitAsks);

        return Ok($"pair: {gateTicker.CurrencyPair}\nbybitBid: {bybitBid}\nbybitAsk: {bybitAsk}\ngateBid: {gateBid}\ngateAsk: {gateAsk}\n" +
			$"budget: {budget}$\n" +
            $"bybit >> gate = {(decimal.Parse(gateAsk) * 100 / decimal.Parse(bybitBid)) - 100:0.###}% ~ {orderBookGateBybit.CalculateProfit(budget):0.#########}$\n" +
            $"gate >> bybit = {(decimal.Parse(bybitAsk) * 100 / decimal.Parse(gateBid)) - 100:0.###}% ~ {orderBookBybitGate.CalculateProfit(budget):0.#########}$");
	}
}
