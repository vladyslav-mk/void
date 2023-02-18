namespace Void.Application.Exchanges.DigiFinex.Contracts;

public record DigiFinexOrderBook
{
    public required IEnumerable<IEnumerable<decimal>> Bids { get; init; }

    public required IEnumerable<IEnumerable<decimal>> Asks { get; init; }
}
