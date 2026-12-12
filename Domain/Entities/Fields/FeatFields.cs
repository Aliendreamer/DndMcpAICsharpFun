using System.Text.Json;
using System.Text.Json.Serialization;

namespace DndMcpAICsharpFun.Domain.Entities.Fields;

public sealed record FeatFields(
    IReadOnlyList<string> Prerequisites,
    string Description,
    IReadOnlyList<string> Grants,
    // Hand-added: {"amount": N, "per": "character"|"class"} extra hit points per level (Tough).
    [property: JsonPropertyName("hpPerLevel")] JsonElement? HpPerLevel = null);