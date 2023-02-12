using Refit;
using Void.Application.Exchanges.Gate.Contracts;

namespace Void.Application.Exchanges.Gate;

public interface IGateExchange
{
    [Get("/spot/currency_pairs")]
    Task<IEnumerable<GateCurrencyPair>> GetAllCurrencyPairs(CancellationToken cancellationToken = default);

    [Get("/spot/tickers")]
    Task<IEnumerable<GateTicker>> GetAllTickers(CancellationToken cancellationToken = default);

    [Get("/spot/order_book")]
    Task<GateOrderBook> GetOrderBook([AliasAs("currency_pair")] string currencyPair, [AliasAs("limit")] int limit = 20, CancellationToken cancellationToken = default);
}
