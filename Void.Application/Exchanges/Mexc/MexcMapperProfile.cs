using AutoMapper;
using Void.Application.Exchanges.Abstractions.Models;
using Void.Application.Exchanges.Mexc.Contracts;

namespace Void.Application.Exchanges.Mexc;

public class MexcMapperProfile : Profile
{
	public MexcMapperProfile()
	{
		CreateMap<MexcTicker, Ticker>();

		CreateMap<MexcOrderBook, OrderBook>();
    }
}
