namespace Void.Application.Exchanges.Models;

public record Order(decimal Price, decimal Amount)
{
    private Order() : this(Price: default, Amount: default) { }

    public decimal Total => Price * Amount;
}
