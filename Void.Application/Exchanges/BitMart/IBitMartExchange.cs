using Refit;
using Void.Application.Exchanges.BitMart.Contracts;

namespace Void.Application.Exchanges.BitMart;

public interface IBitMartExchange
{
    [Get("/symbols/details")]
    public Task<BitMartWrapper<BitMartSymbolList>> GetListOfTradingPairDetails(CancellationToken cancellationToken = default);

    [Get("/ticker")]
    public Task<BitMartWrapper<BitMartTickerList>> GetTickerOfAllPairs(CancellationToken cancellationToken = default);

    [Get("/symbols/book")]
    public Task<BitMartWrapper<BitMartOrderBook>> GetDepth(string symbol, int precision, int size = 20, CancellationToken cancellationToken = default);
}
