using Refit;
using Void.Application.Exchanges.Hotbit.Contracts;

namespace Void.Application.Exchanges.Hotbit;

public interface IHotbitExchange
{
    [Get("/allticker")]
    Task<HotbitTickerWrapper> GetAllTicker(CancellationToken cancellationToken = default);

    [Get("/order.depth")]
    Task<HotbitResultWrapper<HotbitOrderBook>> GetOrderDepth(string market, int limit = 50, string interval = "1e-12", CancellationToken cancellationToken = default);
}
