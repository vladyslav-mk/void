using AutoMapper;
using Void.Application.Exchanges.Abstractions.Models;
using Void.Application.Exchanges.Gate.Contracts;

namespace Void.Application.Exchanges.Gate;

public class GateMapperProfile : Profile
{
	public GateMapperProfile()
	{
		CreateMap<GateTicker, Ticker>()
			.ForMember(dest => dest.Symbol, opt => opt.MapFrom(src => src.CurrencyPair.Replace("_", string.Empty)))
			.ForMember(dest => dest.BidPrice, opt => opt.MapFrom(src => src.HighestBid))
			.ForMember(dest => dest.AskPrice, opt => opt.MapFrom(src => src.LowestAsk));

		CreateMap<GateOrderBook, OrderBook>();
    }
}
