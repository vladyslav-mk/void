using AutoMapper;
using Void.Application.Exchanges.Abstractions.Models;
using Void.Application.Exchanges.Hotbit.Contracts;

namespace Void.Application.Exchanges.Hotbit;

public class HotbitMapperProfile : Profile
{
	public HotbitMapperProfile()
	{
		CreateMap<HotbitTicker, Ticker>()
			.ForMember(dest => dest.Symbol, opt => opt.MapFrom(src => src.Symbol.Replace("_", string.Empty)))
            .ForMember(dest => dest.BidPrice, opt => opt.MapFrom(src => src.Buy))
            .ForMember(dest => dest.AskPrice, opt => opt.MapFrom(src => src.Sell));

        CreateMap<HotbitOrderBook, OrderBook>();
	}
}
