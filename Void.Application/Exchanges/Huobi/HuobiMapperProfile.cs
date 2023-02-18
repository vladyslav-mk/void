using AutoMapper;
using Void.Application.Exchanges.Abstractions.Models;
using Void.Application.Exchanges.Huobi.Contracts;

namespace Void.Application.Exchanges.Huobi;

public class HuobiMapperProfile : Profile
{
	public HuobiMapperProfile()
	{
		CreateMap<HuobiTicker, Ticker>()
			.ForMember(dest => dest.Symbol, opt => opt.MapFrom(src => src.Symbol.ToUpper()))
			.ForMember(dest => dest.BidPrice, opt => opt.MapFrom(src => src.Bid))
			.ForMember(dest => dest.AskPrice, opt => opt.MapFrom(src => src.Ask));

		CreateMap<HuobiOrderBook, OrderBook>();
	}
}
