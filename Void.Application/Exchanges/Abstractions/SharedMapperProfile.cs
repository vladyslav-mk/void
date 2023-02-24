using AutoMapper;
using System.Globalization;
using Void.Application.Exchanges.Abstractions.Models;

namespace Void.Application.Exchanges.Abstractions;

public class SharedMapperProfile : Profile
{
	public SharedMapperProfile()
    {
        CreateMap<string, decimal>()
            .ConvertUsing(src => string.IsNullOrEmpty(src)
                ? decimal.Zero
                : decimal.Parse(src, NumberStyles.Float, CultureInfo.InvariantCulture));

        CreateMap<IEnumerable<string>, Order>()
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.ElementAt(0)))
            .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.ElementAt(1)));

        CreateMap<IEnumerable<decimal>, Order>()
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.ElementAt(0)))
            .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.ElementAt(1)));

        CreateMap<IEnumerable<object>, Order>()
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.ElementAt(0).ToString()))
            .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.ElementAt(1).ToString()));
    }
}
