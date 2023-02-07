namespace Void.Application.Exchanges.Abstractions.Contracts;

public record Symbol
{
    public string Name { get; init; } = default!;

    public string Base { get; init; } = default!;

    public string Quote { get; init; } = default!;
}
