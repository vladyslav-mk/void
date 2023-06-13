namespace Void.Application.Exchanges.Kraken.Contracts;

public record KrakenWrapper<T> where T : class
{
    public required IDictionary<string, T> Result { get; init; }
}
