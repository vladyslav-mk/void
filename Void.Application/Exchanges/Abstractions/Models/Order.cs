namespace Void.Application.Exchanges.Abstractions.Models;

public record Order
{
    public required decimal Price { get; init; }
    public required decimal Amount { get; init; }
    public decimal Total => Price * Amount;
}
