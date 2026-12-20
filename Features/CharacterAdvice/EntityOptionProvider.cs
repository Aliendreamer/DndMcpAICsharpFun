using System.Text.Json;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.CharacterAdvice;

/// <summary>
/// Cited subclass/feat/spell option menus, queried live from the typed <c>dnd_entities</c> store —
/// every option returned is a real entity with provenance, never invented. Subclass and class
/// spell menus are complete; the feat menu is a top-K sample (see <see cref="TopK"/>).
/// </summary>
public sealed class EntityOptionProvider(IEntityRetrievalService retrieval, IFusionCache? cache = null)
{
    /// <summary>The named FusionCache holding the option listings; <see cref="LevelUpOptionsInvalidator"/> clears it.</summary>
    public const string CacheName = "level-up-options";

    /// <summary>The tag every cached listing carries, so one call drops them all.</summary>
    public const string CacheTag = "level-up-options";
    private static readonly FusionCacheEntryOptions ListOptions = new(TimeSpan.FromHours(1));
    private const int TopK = 25;
    private const int ListCap = 200;
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    /// <summary>
    /// Every stored subclass of a class and edition, sorted, each name once. The class is not a payload field Qdrant
    /// can filter on, so all subclasses of the edition are fetched and kept by <see cref="SubclassFields.ClassName"/>.
    /// </summary>
    public async Task<IReadOnlyList<CitedOption>> SubclassOptions(
        string className, string edition, CancellationToken ct)
    {
        var query = new EntitySearchQuery(
            QueryText: className,
            Type: EntityType.Subclass,
            SourceBook: null,
            Edition: edition,
            BookType: null,
            SettingTag: null,
            Keyword: null,
            CrNumericLte: null,
            CrNumericGte: null,
            SpellLevel: null,
            DamageType: null,
            TopK: TopK);
        var listed = await ListCachedAsync(query, ListCap, ct);
        var entities = await retrieval.GetByIdsAsync([.. listed.Rows.Select(r => r.Id)], ct);

        return entities.Values
            .Select(e => e.Envelope)
            .Where(e => string.Equals(
                e.Fields.Deserialize<SubclassFields>(JsonOpts)?.ClassName, className, StringComparison.OrdinalIgnoreCase))
            .OrderBy(e => e.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(e => e.SourceBook, StringComparer.OrdinalIgnoreCase)
            .DistinctBy(e => e.Name, StringComparer.OrdinalIgnoreCase)
            .Select(e => new CitedOption(e.Id, e.Name, e.SourceBook))
            .ToList();
    }

    /// <summary>
    /// The entity of that exact name, type and edition by a payload filter (no embedding). A name typed in another case
    /// ("ranger") is tried once more in title case, and then found by comparing ignoring case over the type's whole
    /// listing. Of several books' entries the player's handbook wins. Null when there is none.
    /// </summary>
    public async Task<EntityEnvelope?> FindExactAsync(EntityType type, string name, string edition, CancellationToken ct)
    {
        var trimmed = name.Trim();
        if (trimmed.Length == 0) return null;
        var baseQuery = new EntitySearchQuery(
            QueryText: trimmed, Type: type, SourceBook: null, Edition: edition, BookType: null, SettingTag: null,
            Keyword: null, CrNumericLte: null, CrNumericGte: null, SpellLevel: null, DamageType: null, TopK: 5);
        foreach (var candidate in new[] { trimmed, TitleCase(trimmed) }.Distinct(StringComparer.Ordinal))
        {
            var rows = await ListFullCachedAsync(baseQuery with { QueryText = candidate, Name = candidate }, ct);
            if (Pick(rows) is { } hit) return hit;
        }
        // No payload field holds a lower-cased name, so a name in any other case is found in the type's whole listing.
        // The key is one per type and edition: the typed name is left out, so every name that falls through shares it.
        return Pick(await ListFullCachedAsync(baseQuery with { QueryText = type.ToString() }, ct));

        EntityEnvelope? Pick(IReadOnlyList<EntityEnvelope> rows) => rows
            .Where(r => r.Type == type
                && string.Equals(r.Name.Trim(), trimmed, StringComparison.OrdinalIgnoreCase)
                && string.Equals(r.Edition, edition, StringComparison.OrdinalIgnoreCase))
            .OrderBy(r => r.Id.StartsWith("phb", StringComparison.OrdinalIgnoreCase) ? 0 : 1)
            .ThenBy(r => r.Id, StringComparer.Ordinal)
            .FirstOrDefault();
    }

    private static string TitleCase(string s) => string.Join(' ', s.Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .Select(w => char.ToUpperInvariant(w[0]) + w[1..].ToLowerInvariant()));

    private Task<EntitySetResult> ListCachedAsync(EntitySearchQuery query, int cap, CancellationToken ct) =>
        CachedAsync($"set:{cap}:{JsonSerializer.Serialize(query, JsonOpts)}",
            token => retrieval.ListAsync(query, cap, token), set => set.Rows.Count > 0, ct);

    private Task<IReadOnlyList<EntityEnvelope>> ListFullCachedAsync(EntitySearchQuery query, CancellationToken ct) =>
        CachedAsync($"full:{JsonSerializer.Serialize(query, JsonOpts)}",
            token => retrieval.ListFullAsync(query, token), rows => rows.Count > 0, ct);

    /// <summary>A read once an hour per key. Only a non-empty result is kept, so a book that arrives later shows at once.
    /// Without a cache (tests that build the provider directly) every call reads.</summary>
    private async Task<T> CachedAsync<T>(string key, Func<CancellationToken, Task<T>> load, Func<T, bool> hasData, CancellationToken ct)
    {
        if (cache is null) return await load(ct);
        if (await cache.TryGetAsync<T>(key, token: ct) is { HasValue: true } hit) return hit.Value;
        var loaded = await load(ct);
        if (hasData(loaded)) await cache.SetAsync(key, loaded, ListOptions, tags: [CacheTag], token: ct);
        return loaded;
    }

    /// <summary>One feat of the edition with its structured category ("O" origin, "G" general, "FS" fighting style, "EB"
    /// epic boon; null when the book gives none).</summary>
    public sealed record FeatEntry(CitedOption Option, string? Category);

    /// <summary>
    /// EVERY feat of the edition, by a structured type and edition listing (never a ranked sample), each with its
    /// prerequisite, repeatable flag and category from the stored fields. Sorted by name, a name once.
    /// </summary>
    public async Task<IReadOnlyList<FeatEntry>> AllFeats(string edition, CancellationToken ct)
    {
        var query = new EntitySearchQuery(
            QueryText: "feat", Type: EntityType.Feat, SourceBook: null, Edition: edition, BookType: null, SettingTag: null,
            Keyword: null, CrNumericLte: null, CrNumericGte: null, SpellLevel: null, DamageType: null, TopK: ListCap);
        var envelopes = await ListFullCachedAsync(query, ct);
        return [.. envelopes
            .Where(e => e.Type == EntityType.Feat && string.Equals(e.Edition, edition, StringComparison.OrdinalIgnoreCase))
            .OrderBy(e => e.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(e => e.SourceBook, StringComparer.OrdinalIgnoreCase)
            .DistinctBy(e => e.Name, StringComparer.OrdinalIgnoreCase)
            .Select(e =>
            {
                var (prerequisite, repeatable) = FeatFacts(e.Fields);
                var ability = FeatAbilityOf(e.Fields);
                string? category = e.Fields.ValueKind == JsonValueKind.Object
                    && e.Fields.TryGetProperty("category", out var c) && c.ValueKind == JsonValueKind.String
                    ? c.GetString() : null;
                return new FeatEntry(new CitedOption(e.Id, e.Name, e.SourceBook, prerequisite, repeatable, ability), category);
            })];
    }

    /// <summary>Reads the feat's canonical <c>ability</c> array: fixed keys (<c>{"str":1}</c>) and a
    /// <c>choose</c> block (<c>from</c>, <c>amount</c> default 1). Hidden entries (the ASI feat) are skipped.</summary>
    internal static IReadOnlyList<FeatAbility>? FeatAbilityOf(JsonElement fields)
    {
        if (fields.ValueKind != JsonValueKind.Object || !fields.TryGetProperty("ability", out var ab)
            || ab.ValueKind != JsonValueKind.Array) return null;
        var alternatives = new List<FeatAbility>();
        foreach (var entry in ab.EnumerateArray())
        {
            if (entry.ValueKind != JsonValueKind.Object) continue;
            if (entry.TryGetProperty("hidden", out var h) && h.ValueKind == JsonValueKind.True) continue;
            var fixedInc = new Dictionary<string, int>();
            var from = new List<string>();
            var amount = 1;
            var count = 1;
            foreach (var p in entry.EnumerateObject())
            {
                if (p.NameEquals("choose") && p.Value.ValueKind == JsonValueKind.Object)
                {
                    if (p.Value.TryGetProperty("from", out var f) && f.ValueKind == JsonValueKind.Array)
                        from.AddRange(f.EnumerateArray().Where(x => x.ValueKind == JsonValueKind.String)
                            .Select(x => x.GetString()!.ToUpperInvariant()));
                    if (p.Value.TryGetProperty("amount", out var a) && a.ValueKind == JsonValueKind.Number) amount = a.GetInt32();
                    if (p.Value.TryGetProperty("count", out var c) && c.ValueKind == JsonValueKind.Number) count = c.GetInt32();
                }
                else if (p.Value.ValueKind == JsonValueKind.Number
                    && p.Name is "str" or "dex" or "con" or "int" or "wis" or "cha")
                    fixedInc[p.Name.ToUpperInvariant()] = p.Value.GetInt32();
            }
            if (fixedInc.Count == 0 && from.Count == 0) continue;
            alternatives.Add(new FeatAbility(fixedInc, from, amount, Math.Max(1, count)));
        }
        return alternatives.Count == 0 ? null : alternatives;
    }

    private static (string? Prerequisite, bool Repeatable) FeatFacts(JsonElement fields)
    {
        if (fields.ValueKind != JsonValueKind.Object) return (null, false);
        string? prerequisite = null;
        if (fields.TryGetProperty("prerequisite", out var pre))
        {
            var text = DndMcpAICsharpFun.Features.Entities.CanonicalText.RendererHelpers.FormatPrerequisiteReadable(pre);
            prerequisite = text.Length == 0 ? null : text;
        }
        return (prerequisite, fields.TryGetProperty("repeatable", out var rep) && rep.ValueKind == JsonValueKind.True);
    }

    /// <summary>Feat options for an edition — a top-K sample of Type=Feat entities (concept-ranked callers only).</summary>
    public async Task<IReadOnlyList<CitedOption>> FeatOptions(string edition, CancellationToken ct, string? concept = null)
    {
        var query = new EntitySearchQuery(
            QueryText: string.IsNullOrWhiteSpace(concept) ? "feat" : concept,
            Type: EntityType.Feat,
            SourceBook: null,
            Edition: edition,
            BookType: null,
            SettingTag: null,
            Keyword: null,
            CrNumericLte: null,
            CrNumericGte: null,
            SpellLevel: null,
            DamageType: null,
            TopK: TopK);
        var results = await retrieval.SearchAsync(query, ct);
        var feats = results.Where(r => r.Type == EntityType.Feat).ToList();
        // The structured fields carry the prerequisite and whether the feat can be taken again.
        var full = feats.Count == 0
            ? new Dictionary<string, EntityFullResult>()
            : (await retrieval.GetByIdsAsync([.. feats.Select(f => f.Id)], ct)).ToDictionary(kv => kv.Key, kv => kv.Value);
        return feats.Select(r =>
        {
            if (!full.TryGetValue(r.Id, out var entity)) return new CitedOption(r.Id, r.Name, r.SourceBook);
            var (prerequisite, repeatable) = FeatFacts(entity.Envelope.Fields);
            return new CitedOption(r.Id, r.Name, r.SourceBook, prerequisite, repeatable, FeatAbilityOf(entity.Envelope.Fields));
        }).ToList();
    }

    /// <summary>
    /// Spell options for a spell list (<paramref name="className"/>), level and edition: the spells the class can
    /// learn at <paramref name="spellLevel"/>, from the class-list join. Without a concept that is the whole list,
    /// sorted by name; with one, the concept search hits that are on the list, or the whole list if none are.
    /// Empty when the class has no list (no option is better than a wrong one).
    /// </summary>
    public async Task<IReadOnlyList<CitedOption>> SpellOptions(
        string className, int spellLevel, string edition, CancellationToken ct, string? concept = null)
    {
        var listQuery = new EntitySearchQuery(
            QueryText: className,
            Type: EntityType.Spell,
            SourceBook: null,
            Edition: edition,
            BookType: null,
            SettingTag: null,
            Keyword: null,
            CrNumericLte: null,
            CrNumericGte: null,
            SpellLevel: spellLevel,
            DamageType: null,
            TopK: TopK,
            CastableByClass: className);
        var allowed = await ListCachedAsync(listQuery, ListCap, ct);

        var classList = allowed.Rows
            .OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(r => r.SourceBook, StringComparer.OrdinalIgnoreCase)
            .DistinctBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
            .Select(r => new CitedOption(r.Id, r.Name, r.SourceBook))
            .ToList();
        if (classList.Count == 0 || string.IsNullOrWhiteSpace(concept))
            return classList;

        var allowedIds = allowed.Rows.Select(r => r.Id).ToHashSet(StringComparer.Ordinal);
        var hits = await retrieval.SearchAsync(listQuery with { QueryText = concept, CastableByClass = null }, ct);
        var matching = hits
            .Where(r => allowedIds.Contains(r.Id))
            .DistinctBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
            .Select(r => new CitedOption(r.Id, r.Name, r.SourceBook))
            .ToList();
        return matching.Count > 0 ? matching : classList;
    }
}