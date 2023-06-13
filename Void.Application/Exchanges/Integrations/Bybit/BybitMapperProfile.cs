using AutoMapper;
using Void.Application.Exchanges.Bybit.Contracts;
using Void.Application.Exchanges.Models;

namespace Void.Application.Exchanges.Bybit;

public class BybitMapperProfile : Profile
{
	public BybitMapperProfile()
	{
		CreateMap<BybitTicker, Ticker>();

		CreateMap<BybitOrderBook, OrderBook>();
	}
}
