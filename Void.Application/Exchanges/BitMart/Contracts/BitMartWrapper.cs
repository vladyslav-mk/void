namespace Void.Application.Exchanges.BitMart.Contracts;

public record BitMartWrapper<T> where T : class
{
    public required T Data { get; init; }
}
