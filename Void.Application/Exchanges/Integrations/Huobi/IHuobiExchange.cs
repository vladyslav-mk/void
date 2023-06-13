using Refit;
using Void.Application.Exchanges.Huobi.Contracts;

namespace Void.Application.Exchanges.Huobi;

public interface IHuobiExchange
{
    [Get("/market/tickers")]
    Task<HuobiDataWrapper<IEnumerable<HuobiTicker>>> GetLatestTickersForAllPairs(CancellationToken cancellationToken = default);

    [Get("/market/depth")]
    Task<HuobiTickWrapper<HuobiOrderBook>> GetMarketDepth(string symbol, string type = "step0", CancellationToken cancellationToken = default);
}
