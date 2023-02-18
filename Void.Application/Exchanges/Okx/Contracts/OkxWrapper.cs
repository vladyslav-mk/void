namespace Void.Application.Exchanges.Okx.Contracts;

public record OkxWrapper<T> where T : class
{
    public required T Data { get; init; }
}
