using Refit;
using Void.Application.Exchanges.Bitrue.Contracts;

namespace Void.Application.Exchanges.Bitrue;

public interface IBitrueExchange
{
    [Get("/ticker/24hr")]
    Task<IEnumerable<BitrueTicker>> GetDailyTickerPriceChangeStatistics(CancellationToken cancellationToken = default);

    [Get("/depth")]
    Task<BitrueOrderBook> GetOrderBook(string symbol, int limit = 100, CancellationToken cancellationToken = default);
}
