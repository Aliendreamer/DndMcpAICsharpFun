using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>A species (or subrace) as the corpus has it: fixed ability bonuses, a "choose" block, and grants.</summary>
public sealed record SpeciesInfo(
    string Name,
    IReadOnlyDictionary<string, int> FixedIncreases,
    int ChooseCount,
    IReadOnlyList<string> ChooseFrom,
    IReadOnlyList<string> Languages,
    IReadOnlyList<string> Skills,
    IReadOnlyList<string> Traits);

/// <summary>A background as the corpus has it.</summary>
public sealed record BackgroundInfo(
    string Name,
    IReadOnlyList<string> Skills,
    IReadOnlyList<string> Tools,
    IReadOnlyList<string> Languages,
    string? FeatureName);

/// <summary>Species, subrace and background details for hero creation, all from the corpus.</summary>
public interface IOriginData
{
    Task<SpeciesInfo?> GetSpeciesAsync(string name, DndVersion edition, CancellationToken ct);

    /// <summary>Names of the 2014 subraces of a species; empty when the corpus has none.</summary>
    Task<IReadOnlyList<string>> SubraceNamesAsync(string species, CancellationToken ct);

    Task<SpeciesInfo?> GetSubraceAsync(string name, string species, CancellationToken ct);

    Task<BackgroundInfo?> GetBackgroundAsync(string name, DndVersion edition, CancellationToken ct);
}

public sealed class RetrievalOriginData(IEntityRetrievalService retrieval) : IOriginData
{
    private static EntitySearchQuery Query(string text, EntityType type, string edition, int topK) =>
        new(text, type, null, edition, null, null, null, null, null, null, null, topK);

    private async Task<EntityDiagnosticResult?> FindAsync(string name, EntityType type, DndVersion edition, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(name)) return null;
        var ed = edition.ToString();
        var hits = await retrieval.SearchDiagnosticAsync(Query(name, type, ed, 5), ct);
        return hits.FirstOrDefault(h => string.Equals(h.Name, name, StringComparison.OrdinalIgnoreCase)
            && string.Equals(h.Edition, ed, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<SpeciesInfo?> GetSpeciesAsync(string name, DndVersion edition, CancellationToken ct)
    {
        var hit = await FindAsync(name, EntityType.Race, edition, ct);
        return hit is null ? null : ParseSpecies(hit.Name, hit.Fields);
    }

    public async Task<IReadOnlyList<string>> SubraceNamesAsync(string species, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(species)) return [];
        var hits = await retrieval.SearchDiagnosticAsync(
            Query(species, EntityType.Subrace, DndVersion.Edition2014.ToString(), 50), ct);
        return [.. hits
            .Where(h => string.Equals(h.Edition, DndVersion.Edition2014.ToString(), StringComparison.OrdinalIgnoreCase)
                && h.Fields.ValueKind == JsonValueKind.Object
                && h.Fields.TryGetProperty("raceName", out var race)
                && race.ValueKind == JsonValueKind.String
                && string.Equals(race.GetString(), species, StringComparison.OrdinalIgnoreCase))
            .Select(h => h.Name)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Order(StringComparer.OrdinalIgnoreCase)];
    }

    public async Task<SpeciesInfo?> GetSubraceAsync(string name, string species, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(name)) return null;
        var ed = DndVersion.Edition2014.ToString();
        var hits = await retrieval.SearchDiagnosticAsync(Query(name, EntityType.Subrace, ed, 20), ct);
        var hit = hits.FirstOrDefault(h => string.Equals(h.Name, name, StringComparison.OrdinalIgnoreCase)
            && string.Equals(h.Edition, ed, StringComparison.OrdinalIgnoreCase)
            && h.Fields.ValueKind == JsonValueKind.Object
            && h.Fields.TryGetProperty("raceName", out var race)
            && string.Equals(race.GetString(), species, StringComparison.OrdinalIgnoreCase));
        return hit is null ? null : ParseSpecies(hit.Name, hit.Fields);
    }

