using System.Text.Json.Serialization;

namespace Void.Application.Exchanges.DigiFinex.Contracts;

public record DigiFinexSymbolList
{
    [JsonPropertyName("symbol_list")]
    public required IEnumerable<DigiFinexSymbol> SymbolList { get; init; }
}
