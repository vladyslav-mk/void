using AutoMapper;
using Void.Application.Exchanges.Abstractions.Models;
using Void.Application.Exchanges.Kraken.Contracts;

namespace Void.Application.Exchanges.Kraken;

public class KrakenMapperProfile : Profile
{
	public KrakenMapperProfile()
	{
		CreateMap<KrakenTicker, Ticker>();
		CreateMap<KeyValuePair<string, KrakenTicker>, Ticker>()
			.ForMember(dest => dest.Symbol, opt => opt.MapFrom(src => src.Key))
			.IncludeMembers(src => src.Value);

        CreateMap<IEnumerable<object>, Order>()
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.ElementAt(0).ToString()))
            .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.ElementAt(1).ToString()));

        CreateMap<KrakenOrderBook, OrderBook>();
    }
}
