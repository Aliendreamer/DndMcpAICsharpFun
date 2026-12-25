using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.Equipment;

/// <summary>One pickable item: its type group, rarity ("Mundane" when it has none) and book. <c>WeaponCategory</c> is the
/// book's "simple" / "martial" value of a weapon; <c>Magic</c> is true for a magic item; <c>Price</c> is in copper pieces,
/// null when the book gives none.</summary>
public sealed record CatalogItem(
    string Name, string Category, string Rarity, string Source, string? WeaponCategory = null, bool Magic = false,
    bool RequiresAttunement = false, IReadOnlyList<int>? Bonuses = null, bool HasMastery = false,
    IReadOnlyList<string>? Properties = null, decimal? Price = null)
{
    /// <summary>A melee weapon (the books' "Melee Weapon" item group).</summary>
    public bool IsMelee => Category.Contains("Melee", StringComparison.OrdinalIgnoreCase);

    /// <summary>The kind ("Armor", "Shield" or "Weapon") of a mundane armour, shield or weapon the picker may add a +N to;
    /// null for anything else (magic items, tools, gear).</summary>
    public string? PlusKind =>
        Magic || !string.Equals(Rarity, "Mundane", StringComparison.OrdinalIgnoreCase) ? null
        : Category.Contains("Shield", StringComparison.OrdinalIgnoreCase) ? "Shield"
        : Category.Contains("Armor", StringComparison.OrdinalIgnoreCase) ? "Armor"
        : Category.Contains("Weapon", StringComparison.OrdinalIgnoreCase) ? "Weapon"
        : null;
}

/// <summary>Every item of an edition the hero editor can offer, read from the ingested books.</summary>
public interface IEquipmentCatalog
{
    Task<IReadOnlyList<CatalogItem>> GetAsync(DndVersion edition, CancellationToken ct);
}

