namespace Void.Application.Exchanges.Abstractions.Contracts;

public class Symbol
{
    public string Name { get; init; } = default!;

    public string Base { get; set; } = default!;

    public string Quote { get; set; } = default!;
}
