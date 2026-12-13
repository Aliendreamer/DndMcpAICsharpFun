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
/// (structured tables of the 2024 DMG, <c>dmg24.table.*</c>). Cached six hours (keys <c>bastion:facilities:2024:v3</c> and
/// <c>bastion:rules:2024</c>); an empty answer is kept thirty seconds. A missing table gives empty rules, not an error.
/// </summary>
public sealed class BastionDataSource(
    IEntityRetrievalService retrieval,
    IDbContextFactory<AppDbContext> dbf,
    IFusionCache cache,
    TimeSpan? emptyDuration = null,
    ILogger<BastionDataSource>? log = null) : IBastionDataSource
{
    public static readonly TimeSpan CacheDuration = TimeSpan.FromHours(6);
    public static readonly TimeSpan EmptyDuration = TimeSpan.FromSeconds(30);

    // ":v3": the records now hold typed orders, spaces and prerequisites, so a cache filled by an earlier shape is not read.
    public const string FacilitiesKey = "bastion:facilities:2024:v3";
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
        // The data is cached, so each problem is reported once per load.
        var seen = new HashSet<string>();
        void warn(string message)
        {
            if (seen.Add(message)) log?.LogWarning("Bastion data: {Message}; it is skipped", message);
        }
        return [.. rows
            .Where(r => r.Type == EntityType.BastionFacility
                && string.Equals(r.Edition, edition, StringComparison.OrdinalIgnoreCase))
            .Select(r => Parse(r, warn))
            .DistinctBy(f => f.Name, StringComparer.OrdinalIgnoreCase)
            .OrderBy(f => f.Type)
            .ThenBy(f => f.Level)
            .ThenBy(f => f.Name, StringComparer.OrdinalIgnoreCase)];
    }

    internal static FacilityData Parse(EntityEnvelope e, Action<string>? warn = null)
    {
        var f = e.Fields;
        var type = Str(f, "facilityType");
        return new FacilityData(
            e.Name,
            string.Equals(type, "basic", StringComparison.OrdinalIgnoreCase) ? FacilityType.Basic : FacilityType.Special,
            Int(f, "level") ?? 0,
            [.. Array(f, "prerequisites").Select(ParsePrerequisite)],
            [.. Strings(f, "spaces").Select(s => ParseOrNull<FacilitySpace>(s, warn, $"{e.Name}: unknown space '{s}'"))
                .OfType<FacilitySpace>()],
            Int(f, "hirelingCount") ?? 0,
            [.. Strings(f, "orders").Select(s => ParseOrNull<BastionOrder>(s, warn, $"{e.Name}: unknown order '{s}'"))
                .OfType<BastionOrder>()],
            [.. Array(f, "orderOptions").Select(o => ParseOption(o, e.Name, warn)).OfType<OrderOption>()],
            FlattenText(f, "entries"),
            e.SourceBook,
            e.Page ?? 0,
            Bool(f, "allowMultiple"));
    }

    private static T? ParseOrNull<T>(string text, Action<string>? warn, string message) where T : struct, Enum
    {
        if (Enum.TryParse<T>(text?.Trim(), true, out var value) && Enum.IsDefined(value)) return value;
        warn?.Invoke(message);
        return null;
    }

    private static Prerequisite ParsePrerequisite(JsonElement p)
    {
        var kind = BastionKindText.ParseKind(Str(p, "kind"));
        var values = Strings(p, "values");
        var any = kind == PrerequisiteKind.Focus && values.Any(v => v.Equals(BastionKindText.AnyFocusLabel, StringComparison.OrdinalIgnoreCase));
        var foci = values.Where(v => BastionKindText.TryParse(v, out FocusKind _))
            .Select(v => { BastionKindText.TryParse(v, out FocusKind k); return k; }).Distinct().ToList();
        return new Prerequisite(kind, foci, any, Str(p, "label"));
    }

    // An option whose order is not one of the known ones is left out (and reported by the caller's warn).
    private static OrderOption? ParseOption(JsonElement o, string facility, Action<string>? warn)
    {
        var order = ParseOrNull<BastionOrder>(Str(o, "order"), warn, $"{facility}: unknown order '{Str(o, "order")}' on option '{Str(o, "option")}'");
        if (order is not { } known) return null;
        return new OrderOption(known, Str(o, "option"), Int(o, "minLevel"), Int(o, "costGp"), Int(o, "days"), Str(o, "text"),
            Str(o, "costFrom") is { Length: > 0 } cf ? cf : null,
            Strings(o, "rarities") is { Count: > 0 } rarities ? rarities : null);
    }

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

        var add = new Dictionary<FacilitySpace, GpDays>();
        foreach (var r in await TableAsync(db, "basic-facility-costs", ct))
            if (BastionKindText.TryParse(r.GetValueOrDefault("space"), out FacilitySpace space)
                && ToInt(r, "gp") is { } gp && ToInt(r, "days") is { } days)
                add[space] = new GpDays(gp, days);

        var enlarge = new List<EnlargeRow>();
        foreach (var r in await TableAsync(db, "basic-facility-enlarging", ct))
            if (BastionKindText.TryParse(r.GetValueOrDefault("from"), out FacilitySpace from)
                && BastionKindText.TryParse(r.GetValueOrDefault("to"), out FacilitySpace to)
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
