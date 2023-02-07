using AutoMapper;
using Void.Application.Exchanges.Abstractions.Contracts;
using Void.Application.Exchanges.Bybit.Contracts;

namespace Void.Application.Exchanges.Bybit;

public class BybitMapperProfile : Profile
{
	public BybitMapperProfile()
	{
		CreateMap<BybitSymbol, Symbol>()
			.ForMember(dest => dest.Base, opt => opt.MapFrom(src => src.BaseCoin))
			.ForMember(dest => dest.Quote, opt => opt.MapFrom(src => src.QuoteCoin));

		CreateMap<BybitTicker, Ticker>();

		CreateMap<BybitOrderBook, OrderBook>();
	}
}
