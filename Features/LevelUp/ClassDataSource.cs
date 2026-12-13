using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>
/// Class, subclass and option-list reads for the level-up engine. Class and subclass matching is exact on name and
/// edition (else null); the progression table is read from the structured tables of the edition; every answer is
/// cached (key <c>levelup:{kind}:{edition}:{class}:{level}</c>), a missing class only for five minutes.
/// </summary>
public sealed class ClassDataSource(
    IEntityRetrievalService retrieval,
    IDbContextFactory<AppDbContext> dbf,
    IFusionCache cache,
    TimeSpan? missingDuration = null) : IClassDataSource
{
    public static readonly TimeSpan CacheDuration = TimeSpan.FromHours(6);
    public static readonly TimeSpan MissingDuration = TimeSpan.FromMinutes(5);

    private readonly TimeSpan _missingDuration = missingDuration ?? MissingDuration;

    // Two embedding searches at most (400, then 800), not four: each costs a round trip to the embedding model.
    private const int InvocationTopK = 400;
    private const int InvocationMaxTopK = 800;
    private static readonly JsonSerializerOptions WebOpts = new(JsonSerializerDefaults.Web);
    private static readonly JsonSerializerOptions PlainOpts = new();

    private readonly EntityOptionProvider _options = new(retrieval);

    private static string Key(string kind, DndVersion edition, string className, int level) =>
        $"levelup:{kind}:{edition}:{className.Trim().ToLowerInvariant()}:{level}";

    /// <summary>Kinds whose list does not depend on the class asking: one cache entry per edition, so the warm-up and
    /// every class share it (a class name in the key made each class repeat the whole feat scan).</summary>
    internal static bool ClassIndependent(ChoiceListKind kind) =>
        kind is ChoiceListKind.Feat or ChoiceListKind.EpicBoon or ChoiceListKind.Metamagic or ChoiceListKind.Maneuver
            or ChoiceListKind.Invocation or ChoiceListKind.Species or ChoiceListKind.Background;

    /// <summary>An empty option list is kept only briefly: it may come from a half-loaded store.</summary>
    private static readonly TimeSpan EmptyListDuration = TimeSpan.FromSeconds(30);

    public async Task<ClassData?> GetClassAsync(string className, DndVersion edition, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(className)) return null;
        return await cache.GetOrSetAsync<ClassData?>(Key("classdata", edition, className, 0), async (ctx, token) =>
        {
            var result = await LoadClassAsync(className, edition, token);
            // A missing class, or one whose progression table is not ingested yet, is retried soon.
            if (result is null || result.Table.Count == 0) ctx.Options.Duration = _missingDuration;
            return result;
        }, token: ct);
    }

    public async Task<SubclassFields?> GetSubclassAsync(string subclass, DndVersion edition, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(subclass)) return null;
        return await cache.GetOrSetAsync<SubclassFields?>(Key("subclassfields", edition, subclass, 0), async (ctx, token) =>
        {
            var hit = await FindExactAsync(subclass, EntityType.Subclass, edition, token);
            var fields = hit?.Fields.Deserialize<SubclassFields>(WebOpts);
            // The entity's fields carry no "source"; the citation is the hit's source book.
            if (fields is not null && hit is not null) fields = fields with { Source = hit.SourceBook };
            if (fields is null) ctx.Options.Duration = _missingDuration;
            return fields;
        }, token: ct);
    }

    public async Task<HpPerLevel?> GetHpPerLevelAsync(EntityType type, string name, DndVersion edition, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(name)) return null;
        return await cache.GetOrSetAsync<HpPerLevel?>(Key($"hpperlevel-{type}", edition, name, 0), async (ctx, token) =>
        {
            var hit = await FindExactAsync(name, type, edition, token);
            var bonus = hit is null ? null : HpPerLevel.From(hit.Fields);
            // Most entities give none: remembered for the full time once the entity itself was found.
            if (hit is null) ctx.Options.Duration = _missingDuration;
            return bonus;
        }, token: ct);
    }

    public async Task<MagicItemBonuses?> GetMagicItemAsync(string name, DndVersion edition, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(name)) return null;
        return await cache.GetOrSetAsync<MagicItemBonuses?>(Key("magicitem", edition, name, 0), async (ctx, token) =>
        {
            // A hero's equipment is mostly mundane gear: an item that is not a magic item is a quick, cached miss.
            var hit = await FindExactAsync(name, EntityType.MagicItem, edition, token, listWholeType: false);
            if (hit is null) ctx.Options.Duration = _missingDuration;
            return hit is null ? null : MagicItemBonuses.From(hit.Name, hit.Fields);
        }, token: ct);
    }

    public async Task<IReadOnlyDictionary<int, int>?> GetAdvancementAsync(DndVersion edition, CancellationToken ct) =>
        await cache.GetOrSetAsync<IReadOnlyDictionary<int, int>?>(Key("advancement", edition, "", 0), async (ctx, token) =>
        {
            var name = edition == DndVersion.Edition2024 ? "Level Advancement" : "Beyond 1st Level";
            var hit = await FindExactAsync(name, EntityType.Lore, edition, token);
            var map = ParseAdvancement(hit?.Fields);
            if (map is null) ctx.Options.Duration = _missingDuration;
            return map;
        }, token: ct);

    /// <summary>The <c>advancement</c> array of <c>{level, xp}</c> rows as a level to XP map; null when absent or empty.</summary>
    internal static IReadOnlyDictionary<int, int>? ParseAdvancement(JsonElement? fields)
    {
        if (fields is not { ValueKind: JsonValueKind.Object } f
            || !f.TryGetProperty("advancement", out var rows) || rows.ValueKind != JsonValueKind.Array) return null;
        var map = new Dictionary<int, int>();
        foreach (var row in rows.EnumerateArray())
            if (row.ValueKind == JsonValueKind.Object
                && row.TryGetProperty("level", out var l) && l.ValueKind == JsonValueKind.Number && l.TryGetInt32(out var level)
                && row.TryGetProperty("xp", out var x) && x.ValueKind == JsonValueKind.Number && x.TryGetInt32(out var xp))
                map[level] = xp;
        return map.Count == 0 ? null : map;
    }

    public async Task<IReadOnlyList<CitedOption>> OptionsAsync(
        ChoiceListKind kind, string className, int spellLevel, DndVersion edition, CancellationToken ct)
    {
        className ??= "";
        var level = kind == ChoiceListKind.Spell ? spellLevel : 0;
        var keyClass = ClassIndependent(kind) ? "" : className;
        var list = await cache.GetOrSetAsync<IReadOnlyList<CitedOption>>(Key(kind.ToString(), edition, keyClass, level),
            async (ctx, token) =>
            {
                var loaded = await LoadOptionsAsync(kind, className, spellLevel, edition, token);
                if (loaded.Count == 0) ctx.Options.Duration = Min(_missingDuration, EmptyListDuration);
                return loaded;
            }, token: ct);
        return list ?? [];
    }

    private static TimeSpan Min(TimeSpan a, TimeSpan b) => a < b ? a : b;

    /// <summary>Every feat of the edition with its category, scanned once and shared by the feat, epic boon, origin feat
    /// and fighting style lists.</summary>
    private async Task<IReadOnlyList<EntityOptionProvider.FeatEntry>> FeatsAsync(string edition, CancellationToken ct) =>
        await cache.GetOrSetAsync<IReadOnlyList<EntityOptionProvider.FeatEntry>>($"levelup:allfeats:{edition}",
            async (ctx, token) =>
            {
                var feats = await _options.AllFeats(edition, token);
                if (feats.Count == 0) ctx.Options.Duration = Min(_missingDuration, EmptyListDuration);
                return feats;
            }, token: ct) ?? [];

    // The entity of that exact name, type and edition by a payload filter (no embedding). A name typed in another case
    // ("sorcerer") is tried once more in title case. Of several books' entries the player's handbook wins.
    private async Task<EntityEnvelope?> FindExactAsync(
        string name, EntityType type, DndVersion edition, CancellationToken ct, bool listWholeType = true)
    {
        var edName = edition.ToString();
        var trimmed = name.Trim();
        foreach (var candidate in new[] { trimmed, TitleCase(trimmed) }.Distinct(StringComparer.Ordinal))
        {
            var rows = await retrieval.ListFullAsync(Query(candidate, type, edName, 5) with { Name = candidate }, ct);
            var hit = rows
                .Where(r => r.Type == type
                    && string.Equals(r.Name, trimmed, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(r.Edition, edName, StringComparison.OrdinalIgnoreCase))
                .OrderBy(r => r.Id.StartsWith("phb", StringComparison.OrdinalIgnoreCase) ? 0 : 1)
                .ThenBy(r => r.Id, StringComparer.Ordinal)
                .FirstOrDefault();
            if (hit is not null) return hit;
        }
        // A caller that looks up many names, most of them not entities of the type (a hero's equipment), skips the full listing.
        if (!listWholeType) return null;
        // No payload field holds a lower-cased name, so a name in any other case ("way of the open hand") is found by
        // listing the type and edition and comparing ignoring case.
        var all = await retrieval.ListFullAsync(Query(trimmed, type, edName, 5), ct);
        return all
            .Where(r => r.Type == type
                && string.Equals(r.Name.Trim(), trimmed, StringComparison.OrdinalIgnoreCase)
                && string.Equals(r.Edition, edName, StringComparison.OrdinalIgnoreCase))
            .OrderBy(r => r.Id.StartsWith("phb", StringComparison.OrdinalIgnoreCase) ? 0 : 1)
            .ThenBy(r => r.Id, StringComparer.Ordinal)
            .FirstOrDefault();
    }

    private static string TitleCase(string s) => string.Join(' ', s.Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .Select(w => char.ToUpperInvariant(w[0]) + w[1..].ToLowerInvariant()));

    private static EntitySearchQuery Query(string text, EntityType? type, string edition, int topK) =>
        new(text, type, null, edition, null, null, null, null, null, null, null, topK);

    private async Task<ClassData?> LoadClassAsync(string className, DndVersion edition, CancellationToken ct)
    {
        var hit = await FindExactAsync(className, EntityType.Class, edition, ct);
        var fields = hit?.Fields.Deserialize<ClassFields>(WebOpts);
        if (hit is null || fields is null) return null;
        var table = await LoadTableAsync(hit.Name, edition, ct);
        return new ClassData(hit.Name, edition, fields, table);
    }

    private async Task<IReadOnlyList<ProgressionRow>> LoadTableAsync(string className, DndVersion edition, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var suffix = $".table.{EntityIdSlug.Slug(className)}";
        var tables = await CharacterResolutionService.TablesBySuffix(db, suffix, edition).Take(2).ToListAsync(ct);
        if (tables.Count > 1)
            tables = [.. tables.Where(t => t.CanonicalId.StartsWith("phb", StringComparison.OrdinalIgnoreCase))];
        if (tables.Count != 1) return [];

        var table = tables[0];
        var columns = JsonSerializer.Deserialize<List<string>>(table.ColumnsJson, PlainOpts) ?? [];
        int Col(params string[] names) =>
            columns.FindIndex(c => names.Any(n => string.Equals(c.Trim(), n, StringComparison.OrdinalIgnoreCase)));
        var levelCol = Col("Level");
        var cantripCol = Col("Cantrips Known", "Cantrips");
        var knownCol = Col("Spells Known");
        var preparedCol = Col("Prepared Spells");
        var invocationCol = Col("Invocations Known", "Eldritch Invocations", "Invocations");
        var masteryCol = Col("Weapon Mastery");

        var rows = await db.StructuredTableRows.Where(r => r.TableId == table.Id).OrderBy(r => r.RowIndex).ToListAsync(ct);
        var result = new List<ProgressionRow>();
        foreach (var row in rows)
        {
            var cells = JsonSerializer.Deserialize<List<CanonicalCell>>(row.CellsJson, PlainOpts) ?? [];
            string? Cell(int col) => col >= 0 && col < cells.Count ? cells[col].Value : null;
            var level = LeadingInt(Cell(levelCol)) ?? row.RowIndex + 1;
            result.Add(new ProgressionRow(level, LeadingInt(Cell(cantripCol)), LeadingInt(Cell(knownCol)),
                LeadingInt(Cell(preparedCol)), LeadingInt(Cell(invocationCol)), LeadingInt(Cell(masteryCol))));
        }
        return result;
    }

    /// <summary>The leading integer of a cell ("1st" is 1); a blank, "-" or "—" cell is null.</summary>
    internal static int? LeadingInt(string? cell)
    {
        if (string.IsNullOrWhiteSpace(cell)) return null;
        var s = cell.Trim();
        var end = 0;
        while (end < s.Length && char.IsAsciiDigit(s[end])) end++;
        return end > 0 && int.TryParse(s[..end], out var n) ? n : null;
    }

    private async Task<IReadOnlyList<CitedOption>> LoadOptionsAsync(
        ChoiceListKind kind, string className, int spellLevel, DndVersion edition, CancellationToken ct)
    {
        var ed = edition.ToString();
        switch (kind)
        {
            case ChoiceListKind.Subclass:
                return await _options.SubclassOptions(className, ed, ct);
            case ChoiceListKind.Feat:
                // Every feat an Ability Score Improvement can take: general feats and origin feats (2024 allows both), or
                // every feat when the book gives no category (2014). Fighting style and epic boon feats have their own
                // picks, and the Ability Score Improvement feat itself is the pick being made.
                return [.. (await FeatsAsync(ed, ct))
                    .Where(f => f.Category is null
                        || string.Equals(f.Category, "G", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(f.Category, "O", StringComparison.OrdinalIgnoreCase))
                    .Where(f => !string.Equals(f.Option.Name, "Ability Score Improvement", StringComparison.OrdinalIgnoreCase))
                    .Select(f => f.Option)];
            case ChoiceListKind.EpicBoon:
                if (edition != DndVersion.Edition2024) return [];
                var feats = await FeatsAsync(ed, ct);
                var boons = feats.Where(f => string.Equals(f.Category, "EB", StringComparison.OrdinalIgnoreCase)).ToList();
                // A corpus without the category falls back to the "Boon of ..." names.
                return [.. (boons.Count > 0
                        ? boons
                        : feats.Where(f => f.Option.Name.StartsWith(ClassSpecificOptions.EpicBoonPrefix, StringComparison.OrdinalIgnoreCase)))
                    .Select(f => f.Option)];
            case ChoiceListKind.Spell:
                return await _options.SpellOptions(className, spellLevel, ed, ct);
            case ChoiceListKind.Cantrip:
                return await _options.SpellOptions(className, 0, ed, ct);
            case ChoiceListKind.Species:
                return await ListOfTypeAsync(EntityType.Race, ed, ct);
            case ChoiceListKind.Background:
                return await ListOfTypeAsync(EntityType.Background, ed, ct);
            case ChoiceListKind.Invocation:
                return await InvocationsAsync(ed, ct);
            case ChoiceListKind.FeatCategory:
                return await FeatsOfCategoryAsync(className, ed, ct);
            case ChoiceListKind.FightingStyle:
                return await FightingStylesAsync(className, edition, ct);
            default:
                return await NamedOptionsAsync(kind, edition, ct);
        }
    }

    private async Task<IReadOnlyList<CitedOption>> ListOfTypeAsync(EntityType type, string edition, CancellationToken ct)
    {
        var listed = await retrieval.ListAsync(Query(type.ToString(), type, edition, 25), 200, ct);
        return [.. listed.Rows
            .OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(r => r.SourceBook, StringComparer.OrdinalIgnoreCase)
            .DistinctBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
            .Select(r => new CitedOption(r.Id, r.Name, r.SourceBook))];
    }

    // Lore entities with fields.category "Eldritch Invocations". Retrieval cannot filter on a payload category and a
    // set listing is capped (200) below the size of an edition's Lore, so the lore hits for the category name are
    // fetched with a growing TopK until the count of category matches stops growing (or the search returns fewer
    // hits than asked for, i.e. the corpus is exhausted), then filtered here.
    private async Task<IReadOnlyList<CitedOption>> InvocationsAsync(string edition, CancellationToken ct)
    {
        List<EntityDiagnosticResult> matches = [];
        for (var topK = InvocationTopK; topK <= InvocationMaxTopK; topK *= 2)
        {
            var hits = await retrieval.SearchDiagnosticAsync(
                Query(ClassSpecificOptions.InvocationCategory, EntityType.Lore, edition, topK), ct);
            var found = hits
                .Where(h => string.Equals(h.Edition, edition, StringComparison.OrdinalIgnoreCase)
                    && HasCategory(h.Fields, ClassSpecificOptions.InvocationCategory))
                .ToList();
            var grew = found.Count > matches.Count;
            matches = found;
            if (hits.Count < topK || !grew) break;
        }
        return [.. matches
            .OrderBy(h => h.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(h => h.SourceBook, StringComparer.OrdinalIgnoreCase)
            .DistinctBy(h => h.Name, StringComparer.OrdinalIgnoreCase)
            .Select(h => new CitedOption(h.Id, h.Name, h.SourceBook))];
    }

    // Feat entities whose fields.category is the code ("O" = origin). Same growing-TopK approach as the invocations;
    // a corpus whose feats carry no category yields an empty list (the form then takes a typed pick).
    private async Task<IReadOnlyList<CitedOption>> FeatsOfCategoryAsync(string category, string edition, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(category)) return [];
        return [.. (await FeatsAsync(edition, ct))
            .Where(f => string.Equals(f.Category, category, StringComparison.OrdinalIgnoreCase))
            .Select(f => f.Option)];
    }

    private static bool HasCategory(JsonElement fields, string category) =>
        fields.ValueKind == JsonValueKind.Object
        && fields.TryGetProperty("category", out var cat)
        && cat.ValueKind == JsonValueKind.String
        && string.Equals(cat.GetString(), category, StringComparison.OrdinalIgnoreCase);

    // Hand-list names kept only when a Lore entity of that exact name and the kind's category exists in the edition.
    // A same-name Lore of another category is not offered.
    private async Task<IReadOnlyList<CitedOption>> NamedOptionsAsync(ChoiceListKind kind, DndVersion edition, CancellationToken ct)
    {
        var category = kind == ChoiceListKind.Maneuver ? "Maneuver Options" : "Metamagic Options";
        var hits = await NamedLoreAsync(ClassSpecificOptions.Names(kind, edition), edition.ToString(), category, ct);
        return [.. hits
            .Select(h => new CitedOption(h.Id, h.Name, h.SourceBook))
            .OrderBy(o => o.Name, StringComparer.OrdinalIgnoreCase)];
    }

    // One payload-filter listing per name (type, edition, exact name), all at once: no embedding calls.
    private async Task<IReadOnlyList<EntityEnvelope>> NamedLoreAsync(
        IReadOnlyList<string> names, string ed, string category, CancellationToken ct)
    {
        var lists = await Task.WhenAll(names.Select(name =>
            retrieval.ListFullAsync(Query(name, EntityType.Lore, ed, 10) with { Name = name }, ct)));
        // Every same-name Lore of the category counts (a book may print one option twice, for different classes).
        return [.. lists.SelectMany(rows => rows).Where(h =>
            h.Type == EntityType.Lore
            && string.Equals(h.Edition, ed, StringComparison.OrdinalIgnoreCase)
            && names.Contains(h.Name, StringComparer.OrdinalIgnoreCase)
            && HasCategory(h.Fields, category))];
    }

    // 2024: fighting styles are the Feat entities of category "FS"; every class that has the Fighting Style feature takes
    // them. 2014: the Lore options of category "Fighting Style Options", kept for the class when the entity's
    // featureType (5etools optionalfeature, e.g. "FS:F") shares a code with the class's optionalfeatureProgression. A
    // class without that data, or an option without featureType, gets nothing: never offered to everyone.
    private async Task<IReadOnlyList<CitedOption>> FightingStylesAsync(string className, DndVersion edition, CancellationToken ct)
    {
        var ed = edition.ToString();
        if (edition == DndVersion.Edition2024)
            return [.. (await FeatsAsync(ed, ct))
                .Where(f => string.Equals(f.Category, "FS", StringComparison.OrdinalIgnoreCase))
                .Select(f => f.Option)];

        var codes = FightingStyleCodes((await GetClassAsync(className, edition, ct))?.Fields);
        if (codes.Count == 0) return [];
        var hits = await NamedLoreAsync(ClassSpecificOptions.Names(ChoiceListKind.FightingStyle, edition), ed, "Fighting Style Options", ct);
        return [.. hits
            .Where(h => FeatureTypes(h.Fields).Any(codes.Contains))
            .Select(h => new CitedOption(h.Id, h.Name, h.SourceBook))
            .OrderBy(o => o.Name, StringComparer.OrdinalIgnoreCase)
            .DistinctBy(o => o.Name, StringComparer.OrdinalIgnoreCase)];
    }

    /// <summary>The "FS:x" codes of a class's 5etools <c>optionalfeatureProgression</c> (e.g. "FS:F" for the Fighter).</summary>
    internal static HashSet<string> FightingStyleCodes(ClassFields? fields)
    {
        var codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (fields?.OptionalfeatureProgression is not { ValueKind: JsonValueKind.Array } progression) return codes;
        foreach (var entry in progression.EnumerateArray())
            foreach (var code in FeatureTypes(entry))
                if (code.StartsWith("FS:", StringComparison.OrdinalIgnoreCase)) codes.Add(code);
        return codes;
    }

    /// <summary>The 5etools <c>featureType</c> codes of an optional feature or of a class progression entry.</summary>
    internal static IEnumerable<string> FeatureTypes(JsonElement fields) =>
        fields.ValueKind == JsonValueKind.Object && fields.TryGetProperty("featureType", out var ft) && ft.ValueKind == JsonValueKind.Array
            ? ft.EnumerateArray().Where(e => e.ValueKind == JsonValueKind.String).Select(e => e.GetString()!)
            : [];
}
