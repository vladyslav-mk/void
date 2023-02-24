using AutoMapper;
using Void.Application.Exchanges.Abstractions.Models;
using Void.Application.Exchanges.Bitrue.Contracts;

namespace Void.Application.Exchanges.Bitrue;

public class BitrueMapperProfile : Profile
{
	public BitrueMapperProfile()
	{
		CreateMap<BitrueTicker, Ticker>();

		CreateMap<BitrueOrderBook, OrderBook>();
	}
}
