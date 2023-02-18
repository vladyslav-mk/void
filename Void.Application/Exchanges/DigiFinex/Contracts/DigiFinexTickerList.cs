namespace Void.Application.Exchanges.DigiFinex.Contracts;

public record DigiFinexTickerList
{
    public required IEnumerable<DigiFinexTicker> Ticker { get; init; }
}
