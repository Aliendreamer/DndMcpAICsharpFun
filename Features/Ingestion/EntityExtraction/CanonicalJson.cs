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
        // An empty hand-written list is left out, so books without them are written as before.
        TypeInfoResolver = new DefaultJsonTypeInfoResolver { Modifiers = { SkipEmptyHandWritten } },
    };

    private static void SkipEmptyHandWritten(JsonTypeInfo type)
    {
        if (type.Type != typeof(CanonicalJsonFile)) return;
        foreach (var name in (string[])
                 [
                     nameof(CanonicalJsonFile.FeatureUses), nameof(CanonicalJsonFile.ItemWeights),
                     nameof(CanonicalJsonFile.StartingEquipment), nameof(CanonicalJsonFile.MagicItemGuide),
                     nameof(CanonicalJsonFile.TreasureTables), nameof(CanonicalJsonFile.ItemCharges),
                     nameof(CanonicalJsonFile.BastionBonuses),
                 ])
        {
            var property = type.Properties.Single(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            property.ShouldSerialize = (_, value) => value is System.Collections.ICollection { Count: > 0 };
        }
    }
}