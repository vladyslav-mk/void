using AutoMapper;
using System.Globalization;
using Void.Application.Exchanges.Abstractions.Models;
using Void.Application.Exchanges.Gate.Contracts;

namespace Void.Application.Exchanges.Gate;

public class GateMapperProfile : Profile
{
	public GateMapperProfile()
	{
		CreateMap<GateCurrencyPair, Symbol>()
			.ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Id.Replace("_", string.Empty)))
			.ForMember(dest => dest.Base, opt => opt.MapFrom(src => src.BaseCoin))
			.ForMember(dest => dest.Quote, opt => opt.MapFrom(src => src.QuoteCoin));

		CreateMap<GateTicker, Ticker>()
			.ForMember(dest => dest.Symbol, opt => opt.MapFrom(src => src.CurrencyPair.Replace("_", string.Empty)))
			.ForMember(
                dest => dest.BidPrice, opt => opt.MapFrom(
                    src => string.IsNullOrEmpty(src.HighestBid) ? decimal.Zero : decimal.Parse(src.HighestBid, CultureInfo.InvariantCulture)))
			.ForMember(
                dest => dest.AskPrice, opt => opt.MapFrom(
                    src => string.IsNullOrEmpty(src.LowestAsk) ? decimal.Zero : decimal.Parse(src.LowestAsk, CultureInfo.InvariantCulture)));

		CreateMap<GateOrderBook, OrderBook>();
    }
}
