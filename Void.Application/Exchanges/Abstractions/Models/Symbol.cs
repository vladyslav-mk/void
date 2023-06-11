namespace Void.Application.Exchanges.Abstractions.Models;

public record Symbol
{
    public required string Name { get; init; }
    public required string Base { get; init; }
    public required string Quote { get; init; }

    public Symbol() {}
}
