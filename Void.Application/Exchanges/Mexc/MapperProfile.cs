using AutoMapper;
using Void.Application.Exchanges.Abstractions.Contracts;
using Void.Application.Exchanges.Mexc.Contracts;

namespace Void.Application.Exchanges.Mexc;

public class MapperProfile : Profile
{
	public MapperProfile()
	{
		CreateMap<MexcSymbol, Symbol>()
			.ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Symbol))
			.ForMember(dest => dest.Base, opt => opt.MapFrom(src => src.BaseAsset))
			.ForMember(dest => dest.Quote, opt => opt.MapFrom(src => src.QuoteAsset));
	}
}
