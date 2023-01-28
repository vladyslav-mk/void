using Microsoft.AspNetCore.Mvc;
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
	public async Task<ActionResult> Get()
    {
        var bybitPairsTask = bybitExchange.GetAllSymbols();
        var gatePairsTask = gateExchange.GetAllCurrencyPairs();

        await Task.WhenAll(bybitPairsTask, gatePairsTask);
        (var bybitPairs, var gatePairs) = ((await bybitPairsTask).Result.List, await gatePairsTask);

        return Ok(bybitPairs.IntersectBy(gatePairs.Select(x => x.ComparisonName), x => x.ComparisonName).ToArray());
    }

	[HttpGet]
	public async Task<ActionResult> Get(decimal budget, string comparisonName)
    {
        var bybitPairsTask = bybitExchange.GetAllSymbols();
		var gatePairsTask = gateExchange.GetAllCurrencyPairs();

		await Task.WhenAll(bybitPairsTask, gatePairsTask);
		(var bybitPairs, var gatePairs) = ((await bybitPairsTask).Result.List, await gatePairsTask);

        bybitPairs = bybitPairs.IntersectBy(gatePairs.Select(x => x.ComparisonName), x => x.ComparisonName).ToArray();
        gatePairs = gatePairs.IntersectBy(bybitPairs.Select(x => x.ComparisonName), x => x.ComparisonName).ToArray();

		var bybitPair = bybitPairs.First(x => x.ComparisonName == comparisonName);
		var gatePair = gatePairs.First(x => x.ComparisonName == bybitPair.ComparisonName);

		var bybitOrderBookTask = bybitExchange.GetOrderBook(bybitPair.Name);
		var gateOrderBookTask = gateExchange.GetOrderBook(gatePair.Id);

		await Task.WhenAll(bybitOrderBookTask, gateOrderBookTask);
		(var bybitOrderBook, var gateOrderBook) = ((await bybitOrderBookTask).Result, await gateOrderBookTask);

		var bybitBid = bybitOrderBook.Bids.First().First();
        var bybitAsk = bybitOrderBook.Asks.First().First();

        var gateBid = gateOrderBook.Bids.First().First();
        var gateAsk = gateOrderBook.Asks.First().First();

		var bybitBids = bybitOrderBook.Bids.Select(x => new Order { Price = decimal.Parse(x[0]), Amount = decimal.Parse(x[1]) });
		var bybitAsks = bybitOrderBook.Asks.Select(x => new Order { Price = decimal.Parse(x[0]), Amount = decimal.Parse(x[1]) });

        var gateBids = gateOrderBook.Bids.Select(x => new Order { Price = decimal.Parse(x[0]), Amount = decimal.Parse(x[1]) });
        var gateAsks = gateOrderBook.Asks.Select(x => new Order { Price = decimal.Parse(x[0]), Amount = decimal.Parse(x[1]) });

		var orderBookBybitGate = new OrderBook(bybitBids, gateAsks);
		var orderBookGateBybit = new OrderBook(gateBids, bybitAsks);

        return Ok($"pair: {gatePair.Id}\nbybitBid: {bybitBid}\nbybitAsk: {bybitAsk}\ngateBid: {gateBid}\ngateAsk: {gateAsk}\n" +
			$"budget: {budget}$\n" +
            $"bybit >> gate = {(decimal.Parse(gateAsk) * 100 / decimal.Parse(bybitBid)) - 100:0.###}% ~ {orderBookGateBybit.CalculateProfit(budget):0.#########}$\n" +
            $"gate >> bybit = {(decimal.Parse(bybitAsk) * 100 / decimal.Parse(gateBid)) - 100:0.###}% ~ {orderBookBybitGate.CalculateProfit(budget):0.#########}$");
	}
}
