using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>A grant the book leaves to the player ("two languages of your choice"). <c>Kind</c> is "Language",
/// "Tool", "Skill" or "Feat"; <c>Hint</c> is the book's own list text, if any. <c>From</c> is the list the picks come
/// from when the books or the rules fix one (a "choose" block, the 18 skills); null means the form takes free text.
/// <c>Category</c> is a feat category code ("O" = origin) for Feat grants; null means any feat.</summary>
public sealed record OpenGrant(
    string Kind, int Count, string Hint, IReadOnlyList<string>? From = null, string? Category = null,
    OpenGrantPool? Pool = null);

/// <summary>Which book list an open Tool or Language grant is picked from, read once from the data's "any*" key.</summary>
public enum OpenGrantPool { AnyTool, ArtisansTool, GamingSet, MusicalInstrument, StandardLanguage, AnyLanguage }

/// <summary>A species (or subrace) as the corpus has it: fixed ability bonuses, a "choose" block, and grants.
/// <c>ChooseAmounts</c> holds the bonus of each pick (1,1 for "+1 to two others"; 2,1 for a weighted block).</summary>
public sealed record SpeciesInfo(
    string Name,
    IReadOnlyDictionary<string, int> FixedIncreases,
    IReadOnlyList<int> ChooseAmounts,
    IReadOnlyList<string> ChooseFrom,
    IReadOnlyList<string> Languages,
    IReadOnlyList<string> Skills,
    IReadOnlyList<string> Traits,
    IReadOnlyList<OpenGrant>? Open = null,
    int? Speed = null)
{
    public int ChooseCount => ChooseAmounts.Count;
    public IReadOnlyList<OpenGrant> OpenGrants => Open ?? [];
}

/// <summary>A background as the corpus has it.</summary>
public sealed record BackgroundInfo(
    string Name,
    IReadOnlyList<string> Skills,
    IReadOnlyList<string> Tools,
    IReadOnlyList<string> Languages,
    string? FeatureName,
    IReadOnlyList<OpenGrant>? Open = null,
    IReadOnlyList<string>? AbilityOptions = null,
    string? OriginFeat = null)
{
    public IReadOnlyList<OpenGrant> OpenGrants => Open ?? [];

    /// <summary>The abilities the 2024 background lets the player raise (upper case); empty when the corpus has none.</summary>
    public IReadOnlyList<string> Abilities => AbilityOptions ?? [];
}

/// <summary>Species, subrace and background details for hero creation, all from the corpus.</summary>
public interface IOriginData
{
    /// <param name="source">The book the player picked the entry from (as the pick list shows it); null takes the first
    /// entry of that name.</param>
    Task<SpeciesInfo?> GetSpeciesAsync(string name, DndVersion edition, CancellationToken ct, string? source = null);

    /// <summary>Names of the 2014 subraces of a species; empty when the corpus has none.</summary>
    Task<IReadOnlyList<string>> SubraceNamesAsync(string species, CancellationToken ct);

    Task<SpeciesInfo?> GetSubraceAsync(string name, string species, CancellationToken ct);

    /// <param name="source">As for <see cref="GetSpeciesAsync"/>.</param>
    Task<BackgroundInfo?> GetBackgroundAsync(string name, DndVersion edition, CancellationToken ct, string? source = null);
}

public sealed class RetrievalOriginData(IEntityRetrievalService retrieval) : IOriginData
{
    private const int LookupTopK = 20;

    // Racial entries that describe the species but are not traits a sheet should list.
    private static readonly HashSet<string> NotTraits = new(
        ["Age", "Size", "Speed", "Alignment", "Language", "Languages", "Creature Type", "Ability Score Increase",
         "Ability Score Increases"], StringComparer.OrdinalIgnoreCase);

    private static EntitySearchQuery Query(string text, EntityType type, string edition, int topK) =>
        new(text, type, null, edition, null, null, null, null, null, null, null, topK);

