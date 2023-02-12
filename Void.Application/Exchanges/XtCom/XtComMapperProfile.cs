using AutoMapper;
using Void.Application.Exchanges.Abstractions.Models;
using Void.Application.Exchanges.XtCom.Contracts;

namespace Void.Application.Exchanges.XtCom;

public class XtComMapperProfile : Profile
{
	public XtComMapperProfile()
	{
		CreateMap<XtComSymbol, Symbol>()
			.ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Symbol.Replace("_", string.Empty).ToUpper()))
			.ForMember(dest => dest.Base, opt => opt.MapFrom(src => src.BaseCurrency.ToUpper()))
			.ForMember(dest => dest.Quote, opt => opt.MapFrom(src => src.QuoteCurrency.ToUpper()));

		CreateMap<XtComTicker, Ticker>()
            .ForMember(dest => dest.Symbol, opt => opt.MapFrom(src => src.Symbol.Replace("_", string.Empty).ToUpper()));

		CreateMap<XtComOrderBook, OrderBook>();
	}
}
