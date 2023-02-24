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

        CreateMap<KrakenOrderBook, OrderBook>();
    }
}
