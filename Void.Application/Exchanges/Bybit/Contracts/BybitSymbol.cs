namespace Void.Application.Exchanges.Bybit.Contracts;

public record BybitSymbol()
{
    public required string Name { get; init; }

    public required string BaseCoin { get; init; }

    public required string QuoteCoin { get; init; }
}
