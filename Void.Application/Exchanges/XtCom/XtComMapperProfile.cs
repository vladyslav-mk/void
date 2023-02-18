using AutoMapper;
using Void.Application.Exchanges.Abstractions.Models;
using Void.Application.Exchanges.XtCom.Contracts;

namespace Void.Application.Exchanges.XtCom;

public class XtComMapperProfile : Profile
{
	public XtComMapperProfile()
	{
		CreateMap<XtComTicker, Ticker>()
            .ForMember(dest => dest.Symbol, opt => opt.MapFrom(src => src.Symbol.Replace("_", string.Empty).ToUpper()));

		CreateMap<XtComOrderBook, OrderBook>();
	}
}
