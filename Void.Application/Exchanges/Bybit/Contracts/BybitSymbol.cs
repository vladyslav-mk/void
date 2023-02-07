namespace Void.Application.Exchanges.Bybit.Contracts;

public record BybitSymbol()
{
    public string Name { get; init; } = default!;

    public string BaseCoin { get; init; } = default!;

    public string QuoteCoin { get; init; } = default!;
}
