using Void.Application.Brains.Enumerations;
using Void.Application.Exchanges.Abstractions;

namespace Void.Application.Brains.ExchangeManagement.Abstractions
{
    public interface IExchangeManagementRegistry
    {
        IEnumerable<ExchangeManager> GetAllManagers();
        IExchange FindExchange(Exchange exchangeName);
    }
}