    public async Task<BackgroundInfo?> GetBackgroundAsync(string name, DndVersion edition, CancellationToken ct)
    {
        var hit = await FindAsync(name, EntityType.Background, edition, ct);
        if (hit is null) return null;
        var f = hit.Fields;
        string? feature = null;
        if (f.ValueKind == JsonValueKind.Object && f.TryGetProperty("entries", out var entries) && entries.ValueKind == JsonValueKind.Array)
            foreach (var e in entries.EnumerateArray())
                if (e.ValueKind == JsonValueKind.Object && e.TryGetProperty("name", out var n) && n.ValueKind == JsonValueKind.String
                    && n.GetString()!.StartsWith("Feature:", StringComparison.OrdinalIgnoreCase))
                {
                    feature = n.GetString()!["Feature:".Length..].Trim();
                    break;
                }
        return new BackgroundInfo(hit.Name, TrueKeys(f, "skillProficiencies"), TrueKeys(f, "toolProficiencies"),
            TrueKeys(f, "languageProficiencies"), feature);
    }

    internal static SpeciesInfo ParseSpecies(string name, JsonElement fields)
    {
        var ability = new List<JsonElement>();
        var chooseCount = 0;
        var chooseFrom = new List<string>();
        if (fields.ValueKind == JsonValueKind.Object && fields.TryGetProperty("ability", out var arr) && arr.ValueKind == JsonValueKind.Array)
            foreach (var el in arr.EnumerateArray())
            {
                ability.Add(el.Clone());
                if (el.ValueKind == JsonValueKind.Object && el.TryGetProperty("choose", out var choose)
                    && choose.ValueKind == JsonValueKind.Object && choose.TryGetProperty("from", out var from)
                    && from.ValueKind == JsonValueKind.Array)
                {
                    chooseFrom = [.. from.EnumerateArray().Where(e => e.ValueKind == JsonValueKind.String).Select(e => e.GetString()!.ToUpperInvariant())];
                    chooseCount = choose.TryGetProperty("count", out var c) && c.ValueKind == JsonValueKind.Number ? c.GetInt32() : 1;
                }
            }

        var race = new RaceFields(null, null, ability, null, null, null, null, null, null, null, null, null, null, null, null);
        var traits = new List<string>();
        if (fields.ValueKind == JsonValueKind.Object && fields.TryGetProperty("entries", out var entries) && entries.ValueKind == JsonValueKind.Array)
            foreach (var e in entries.EnumerateArray())
                if (e.ValueKind == JsonValueKind.Object && e.TryGetProperty("name", out var n) && n.ValueKind == JsonValueKind.String)
                    traits.Add(n.GetString()!);
        return new SpeciesInfo(name, OriginRules.SpeciesIncreases2014(race), chooseCount, chooseFrom,
            TrueKeys(fields, "languageProficiencies"), TrueKeys(fields, "skillProficiencies"), traits);
    }

    /// <summary>Names granted outright by a 5etools proficiency array ({"insight": true}); "any"/"choose" blocks are skipped.</summary>
    internal static IReadOnlyList<string> TrueKeys(JsonElement fields, string property)
    {
        var result = new List<string>();
        if (fields.ValueKind != JsonValueKind.Object || !fields.TryGetProperty(property, out var arr) || arr.ValueKind != JsonValueKind.Array)
            return result;
        foreach (var el in arr.EnumerateArray())
        {
            if (el.ValueKind != JsonValueKind.Object) continue;
            foreach (var p in el.EnumerateObject())
                if (p.Value.ValueKind == JsonValueKind.True && !p.Name.StartsWith("any", StringComparison.OrdinalIgnoreCase))
                    result.Add(TitleCase(p.Name));
        }
        return result;
    }

    private static string TitleCase(string s) => string.Join(' ', s.Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .Select(w => w is "of" or "the" ? w : char.ToUpperInvariant(w[0]) + w[1..]));
}
