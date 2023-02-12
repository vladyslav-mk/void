using AutoMapper;
using Void.Application.Exchanges.Abstractions.Models;
using Void.Application.Exchanges.KuCoin.Contracts;

namespace Void.Application.Exchanges.KuCoin;

public class KuCoinMapperProfile : Profile
{
	public KuCoinMapperProfile()
	{
		CreateMap<KuCoinSymbol, Symbol>()
			.ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Symbol.Replace("-", string.Empty)))
			.ForMember(dest => dest.Base, opt => opt.MapFrom(src => src.BaseCurrency))
			.ForMember(dest => dest.Quote, opt => opt.MapFrom(src => src.QuoteCurrency));

		CreateMap<KuCoinTicker, Ticker>()
            .ForMember(dest => dest.Symbol, opt => opt.MapFrom(src => src.Symbol.Replace("-", string.Empty)))
            .ForMember(dest => dest.BidPrice, opt => opt.MapFrom(src => src.Sell))
            .ForMember(dest => dest.AskPrice, opt => opt.MapFrom(src => src.Buy));

		CreateMap<KuCoinOrderBook, OrderBook>();
	}
}
