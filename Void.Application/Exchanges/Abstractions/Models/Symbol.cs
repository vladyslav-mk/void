namespace Void.Application.Exchanges.Abstractions.Models;

public record Symbol
{
    public string Name { get; init; } = default!;

    public string Base { get; init; } = default!;

    public string Quote { get; init; } = default!;
}
