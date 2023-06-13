using AutoMapper;
using Void.Application.Exchanges.Mexc.Contracts;
using Void.Application.Exchanges.Models;

namespace Void.Application.Exchanges.Mexc;

public class MexcMapperProfile : Profile
{
	public MexcMapperProfile()
	{
		CreateMap<MexcTicker, Ticker>();

		CreateMap<MexcOrderBook, OrderBook>();
    }
}
