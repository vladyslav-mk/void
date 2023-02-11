using AutoMapper;
using System.Globalization;
using Void.Application.Exchanges.Abstractions.Models;
using Void.Application.Exchanges.Bybit.Contracts;

namespace Void.Application.Exchanges.Bybit;

public class BybitMapperProfile : Profile
{
	public BybitMapperProfile()
	{
		CreateMap<BybitSymbol, Symbol>()
			.ForMember(dest => dest.Base, opt => opt.MapFrom(src => src.BaseCoin))
			.ForMember(dest => dest.Quote, opt => opt.MapFrom(src => src.QuoteCoin));

		CreateMap<BybitTicker, Ticker>()
            .ForMember(
                dest => dest.BidPrice, opt => opt.MapFrom(
                    src => string.IsNullOrEmpty(src.BidPrice) ? decimal.Zero : decimal.Parse(src.BidPrice, CultureInfo.InvariantCulture)))
            .ForMember(
                dest => dest.AskPrice, opt => opt.MapFrom(
                    src => string.IsNullOrEmpty(src.AskPrice) ? decimal.Zero : decimal.Parse(src.AskPrice, CultureInfo.InvariantCulture)));

		CreateMap<BybitOrderBook, OrderBook>();
	}
}
