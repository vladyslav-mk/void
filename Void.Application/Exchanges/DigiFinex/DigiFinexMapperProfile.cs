using AutoMapper;
using Void.Application.Exchanges.Abstractions.Models;
using Void.Application.Exchanges.DigiFinex.Contracts;

namespace Void.Application.Exchanges.DigiFinex;

public class DigiFinexMapperProfile : Profile
{
	public DigiFinexMapperProfile()
	{
		CreateMap<DigiFinexTicker, Ticker>()
			.ForMember(dest => dest.Symbol, opt => opt.MapFrom(src => src.Symbol.Replace("_", string.Empty).ToUpper()))
			.ForMember(dest => dest.BidPrice, opt => opt.MapFrom(src => src.Buy))
			.ForMember(dest => dest.AskPrice, opt => opt.MapFrom(src => src.Sell));

		CreateMap<DigiFinexOrderBook, OrderBook>();
	}
}
