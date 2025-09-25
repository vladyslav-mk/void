using Void.Application.Brains.Arbitrage.Abstractions;
using Void.Application.Brains.Arbitrage.Models;
using Void.Application.Brains.Enumerations;
using Void.Application.Brains.ExchangeManagement.Abstractions;

namespace Void.Application.Brains;

public class ArbitrageBookRegistry : IArbitrageBookRegistry
{
    private readonly IExchangeManagementRegistry exchangeManagementRegistry;

    public ArbitrageBookRegistry(IExchangeManagementRegistry exchangeManagementRegistry)
    {
        this.exchangeManagementRegistry = exchangeManagementRegistry;
    }

    public async Task<ArbitrageBook?> Find(
        string symbol, Exchange exchangeName, CancellationToken cancellationToken = default)
    {
        var exchange = exchangeManagementRegistry.FindExchange(exchangeName);
        var symbols = await exchange.GetAllTickers(cancellationToken);

        if (symbols.Any(x => x.Symbol == symbol))
        {
            var orderBook = await exchange.GetOrderBook(symbol, cancellationToken);
            if (orderBook is not null)
                return new ArbitrageBook(orderBook.Bids, orderBook.Asks);
        }

        return null;
    }
}