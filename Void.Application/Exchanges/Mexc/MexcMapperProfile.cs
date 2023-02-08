using AutoMapper;
using Void.Application.Exchanges.Abstractions.Contracts;
using Void.Application.Exchanges.Mexc.Contracts;

namespace Void.Application.Exchanges.Mexc;

public class MexcMapperProfile : Profile
{
	public MexcMapperProfile()
	{
		CreateMap<MexcSymbol, Symbol>()
			.ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Symbol))
			.ForMember(dest => dest.Base, opt => opt.MapFrom(src => src.BaseAsset))
			.ForMember(dest => dest.Quote, opt => opt.MapFrom(src => src.QuoteAsset));

		CreateMap<MexcTicker, Ticker>()
            .ForMember(
				dest => dest.BidPrice, opt => opt.MapFrom(
					src => string.IsNullOrEmpty(src.BidPrice) ? decimal.Zero : decimal.Parse(src.BidPrice)))
			.ForMember(
				dest => dest.AskPrice, opt => opt.MapFrom(
					src => string.IsNullOrEmpty(src.AskPrice) ? decimal.Zero : decimal.Parse(src.AskPrice)));

		CreateMap<MexcOrderBook, OrderBook>();
    }
}
