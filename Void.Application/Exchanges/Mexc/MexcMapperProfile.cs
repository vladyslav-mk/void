using AutoMapper;
using System.Globalization;
using Void.Application.Exchanges.Abstractions.Models;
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
					src => string.IsNullOrEmpty(src.BidPrice) ? decimal.Zero : decimal.Parse(src.BidPrice, CultureInfo.InvariantCulture)))
			.ForMember(
				dest => dest.AskPrice, opt => opt.MapFrom(
					src => string.IsNullOrEmpty(src.AskPrice) ? decimal.Zero : decimal.Parse(src.AskPrice, CultureInfo.InvariantCulture)));

		CreateMap<MexcOrderBook, OrderBook>();
    }
}
