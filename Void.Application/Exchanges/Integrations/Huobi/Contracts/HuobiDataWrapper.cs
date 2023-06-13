namespace Void.Application.Exchanges.Huobi.Contracts;

public record HuobiDataWrapper<T> where T : class
{
    public required T Data { get; init; }
}