    // Same-named entries exist in several books (a book's own Aarakocra): with a source the hit of that book is the
    // one, and none else; without a source the first hit of the name is taken.
    private async Task<EntityDiagnosticResult?> FindAsync(
        string name, EntityType type, DndVersion edition, string? source, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(name)) return null;
        var ed = edition.ToString();
        var hits = await retrieval.SearchDiagnosticAsync(Query(name, type, ed, LookupTopK), ct);
        return hits.FirstOrDefault(h => string.Equals(h.Name, name, StringComparison.OrdinalIgnoreCase)
            && string.Equals(h.Edition, ed, StringComparison.OrdinalIgnoreCase)
            && (string.IsNullOrWhiteSpace(source) || string.Equals(h.SourceBook, source.Trim(), StringComparison.OrdinalIgnoreCase)));
    }

    public async Task<SpeciesInfo?> GetSpeciesAsync(string name, DndVersion edition, CancellationToken ct, string? source = null)
    {
        var hit = await FindAsync(name, EntityType.Race, edition, source, ct);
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
        var hits = await retrieval.SearchDiagnosticAsync(Query(name, EntityType.Subrace, ed, LookupTopK), ct);
        var hit = hits.FirstOrDefault(h => string.Equals(h.Name, name, StringComparison.OrdinalIgnoreCase)
            && string.Equals(h.Edition, ed, StringComparison.OrdinalIgnoreCase)
            && h.Fields.ValueKind == JsonValueKind.Object
            && h.Fields.TryGetProperty("raceName", out var race)
            && string.Equals(race.GetString(), species, StringComparison.OrdinalIgnoreCase));
        return hit is null ? null : ParseSpecies(hit.Name, hit.Fields);
    }

    public async Task<BackgroundInfo?> GetBackgroundAsync(string name, DndVersion edition, CancellationToken ct, string? source = null)
    {
        var hit = await FindAsync(name, EntityType.Background, edition, source, ct);
        return hit is null ? null : ParseBackground(hit.Name, hit.Fields);
    }

    internal static BackgroundInfo ParseBackground(string name, JsonElement f)
    {
        string? feature = null;
        if (f.ValueKind == JsonValueKind.Object && f.TryGetProperty("entries", out var entries) && entries.ValueKind == JsonValueKind.Array)
            foreach (var e in entries.EnumerateArray())
                if (e.ValueKind == JsonValueKind.Object && e.TryGetProperty("name", out var n) && n.ValueKind == JsonValueKind.String
                    && n.GetString()!.StartsWith("Feature:", StringComparison.OrdinalIgnoreCase))
                {
                    feature = n.GetString()!["Feature:".Length..].Trim();
                    break;
                }
        return new BackgroundInfo(name, TrueKeys(f, "skillProficiencies"), TrueKeys(f, "toolProficiencies"),
            TrueKeys(f, "languageProficiencies"), feature,
            [.. OpenGrants(f, "skillProficiencies", "Skill"), .. OpenGrants(f, "toolProficiencies", "Tool"),
             .. OpenGrants(f, "languageProficiencies", "Language"), .. FeatGrants(f)],
            BackgroundAbilityOptions(f), FixedFeat(f));
    }

    /// <summary>The abilities named by the "from" lists of a 5etools background <c>ability</c> array (weighted choose
    /// blocks), in the order the book lists them, upper case.</summary>
    internal static IReadOnlyList<string> BackgroundAbilityOptions(JsonElement fields)
    {
        var result = new List<string>();
        if (fields.ValueKind != JsonValueKind.Object || !fields.TryGetProperty("ability", out var arr) || arr.ValueKind != JsonValueKind.Array)
            return result;
        foreach (var el in arr.EnumerateArray())
        {
            if (el.ValueKind != JsonValueKind.Object || !el.TryGetProperty("choose", out var choose) || choose.ValueKind != JsonValueKind.Object)
                continue;
            var block = choose.TryGetProperty("weighted", out var w) && w.ValueKind == JsonValueKind.Object ? w : choose;
            foreach (var a in Upper(block, "from"))
                if (!result.Contains(a)) result.Add(a);
        }
        return result;
    }

    /// <summary>The origin feat a 5etools <c>feats</c> entry names outright, e.g. "magic initiate; cleric|xphb" becomes
    /// "Magic Initiate (Cleric)"; null when the entry is absent or leaves the feat open.</summary>
    internal static string? FixedFeat(JsonElement fields)
    {
        if (fields.ValueKind != JsonValueKind.Object || !fields.TryGetProperty("feats", out var arr) || arr.ValueKind != JsonValueKind.Array)
            return null;
        foreach (var el in arr.EnumerateArray())
        {
            if (el.ValueKind != JsonValueKind.Object) continue;
            foreach (var p in el.EnumerateObject())
            {
                if (p.Value.ValueKind != JsonValueKind.True || p.Name.StartsWith("any", StringComparison.OrdinalIgnoreCase)) continue;
                var text = p.Name.Split('|')[0];
                var parts = text.Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 0) continue;
                return parts.Length == 1 ? TitleCase(parts[0]) : $"{TitleCase(parts[0])} ({TitleCase(parts[1])})";
            }
        }
        return null;
    }

    internal static SpeciesInfo ParseSpecies(string name, JsonElement fields)
    {
        var ability = new List<JsonElement>();
        List<int> chooseAmounts = [];
        List<string> chooseFrom = [];
        if (fields.ValueKind == JsonValueKind.Object && fields.TryGetProperty("ability", out var arr) && arr.ValueKind == JsonValueKind.Array)
            foreach (var el in arr.EnumerateArray())
            {
                ability.Add(el.Clone());
                if (el.ValueKind != JsonValueKind.Object || !el.TryGetProperty("choose", out var choose) || choose.ValueKind != JsonValueKind.Object)
                    continue;
                if (choose.TryGetProperty("weighted", out var weighted) && weighted.ValueKind == JsonValueKind.Object)
                {
                    chooseFrom = Upper(weighted, "from");
                    chooseAmounts = weighted.TryGetProperty("weights", out var w) && w.ValueKind == JsonValueKind.Array
                        ? [.. w.EnumerateArray().Where(x => x.ValueKind == JsonValueKind.Number).Select(x => x.GetInt32())]
                        : [];
                }
                else if (choose.TryGetProperty("from", out _))
                {
                    chooseFrom = Upper(choose, "from");
                    var count = choose.TryGetProperty("count", out var c) && c.ValueKind == JsonValueKind.Number ? c.GetInt32() : 1;
                    var amount = choose.TryGetProperty("amount", out var a) && a.ValueKind == JsonValueKind.Number ? a.GetInt32() : 1;
                    chooseAmounts = [.. Enumerable.Repeat(amount, Math.Max(0, count))];
                }
            }

        var race = new RaceFields(null, null, ability, null, null, null, null, null, null, null, null, null, null, null, null);
        var traits = new List<string>();
        if (fields.ValueKind == JsonValueKind.Object && fields.TryGetProperty("entries", out var entries) && entries.ValueKind == JsonValueKind.Array)
            foreach (var e in entries.EnumerateArray())
                if (e.ValueKind == JsonValueKind.Object && e.TryGetProperty("name", out var n) && n.ValueKind == JsonValueKind.String
                    && !NotTraits.Contains(n.GetString()!.Trim()))
                    traits.Add(n.GetString()!);
        return new SpeciesInfo(name, OriginRules.SpeciesIncreases2014(race), chooseAmounts, chooseFrom,
            TrueKeys(fields, "languageProficiencies"), TrueKeys(fields, "skillProficiencies"), traits,
            [.. OpenGrants(fields, "skillProficiencies", "Skill"), .. OpenGrants(fields, "languageProficiencies", "Language"),
             .. OpenGrants(fields, "toolProficiencies", "Tool"), .. FeatGrants(fields)],
            WalkSpeed(fields));
    }

    /// <summary>The walking speed of a 5etools <c>speed</c> value (a number, or an object with <c>walk</c>).</summary>
    internal static int? WalkSpeed(JsonElement fields)
    {
        if (fields.ValueKind != JsonValueKind.Object || !fields.TryGetProperty("speed", out var s)) return null;
        if (s.ValueKind == JsonValueKind.Number) return s.GetInt32();
        return s.ValueKind == JsonValueKind.Object && s.TryGetProperty("walk", out var w) && w.ValueKind == JsonValueKind.Number
            ? w.GetInt32()
            : null;
    }

    /// <summary>The 18 skills; "any skill" picks come from this list.</summary>
    public static readonly IReadOnlyList<string> AllSkills =
    [
        "Acrobatics", "Animal Handling", "Arcana", "Athletics", "Deception", "History", "Insight", "Intimidation",
        "Investigation", "Medicine", "Nature", "Perception", "Performance", "Persuasion", "Religion", "Sleight of Hand",
        "Stealth", "Survival",
    ];

    /// <summary>Feat picks a 5etools <c>feats</c> array leaves open: {"any": 1} or {"anyFromCategory": {"category": ["O"], "count": 1}}.</summary>
    internal static IReadOnlyList<OpenGrant> FeatGrants(JsonElement fields)
    {
        var result = new List<OpenGrant>();
        if (fields.ValueKind != JsonValueKind.Object || !fields.TryGetProperty("feats", out var arr) || arr.ValueKind != JsonValueKind.Array)
            return result;
        foreach (var el in arr.EnumerateArray())
        {
            if (el.ValueKind != JsonValueKind.Object) continue;
            if (el.TryGetProperty("any", out var any) && any.ValueKind == JsonValueKind.Number)
                result.Add(new OpenGrant("Feat", any.GetInt32(), ""));
            if (el.TryGetProperty("anyFromCategory", out var cat) && cat.ValueKind == JsonValueKind.Object)
            {
                var count = cat.TryGetProperty("count", out var c) && c.ValueKind == JsonValueKind.Number ? c.GetInt32() : 1;
                string? code = null;
                if (cat.TryGetProperty("category", out var cc))
                    code = cc.ValueKind == JsonValueKind.String ? cc.GetString()
                        : cc.ValueKind == JsonValueKind.Array
                            ? cc.EnumerateArray().FirstOrDefault(x => x.ValueKind == JsonValueKind.String).GetString()
                            : null;
                result.Add(new OpenGrant("Feat", count, code is null ? "" : $"category {code}", null, code));
            }
        }
        return result;
    }

    private static List<string> Upper(JsonElement block, string property) =>
        block.TryGetProperty(property, out var from) && from.ValueKind == JsonValueKind.Array
            ? [.. from.EnumerateArray().Where(e => e.ValueKind == JsonValueKind.String).Select(e => e.GetString()!.ToUpperInvariant())]
            : [];

    /// <summary>Names granted outright by a 5etools proficiency array ({"insight": true}); "any"/"choose" blocks are
    /// not names, see <see cref="OpenGrants"/>.</summary>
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

    /// <summary>Picks the book leaves open: {"anyStandard": 2}, {"anyMusicalInstrument": 1} or a "choose" block.</summary>
    internal static OpenGrantPool? PoolOf(string kind, string key) => kind switch
    {
        "Tool" => key.ToLowerInvariant() switch
        {
            "anyartisanstool" => OpenGrantPool.ArtisansTool,
            "anygamingset" => OpenGrantPool.GamingSet,
            "anymusicalinstrument" => OpenGrantPool.MusicalInstrument,
            _ => OpenGrantPool.AnyTool,
        },
        "Language" => string.Equals(key, "anyStandard", StringComparison.OrdinalIgnoreCase)
            ? OpenGrantPool.StandardLanguage : OpenGrantPool.AnyLanguage,
        _ => null,
    };

    internal static IReadOnlyList<OpenGrant> OpenGrants(JsonElement fields, string property, string kind)
    {
        var result = new List<OpenGrant>();
        if (fields.ValueKind != JsonValueKind.Object || !fields.TryGetProperty(property, out var arr) || arr.ValueKind != JsonValueKind.Array)
            return result;
        foreach (var el in arr.EnumerateArray())
        {
            if (el.ValueKind != JsonValueKind.Object) continue;
            foreach (var p in el.EnumerateObject())
            {
                if (p.Name.StartsWith("any", StringComparison.OrdinalIgnoreCase) && p.Value.ValueKind == JsonValueKind.Number)
                    result.Add(new OpenGrant(kind, p.Value.GetInt32(), "", kind == "Skill" ? AllSkills : null, null, PoolOf(kind, p.Name)));
                else if (p.Name == "choose" && p.Value.ValueKind == JsonValueKind.Object)
                {
                    var count = p.Value.TryGetProperty("count", out var c) && c.ValueKind == JsonValueKind.Number ? c.GetInt32() : 1;
                    List<string> names = p.Value.TryGetProperty("from", out var f) && f.ValueKind == JsonValueKind.Array
                        ? [.. f.EnumerateArray().Where(e => e.ValueKind == JsonValueKind.String).Select(e => TitleCase(e.GetString()!))]
                        : [];
                    result.Add(new OpenGrant(kind, count, names.Count > 0 ? $"from: {string.Join(", ", names)}" : "",
                        names.Count > 0 ? names : null));
                }
            }
        }
        return result;
    }

    private static string TitleCase(string s) => string.Join(' ', s.Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .Select(w => w is "of" or "the" ? w : char.ToUpperInvariant(w[0]) + w[1..]));
}
