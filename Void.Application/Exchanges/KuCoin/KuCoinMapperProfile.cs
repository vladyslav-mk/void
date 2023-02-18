using AutoMapper;
using Void.Application.Exchanges.Abstractions.Models;
using Void.Application.Exchanges.KuCoin.Contracts;

namespace Void.Application.Exchanges.KuCoin;

public class KuCoinMapperProfile : Profile
{
	public KuCoinMapperProfile()
	{
		CreateMap<KuCoinTicker, Ticker>()
            .ForMember(dest => dest.Symbol, opt => opt.MapFrom(src => src.Symbol.Replace("-", string.Empty)))
            .ForMember(dest => dest.BidPrice, opt => opt.MapFrom(src => src.Buy))
            .ForMember(dest => dest.AskPrice, opt => opt.MapFrom(src => src.Sell));

		CreateMap<KuCoinOrderBook, OrderBook>();
	}
}
