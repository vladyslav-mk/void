using System.Text.Json.Serialization;

namespace Void.Application.Exchanges.DigiFinex.Contracts;

public record DigiFinexTicker
{
    public required string Symbol { get; init; }

    public decimal? Buy { get; init; }

    public decimal? Sell { get; init; }
}
