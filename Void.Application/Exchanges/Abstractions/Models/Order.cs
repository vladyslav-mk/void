namespace Void.Application.Exchanges.Abstractions.Models;

public record Order
{
    public decimal Price { get; init; }

    public decimal Amount { get; init; }

    public decimal Total => Price * Amount;
}
