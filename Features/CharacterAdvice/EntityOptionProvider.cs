using System.Text.Json;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

namespace DndMcpAICsharpFun.Features.CharacterAdvice;

/// <summary>
/// Cited subclass/feat/spell option menus, queried live from the typed <c>dnd_entities</c> store —
/// every option returned is a real entity with provenance, never invented. Subclass and class
/// spell menus are complete; the feat menu is a top-K sample (see <see cref="TopK"/>).
/// </summary>
public sealed class EntityOptionProvider(IEntityRetrievalService retrieval)
{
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
        var listed = await retrieval.ListAsync(query, ListCap, ct);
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
        var envelopes = await retrieval.ListFullAsync(query, ct);
        return [.. envelopes
            .Where(e => e.Type == EntityType.Feat && string.Equals(e.Edition, edition, StringComparison.OrdinalIgnoreCase))
            .OrderBy(e => e.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(e => e.SourceBook, StringComparer.OrdinalIgnoreCase)
            .DistinctBy(e => e.Name, StringComparer.OrdinalIgnoreCase)
            .Select(e =>
            {
                var (prerequisite, repeatable) = FeatFacts(e.Fields);
                string? category = e.Fields.ValueKind == JsonValueKind.Object
                    && e.Fields.TryGetProperty("category", out var c) && c.ValueKind == JsonValueKind.String
                    ? c.GetString() : null;
                return new FeatEntry(new CitedOption(e.Id, e.Name, e.SourceBook, prerequisite, repeatable), category);
            })];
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
            return new CitedOption(r.Id, r.Name, r.SourceBook, prerequisite, repeatable);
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
        var allowed = await retrieval.ListAsync(listQuery, ListCap, ct);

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