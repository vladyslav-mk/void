using AutoMapper;
using Void.Application.Exchanges.Abstractions.Models;
using Void.Application.Exchanges.Bybit.Contracts;

namespace Void.Application.Exchanges.Bybit;

public class BybitMapperProfile : Profile
{
	public BybitMapperProfile()
	{
		CreateMap<BybitTicker, Ticker>();

		CreateMap<BybitOrderBook, OrderBook>();
	}
}
