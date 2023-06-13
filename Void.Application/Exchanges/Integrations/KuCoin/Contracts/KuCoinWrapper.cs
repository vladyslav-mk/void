namespace Void.Application.Exchanges.KuCoin.Contracts;

public record KuCoinWrapper<T> where T : class
{
    public required T Data { get; init; }
}
