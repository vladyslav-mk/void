using AutoMapper;
using Void.Application.Exchanges.Bitrue.Contracts;
using Void.Application.Exchanges.Models;

namespace Void.Application.Exchanges.Bitrue;

public class BitrueMapperProfile : Profile
{
	public BitrueMapperProfile()
	{
		CreateMap<BitrueTicker, Ticker>();

		CreateMap<BitrueOrderBook, OrderBook>();
	}
}
