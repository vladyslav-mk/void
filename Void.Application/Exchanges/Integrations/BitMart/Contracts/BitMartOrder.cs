namespace Void.Application.Exchanges.BitMart.Contracts;

public record BitMartOrder
{
    public required string Price { get; init; }

    public required string Amount { get; init; }
}
