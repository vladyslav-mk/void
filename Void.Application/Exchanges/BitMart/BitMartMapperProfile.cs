using AutoMapper;
using Void.Application.Exchanges.Abstractions.Models;
using Void.Application.Exchanges.BitMart.Contracts;

namespace Void.Application.Exchanges.BitMart;

public class BitMartMapperProfile : Profile
{
	public BitMartMapperProfile()
	{
		CreateMap<BitMartSymbol, Symbol>()
			.ForMember(dest => dest.Name, opt => opt.MapFrom(x => x.Symbol.Replace("_", string.Empty)))
			.ForMember(dest => dest.Base, opt => opt.MapFrom(x => x.BaseCurrency))
			.ForMember(dest => dest.Quote, opt => opt.MapFrom(x => x.QuoteCurrency));

		CreateMap<BitMartTicker, Ticker>()
			.ForMember(dest => dest.Symbol, opt => opt.MapFrom(x => x.Symbol.Replace("_", string.Empty)))
			.ForMember(dest => dest.BidPrice, opt => opt.MapFrom(x => x.BestBid))
			.ForMember(dest => dest.AskPrice, opt => opt.MapFrom(x => x.BestAsk));

		CreateMap<BitMartOrder, Order>();

		CreateMap<BitMartOrderBook, OrderBook>()
			.ForMember(dest => dest.Bids, opt => opt.MapFrom(x => x.Buys))
			.ForMember(dest => dest.Asks, opt => opt.MapFrom(x => x.Sells));
    }
}
