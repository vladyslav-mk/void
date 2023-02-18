namespace Void.Application.Exchanges.Hotbit.Contracts;

public record HotbitResultWrapper<T> where T : class
{
    public required T Result { get; init; }
}
