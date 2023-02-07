namespace Void.Application.Exchanges.Abstractions.Contracts;

public record Order
{
    public decimal Price { get; init; }

    public decimal Amount { get; init; }

    public decimal Total => Price * Amount;
}
