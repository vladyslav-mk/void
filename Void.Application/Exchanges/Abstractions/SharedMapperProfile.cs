using AutoMapper;
using Void.Application.Exchanges.Abstractions.Contracts;

namespace Void.Application.Exchanges.Abstractions;

public class SharedMapperProfile : Profile
{
	public SharedMapperProfile()
    {
        CreateMap<IEnumerable<string>, Order>()
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.ElementAt(0)))
            .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.ElementAt(1)));
    }
}
