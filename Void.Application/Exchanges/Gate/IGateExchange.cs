using Refit;
using Void.Application.Exchanges.Gate.Contracts;

namespace Void.Application.Exchanges.Gate;

public interface IGateExchange
{
    [Get("/spot/currency_pairs")]
    Task<CurrencyPair[]> GetAllCurrencyPairs();

    [Get("/spot/order_book")]
    Task<OrderBook> GetOrderBook([AliasAs("currency_pair")] string currencyPair);

    [Get("/spot/tickers")]
    Task<Ticker[]> GetAllTickers();
}
