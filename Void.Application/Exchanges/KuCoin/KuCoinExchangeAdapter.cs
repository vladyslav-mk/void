using AutoMapper;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Models;

namespace Void.Application.Exchanges.KuCoin;

public sealed class KuCoinExchangeAdapter : IExchange
{
    private readonly IKuCoinExchange exchange;
    private readonly IMapper mapper;

    public KuCoinExchangeAdapter(IKuCoinExchange exchange, IMapper mapper)
	{
        this.exchange = exchange;
        this.mapper = mapper;
    }

    public async Task<IEnumerable<Ticker>> GetAllTickers(CancellationToken cancellationToken = default)
    {
        var response = await exchange.GetAllTickers(cancellationToken);
        return mapper.Map<IEnumerable<Ticker>>(response.Data.Ticker);
    }

    public async Task<OrderBook?> GetOrderBook(string symbol, CancellationToken cancellationToken = default)
    {
        var originalSymbol = await RestoreOriginalSymbol(symbol, cancellationToken);
        if (originalSymbol is null)
            return null;

        var response = await exchange.GetPartOrderBook(originalSymbol, cancellationToken);
        return mapper.Map<OrderBook>(response.Data);
    }

    private async Task<string?> RestoreOriginalSymbol(string baseSymbol, CancellationToken cancellationToken = default)
    {
        var response = await exchange.GetSymbolsList(cancellationToken);
        var originalSymbols = response.Data.Where(x => !x.IsMarginEnabled && x.EnableTrading);

        return originalSymbols!.FirstOrDefault(x => $"{x.BaseCurrency}{x.QuoteCurrency}" == baseSymbol)?.Symbol;
    }
}
