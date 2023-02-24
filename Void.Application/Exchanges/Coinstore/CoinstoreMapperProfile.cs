using AutoMapper;
using Void.Application.Exchanges.Abstractions.Models;
using Void.Application.Exchanges.Coinstore.Contracts;

namespace Void.Application.Exchanges.Coinstore;

public class CoinstoreMapperProfile : Profile
{
	public CoinstoreMapperProfile()
	{
		CreateMap<CoinstoreTicker, Ticker>()
			.ForMember(dest => dest.BidPrice, opt => opt.MapFrom(src => src.Bid))
			.ForMember(dest => dest.AskPrice, opt => opt.MapFrom(src => src.Ask));

		CreateMap<CoinstoreOrderBook, OrderBook>();
	}
}
