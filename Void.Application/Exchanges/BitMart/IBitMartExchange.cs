using Refit;
using Void.Application.Exchanges.BitMart.Contracts;

namespace Void.Application.Exchanges.BitMart;

public interface IBitMartExchange
{
    [Get("/v1/symbols/details")]
    public Task<BitMartWrapper<BitMartSymbolList>> GetListOfTradingPairDetails(CancellationToken cancellationToken = default);

    [Get("/v2/ticker")]
    public Task<BitMartWrapper<BitMartTickerList>> GetTickerOfAllPairs(CancellationToken cancellationToken = default);

    [Get("/v1/symbols/book")]
    public Task<BitMartWrapper<BitMartOrderBook>> GetDepth(string symbol, CancellationToken cancellationToken = default);
}