/// <summary>
/// The item list for the equipment and proficiency pickers. Item, magic item, weapon and armor entities of the edition
/// are read once (the system reference document is left out: its Item entries are rules text), each item's 5etools
/// <c>type</c> code is named through the books' item-types table, and the list is cached per edition.
/// </summary>
public sealed class EquipmentCatalog(
    IEntityRetrievalService retrieval,
    IDbContextFactory<AppDbContext> dbf,
    IFusionCache cache) : IEquipmentCatalog
{
    public static readonly TimeSpan CacheDuration = TimeSpan.FromHours(6);
    private static readonly TimeSpan EmptyDuration = TimeSpan.FromSeconds(30);
    private static readonly JsonSerializerOptions PlainOpts = new();

    private static readonly EntityType[] ItemTypes = [EntityType.Item, EntityType.MagicItem, EntityType.Weapon, EntityType.Armor];

    public async Task<IReadOnlyList<CatalogItem>> GetAsync(DndVersion edition, CancellationToken ct) =>
        await cache.GetOrSetAsync<IReadOnlyList<CatalogItem>>($"equipment:catalog:{edition}", async (ctx, token) =>
        {
            var loaded = await LoadAsync(edition, token);
            if (loaded.Count == 0) ctx.Options.Duration = EmptyDuration;
            return loaded;
        }, token: ct) ?? [];

    private async Task<IReadOnlyList<CatalogItem>> LoadAsync(DndVersion edition, CancellationToken ct)
    {
        var ed = edition.ToString();
        var lists = await Task.WhenAll(ItemTypes.Select(type => retrieval.ListFullAsync(
            new EntitySearchQuery(type.ToString(), type, null, ed, null, null, null, null, null, 25), ct)));
        var codes = await LoadCodeNamesAsync(edition, ct);
        return Build(lists.SelectMany(l => l).Where(e => string.Equals(e.Edition, ed, StringComparison.OrdinalIgnoreCase)), codes);
    }

    // code -> name over every item-types table of the edition.
    private async Task<IReadOnlyDictionary<string, string>> LoadCodeNamesAsync(DndVersion edition, CancellationToken ct)
    {
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        await using var db = await dbf.CreateDbContextAsync(ct);
        var tables = await CharacterResolutionService.TablesBySuffix(db, ".table.item-types", edition).ToListAsync(ct);
        foreach (var table in tables)
        {
            var columns = JsonSerializer.Deserialize<List<string>>(table.ColumnsJson, PlainOpts) ?? [];
            var codeCol = columns.FindIndex(c => string.Equals(c.Trim(), "code", StringComparison.OrdinalIgnoreCase));
            var nameCol = columns.FindIndex(c => string.Equals(c.Trim(), "name", StringComparison.OrdinalIgnoreCase));
            if (codeCol < 0 || nameCol < 0) continue;
            var rows = await db.StructuredTableRows.Where(r => r.TableId == table.Id).OrderBy(r => r.RowIndex).ToListAsync(ct);
            foreach (var row in rows)
            {
                var cells = JsonSerializer.Deserialize<List<CanonicalCell>>(row.CellsJson, PlainOpts) ?? [];
                if (codeCol >= cells.Count || nameCol >= cells.Count) continue;
                var code = cells[codeCol].Value?.Trim();
                var name = cells[nameCol].Value?.Trim();
                if (!string.IsNullOrEmpty(code) && !string.IsNullOrEmpty(name)) map.TryAdd(code, name);
            }
        }
        return map;
    }

    /// <summary>The catalog of the given item entities: category from the type (code via <paramref name="codeNames"/>, or
    /// the plain word), rarity, deduplicated by name and category, sorted by name. Pure, so it is tested without stores.</summary>
    public static IReadOnlyList<CatalogItem> Build(IEnumerable<EntityEnvelope> entities, IReadOnlyDictionary<string, string> codeNames)
    {
        var seen = new HashSet<(string, string)>();
        var result = new List<CatalogItem>();
        foreach (var e in entities.OrderBy(e => e.Name, StringComparer.OrdinalIgnoreCase).ThenBy(e => e.Id, StringComparer.Ordinal))
        {
            if (IsSrd(e) || string.IsNullOrWhiteSpace(e.Name)) continue;
            var category = CategoryOf(e.Fields, codeNames);
            if (category is null) continue;
            if (!seen.Add((e.Name.Trim().ToLowerInvariant(), category.ToLowerInvariant()))) continue;
            result.Add(new CatalogItem(e.Name.Trim(), category, RarityOf(e.Fields), e.SourceBook,
                String(e.Fields, "weaponCategory"), e.Type == EntityType.MagicItem, NeedsAttunement(e.Fields),
                e.Type == EntityType.MagicItem ? VariantBonuses(e.Fields) : null, HasMasteryProperty(e.Fields), PropertyCodes(e.Fields),
                PriceOf(e.Fields)));
        }
        return result;
    }

    private static decimal? PriceOf(JsonElement fields) =>
        fields.ValueKind == JsonValueKind.Object && fields.TryGetProperty("value", out var v)
        && v.ValueKind == JsonValueKind.Number && v.TryGetDecimal(out var copper) && copper >= 0 ? copper : null;

    // The weapon property codes of an item ("F", "L", "H", "2H"), without any "|SOURCE" suffix; null when it has none.
    private static IReadOnlyList<string>? PropertyCodes(JsonElement fields)
    {
        if (fields.ValueKind != JsonValueKind.Object || !fields.TryGetProperty("property", out var p) || p.ValueKind != JsonValueKind.Array)
            return null;
        var codes = p.EnumerateArray().Where(x => x.ValueKind == JsonValueKind.String)
            .Select(x => x.GetString()!.Split('|')[0].Trim()).Where(c => c.Length > 0).ToList();
        return codes.Count == 0 ? null : codes;
    }

    // A weapon the 2024 books give a mastery property ("mastery": ["Topple"]).
    private static bool HasMasteryProperty(JsonElement fields) =>
        fields.ValueKind == JsonValueKind.Object && fields.TryGetProperty("mastery", out var m)
        && m.ValueKind == JsonValueKind.Array && m.GetArrayLength() > 0;

    // The +N bonuses a generic item ("Armor, +1, +2, or +3") lists in fields.variants, ascending; null when it lists none.
    private static IReadOnlyList<int>? VariantBonuses(JsonElement fields)
    {
        if (fields.ValueKind != JsonValueKind.Object || !fields.TryGetProperty("variants", out var v)
            || v.ValueKind != JsonValueKind.Array) return null;
        var bonuses = v.EnumerateArray()
            .Where(x => x.ValueKind == JsonValueKind.Object && x.TryGetProperty("bonus", out var b) && b.ValueKind == JsonValueKind.Number)
            .Select(x => x.GetProperty("bonus").GetInt32()).Where(b => b > 0).Distinct().Order().ToList();
        return bonuses.Count == 0 ? null : bonuses;
    }

    /// <summary>The +N bonuses the books offer for a kind of item ("Armor", "Shield" or "Weapon"), read from the generic
    /// "Armor, +1, +2, or +3" magic items; empty when the catalog has none.</summary>
    public static IReadOnlyList<int> BonusesFor(IEnumerable<CatalogItem> catalog, string kind) =>
        catalog.Where(i => i.Magic && i.Bonuses is not null && i.Name.StartsWith(kind + ",", StringComparison.OrdinalIgnoreCase))
            .SelectMany(i => i.Bonuses!).Distinct().Order().ToList();

    // reqAttune is true, or the text of who may attune ("by a wizard").
    internal static bool NeedsAttunement(JsonElement fields) =>
        fields.ValueKind == JsonValueKind.Object && fields.TryGetProperty("reqAttune", out var v)
        && (v.ValueKind == JsonValueKind.True || v.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(v.GetString()));

    private static bool IsSrd(EntityEnvelope e) =>
        e.Id.StartsWith("system-reference-document.", StringComparison.OrdinalIgnoreCase)
        || string.Equals(e.SourceBook, "System Reference Document", StringComparison.OrdinalIgnoreCase);

    internal static string? CategoryOf(JsonElement fields, IReadOnlyDictionary<string, string> codeNames)
    {
        var type = String(fields, "type");
        if (!string.IsNullOrWhiteSpace(type))
        {
            var bare = type.Split('|')[0].Trim();
            if (codeNames.TryGetValue(bare, out var named)) return named;
            var lower = bare.ToLowerInvariant();
            if (lower.StartsWith("weapon", StringComparison.Ordinal)) return "Weapon";
            if (lower.StartsWith("armor", StringComparison.Ordinal)) return "Armor";
            // An unnamed code ("XYZ", "$Q") is not a word the player can read.
            if (bare.Length > 0 && bare.All(c => !char.IsLower(c)) && bare.Length <= 4) return Wondrous(fields) ? WondrousCategory : null;
            var word = bare.Split('(')[0].Trim();
            if (word.Length > 0) return BookTitle.Case(word);
        }
        return Wondrous(fields) ? WondrousCategory : null;
    }

    private const string WondrousCategory = "Wondrous Item";

    private static bool Wondrous(JsonElement fields) =>
        fields.ValueKind == JsonValueKind.Object && fields.TryGetProperty("wondrous", out var w) && w.ValueKind == JsonValueKind.True;

    internal static string RarityOf(JsonElement fields)
    {
        var rarity = String(fields, "rarity")?.Trim();
        return string.IsNullOrEmpty(rarity) || string.Equals(rarity, "none", StringComparison.OrdinalIgnoreCase)
            ? "Mundane"
            : BookTitle.Case(rarity);
    }

    private static string? String(JsonElement fields, string name) =>
        fields.ValueKind == JsonValueKind.Object && fields.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String
            ? v.GetString()
            : null;
}

