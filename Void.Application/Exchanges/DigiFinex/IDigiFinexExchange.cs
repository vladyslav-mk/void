using Refit;
using Void.Application.Exchanges.DigiFinex.Contracts;

namespace Void.Application.Exchanges.DigiFinex;

public interface IDigiFinexExchange
{
    [Get("/spot/symbols")]
    Task<DigiFinexSymbolList> GetSpotTradingPairSymbol(CancellationToken cancellationToken = default);

    [Get("/ticker")]
    Task<DigiFinexTickerList> GetTickerPrice(CancellationToken cancellationToken = default);

    [Get("/order_book")]
    Task<DigiFinexOrderBook> GetOrderBook(string symbol, int limit = 10, CancellationToken cancellationToken = default);
}
