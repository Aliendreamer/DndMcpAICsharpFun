using System.Globalization;
using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.Bastions;

/// <summary>
/// Reads the Bastion facilities (<c>BastionFacility</c> entities of the 2024 edition) and the book's Bastion tables
/// (structured tables of the 2024 DMG, <c>dmg24.table.*</c>). Cached six hours (keys <c>bastion:facilities:2024</c> and
/// <c>bastion:rules:2024</c>); an empty answer is kept thirty seconds. A missing table gives empty rules, not an error.
/// </summary>
public sealed class BastionDataSource(
    IEntityRetrievalService retrieval,
    IDbContextFactory<AppDbContext> dbf,
    IFusionCache cache,
    TimeSpan? emptyDuration = null) : IBastionDataSource
{
    public static readonly TimeSpan CacheDuration = TimeSpan.FromHours(6);
    public static readonly TimeSpan EmptyDuration = TimeSpan.FromSeconds(30);

    public const string FacilitiesKey = "bastion:facilities:2024";
    public const string RulesKey = "bastion:rules:2024";

    private const int FacilityCap = 200;
    private const string TablePrefix = "dmg24.table.";
    private static readonly JsonSerializerOptions PlainOpts = new();

    private readonly TimeSpan _emptyDuration = emptyDuration ?? EmptyDuration;

    public async Task<IReadOnlyList<FacilityData>> GetFacilitiesAsync(CancellationToken ct) =>
        await cache.GetOrSetAsync<IReadOnlyList<FacilityData>>(FacilitiesKey, async (ctx, token) =>
        {
            var loaded = await LoadFacilitiesAsync(token);
            if (loaded.Count == 0) ctx.Options.Duration = _emptyDuration;
            return loaded;
        }, token: ct) ?? [];

    public async Task<BastionRules> GetRulesAsync(CancellationToken ct) =>
        await cache.GetOrSetAsync<BastionRules>(RulesKey, async (ctx, token) =>
        {
            var loaded = await LoadRulesAsync(token);
            if (loaded.IsEmpty) ctx.Options.Duration = _emptyDuration;
            return loaded;
        }, token: ct) ?? BastionRules.Empty;

    // ---- facilities -------------------------------------------------------------------------------------------

    private async Task<IReadOnlyList<FacilityData>> LoadFacilitiesAsync(CancellationToken ct)
    {
        var edition = DndVersion.Edition2024.ToString();
        var query = new EntitySearchQuery(
            "Bastion facility", EntityType.BastionFacility, null, edition, null, null, null, null, null, null, null, FacilityCap);
        var rows = await retrieval.ListFullAsync(query, ct);
        return [.. rows
            .Where(r => r.Type == EntityType.BastionFacility
                && string.Equals(r.Edition, edition, StringComparison.OrdinalIgnoreCase))
            .Select(Parse)
            .DistinctBy(f => f.Name, StringComparer.OrdinalIgnoreCase)
            .OrderBy(f => f.Type == "basic" ? 0 : 1)
            .ThenBy(f => f.Level)
            .ThenBy(f => f.Name, StringComparer.OrdinalIgnoreCase)];
    }

    internal static FacilityData Parse(EntityEnvelope e)
    {
        var f = e.Fields;
        var type = Str(f, "facilityType");
        return new FacilityData(
            e.Name,
            string.Equals(type, "basic", StringComparison.OrdinalIgnoreCase) ? "basic" : "special",
            Int(f, "level") ?? 0,
            [.. Array(f, "prerequisites").Select(ParsePrerequisite)],
            Strings(f, "spaces"),
            Int(f, "hirelingCount") ?? 0,
            Strings(f, "orders"),
            [.. Array(f, "orderOptions").Select(ParseOption)],
            FlattenText(f, "entries"),
            e.SourceBook,
            e.Page ?? 0,
            Bool(f, "allowMultiple"));
    }

    private static Prerequisite ParsePrerequisite(JsonElement p) =>
        new(Str(p, "kind") is { Length: > 0 } k ? k : "other", Strings(p, "values"), Str(p, "label"));

    private static OrderOption ParseOption(JsonElement o) =>
        new(Str(o, "order"), Str(o, "option"), Int(o, "minLevel"), Int(o, "costGp"), Int(o, "days"), Str(o, "text"),
            Str(o, "costFrom") is { Length: > 0 } cf ? cf : null);

    /// <summary>Strings stay as they are; a named block becomes "Name. text"; blocks and lists nest.</summary>
    private static string FlattenText(JsonElement fields, string name)
    {
        if (fields.ValueKind != JsonValueKind.Object || !fields.TryGetProperty(name, out var entries)) return "";
        var lines = new List<string>();
        Flatten(entries, lines);
        return string.Join("\n", lines.Where(l => l.Length > 0));
    }

    private static void Flatten(JsonElement node, List<string> lines)
    {
        switch (node.ValueKind)
        {
            case JsonValueKind.String:
                lines.Add(node.GetString() ?? "");
                break;
            case JsonValueKind.Array:
                foreach (var item in node.EnumerateArray()) Flatten(item, lines);
                break;
            case JsonValueKind.Object:
                var inner = new List<string>();
                foreach (var key in new[] { "entries", "items" })
                    if (node.TryGetProperty(key, out var children)) Flatten(children, inner);
                if (node.TryGetProperty("name", out var n) && n.ValueKind == JsonValueKind.String && inner.Count > 0)
                    inner[0] = $"{n.GetString()}. {inner[0]}";
                lines.AddRange(inner);
                break;
        }
    }

    // ---- rules ------------------------------------------------------------------------------------------------

    private async Task<BastionRules> LoadRulesAsync(CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);

        var slots = (await TableAsync(db, "special-facility-acquisition", ct))
            .Select(r => (Level: ToInt(r, "level"), Count: ToInt(r, "specialfacilities")))
            .Where(r => r.Level is not null && r.Count is not null)
            .Select(r => new SlotRow(r.Level!.Value, r.Count!.Value))
            .OrderBy(r => r.Level).ToList();

        var add = new Dictionary<string, GpDays>(StringComparer.OrdinalIgnoreCase);
        foreach (var r in await TableAsync(db, "basic-facility-costs", ct))
            if (r.GetValueOrDefault("space") is { Length: > 0 } space && ToInt(r, "gp") is { } gp && ToInt(r, "days") is { } days)
                add[space] = new GpDays(gp, days);

        var enlarge = new List<EnlargeRow>();
        foreach (var r in await TableAsync(db, "basic-facility-enlarging", ct))
            if (r.GetValueOrDefault("from") is { Length: > 0 } from && r.GetValueOrDefault("to") is { Length: > 0 } to
                && ToInt(r, "gp") is { } gp && ToInt(r, "days") is { } days)
                enlarge.Add(new EnlargeRow(from, to, gp, days));

        var crafting = new Dictionary<string, GpDays>(StringComparer.OrdinalIgnoreCase);
        foreach (var r in await TableAsync(db, "magic-item-crafting", ct))
            if (r.GetValueOrDefault("rarity") is { Length: > 0 } rarity && ToInt(r, "gp") is { } gp && ToInt(r, "days") is { } days)
                crafting[rarity] = new GpDays(gp, days);

        var events = new List<BastionEvent>();
        foreach (var r in await TableAsync(db, "bastion-events", ct))
            if (ToInt(r, "from") is { } from && ToInt(r, "to") is { } to)
                events.Add(new BastionEvent(from, to, r.GetValueOrDefault("event") ?? "", r.GetValueOrDefault("text") ?? ""));

        return new BastionRules(slots, add, enlarge, crafting, [.. events.OrderBy(e => e.From)]);
    }

    /// <summary>The rows of one table as column-name (lower case) to cell maps; an absent table gives no rows.</summary>
    private static async Task<List<Dictionary<string, string>>> TableAsync(AppDbContext db, string slug, CancellationToken ct)
    {
        var id = TablePrefix + slug;
        var table = await db.StructuredTables.FirstOrDefaultAsync(t => t.CanonicalId == id, ct);
        if (table is null) return [];
        var columns = JsonSerializer.Deserialize<List<string>>(table.ColumnsJson, PlainOpts) ?? [];
        var rows = await db.StructuredTableRows.Where(r => r.TableId == table.Id).OrderBy(r => r.RowIndex).ToListAsync(ct);
        var result = new List<Dictionary<string, string>>();
        foreach (var row in rows)
        {
            var cells = JsonSerializer.Deserialize<List<CanonicalCell>>(row.CellsJson, PlainOpts) ?? [];
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            for (var i = 0; i < columns.Count && i < cells.Count; i++) map[columns[i].Trim()] = cells[i].Value?.Trim() ?? "";
            result.Add(map);
        }
        return result;
    }

    private static int? ToInt(Dictionary<string, string> row, string column) =>
        row.TryGetValue(column, out var v)
        && int.TryParse(v.Replace(",", "", StringComparison.Ordinal), NumberStyles.Integer, CultureInfo.InvariantCulture, out var n)
            ? n : null;

    // ---- json helpers -----------------------------------------------------------------------------------------

    private static string Str(JsonElement o, string name) =>
        o.ValueKind == JsonValueKind.Object && o.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String
            ? v.GetString() ?? "" : "";

    private static int? Int(JsonElement o, string name)
    {
        if (o.ValueKind != JsonValueKind.Object || !o.TryGetProperty(name, out var v)) return null;
        if (v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out var n)) return n;
        return v.ValueKind == JsonValueKind.String && int.TryParse(v.GetString(), CultureInfo.InvariantCulture, out var s) ? s : null;
    }

    private static bool Bool(JsonElement o, string name) =>
        o.ValueKind == JsonValueKind.Object && o.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.True;

    private static List<JsonElement> Array(JsonElement o, string name) =>
        o.ValueKind == JsonValueKind.Object && o.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Array
            ? [.. v.EnumerateArray().Where(i => i.ValueKind == JsonValueKind.Object)] : [];

    private static List<string> Strings(JsonElement o, string name) =>
        o.ValueKind == JsonValueKind.Object && o.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Array
            ? [.. v.EnumerateArray().Where(i => i.ValueKind == JsonValueKind.String).Select(i => i.GetString() ?? "")] : [];
}
