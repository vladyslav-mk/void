namespace Void.Application.Exchanges.Huobi.Contracts;

public record HuobiTickWrapper<T> where T : class
{
    public required T Tick { get; init; }
}
