using Refit;
using Void.Application.Exchanges.KuCoin.Contracts;

namespace Void.Application.Exchanges.KuCoin;

public interface IKuCoinExchange
{
    [Get("/v2/symbols")]
    Task<KuCoinWrapper<IEnumerable<KuCoinSymbol>>> GetSymbolsList(CancellationToken cancellationToken = default);

    [Get("/v1/market/allTickers")]
    Task<KuCoinWrapper<KuCoinTickerList>> GetAllTickers(CancellationToken cancellationToken = default);

    [Get("/v1/market/orderbook/level2_20")]
    Task<KuCoinWrapper<KuCoinOrderBook>> GetPartOrderBook(string symbol, CancellationToken cancellationToken = default);
}
