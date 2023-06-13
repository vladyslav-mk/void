namespace Void.Application.Exchanges.Coinstore.Contracts;

public record CoinstoreWrapper<T> where T : class
{
    public required T Data { get; init; }
}
