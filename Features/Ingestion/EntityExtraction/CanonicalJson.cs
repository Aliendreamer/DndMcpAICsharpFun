using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

using DndMcpAICsharpFun.Domain.Entities;

namespace DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;

/// <summary>
/// Single source-of-truth for canonical JSON (de)serialization settings.
/// All writers of canonical *.json files share these options so that
/// enum values are consistently written as strings and formatting is uniform.
/// </summary>
public static class CanonicalJson
{
    public static readonly JsonSerializerOptions WriteOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
        // An empty featureUses is left out, so books without it are written as before.
        TypeInfoResolver = new DefaultJsonTypeInfoResolver { Modifiers = { SkipEmptyFeatureUses } },
    };

    private static void SkipEmptyFeatureUses(JsonTypeInfo type)
    {
        if (type.Type != typeof(CanonicalJsonFile)) return;
        var property = type.Properties.Single(p =>
            p.Name.Equals(nameof(CanonicalJsonFile.FeatureUses), StringComparison.OrdinalIgnoreCase));
        property.ShouldSerialize = (_, value) => value is IReadOnlyList<CanonicalFeatureUse> { Count: > 0 };
    }
}