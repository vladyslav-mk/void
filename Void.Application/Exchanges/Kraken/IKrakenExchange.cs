using Void.Application.Exchanges.Kraken.Contracts;

namespace Void.Application.Exchanges.Kraken;

public interface IKrakenExchange
{
    Task<KrakenWrapper<KrakenTicker>> GetTickerInformation(CancellationToken cancellationToken = default);
    
    Task<KrakenWrapper<KrakenOrderBook>> GetOrderBook(string pair, int count = 100, CancellationToken cancellationToken = default);
}
