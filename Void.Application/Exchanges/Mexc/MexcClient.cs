using AutoMapper;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.Abstractions.Contracts;

namespace Void.Application.Exchanges.Mexc;

public class MexcClient : IExchangeClient
{
    private readonly IMexcExchange exchange;
    private readonly IMapper mapper;

    public MexcClient(IMexcExchange exchange, IMapper mapper)
    {
        this.exchange = exchange;
        this.mapper = mapper;
    }

    public async Task<Symbol[]> GetAllSymbols(CancellationToken cancellationToken = default)
    {
        var symbols = await exchange.GetExchangeInfo(cancellationToken);
        
        return mapper.Map<Symbol[]>(symbols);
    }
}