/// <summary>The proficiency pick lists, derived from the catalog: nothing is named in code but the group names the books
/// give their item types and the weapon categories.</summary>
public static class ProficiencyOptions
{
    private static readonly string[] ToolCategories = ["Artisan's Tools", "Tool", "Gaming Set", "Instrument"];

    /// <summary>Armor kinds: the armor type groups of the books (Light Armor, ..., Shield).</summary>
    public static IReadOnlyList<string> Armor(IEnumerable<CatalogItem> items) =>
        Sorted(items.Where(i => !i.Magic
            && (i.Category.Contains("Armor", StringComparison.OrdinalIgnoreCase)
                || string.Equals(i.Category, "Shield", StringComparison.OrdinalIgnoreCase)))
            .Select(i => i.Category));

    /// <summary>"Simple weapons" / "Martial weapons" from the weapon categories of the data, then every weapon by name.</summary>
    public static IReadOnlyList<string> Weapons(IEnumerable<CatalogItem> items)
    {
        var list = items.Where(i => !i.Magic && i.Category.Contains("Weapon", StringComparison.OrdinalIgnoreCase)).ToList();
        var groups = Sorted(list.Where(i => !string.IsNullOrWhiteSpace(i.WeaponCategory))
            .Select(i => $"{char.ToUpperInvariant(i.WeaponCategory![0])}{i.WeaponCategory[1..].ToLowerInvariant()} weapons"));
        return [.. groups, .. Sorted(list.Select(i => i.Name))];
    }

    public static IReadOnlyList<string> Tools(IEnumerable<CatalogItem> items) =>
        Sorted(items.Where(i => !i.Magic && ToolCategories.Contains(i.Category, StringComparer.OrdinalIgnoreCase)).Select(i => i.Name));

    private static IReadOnlyList<string> Sorted(IEnumerable<string> names) =>
        [.. names.Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.OrdinalIgnoreCase)];
}