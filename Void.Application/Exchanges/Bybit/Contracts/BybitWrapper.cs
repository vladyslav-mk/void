namespace Void.Application.Exchanges.Bybit.Contracts;

public record BybitWrapper<T> where T : class
{
    public T Result { get; init; } = default!;
}
