using AutoMapper;
using Void.Application.Exchanges.Models;
using Void.Application.Exchanges.Okx.Contracts;

namespace Void.Application.Exchanges.Okx;

public class OkxMapperProfile : Profile
{
	public OkxMapperProfile()
	{
		CreateMap<OkxTicker, Ticker>()
			.ForMember(dest => dest.Symbol, opt => opt.MapFrom(src => src.InstId.Replace("-", string.Empty)));

		CreateMap<OkxOrderBook, OrderBook>();
	}
}
