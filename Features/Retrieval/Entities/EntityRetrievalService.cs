using System.Text.Json;
using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Embedding;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Entities.CanonicalText;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.VectorStore.Entities;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.Retrieval.Entities;

public sealed partial class EntityRetrievalService(
    [FromKeyedServices(EmbeddingServiceKeys.Query)] IEmbeddingService embeddings,
    IEntityVectorStore store,
    IOptions<RetrievalOptions> retrievalOptions,
    RerankingService rerankingService,
    IOptions<RerankerOptions> rerankerOptions,
    SpellClassIndex spellClassIndex,
    NamedEntityLookup? nameIndex = null,
    ClassTables? classTables = null) : IEntityRetrievalService
{
    private readonly RetrievalOptions _retrieval = retrievalOptions.Value;
    private readonly RerankerOptions _rerankerOpts = rerankerOptions.Value;

    public async Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct)
    {
        var envelope = await store.GetByIdAsync(id, ct);
        return envelope is null ? null
            : new EntityFullResult(envelope with { CanonicalText = Relabel(envelope, envelope.CanonicalText) });
    }

    public async Task<IReadOnlyDictionary<string, EntityFullResult>> GetByIdsAsync(IReadOnlyList<string> ids, CancellationToken ct)
    {
        var envelopes = await store.GetByIdsAsync([.. ids.Distinct(StringComparer.Ordinal)], ct);
        return envelopes.ToDictionary(
            kv => kv.Key,
            kv => new EntityFullResult(kv.Value with { CanonicalText = Relabel(kv.Value, kv.Value.CanonicalText) }),
            StringComparer.Ordinal);
    }

    public async Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery q, CancellationToken ct)
    {
        var hits = await ExecuteAsync(q, ct);
        return hits.Select((h, i) =>
        {
            var e = h.Hit.Envelope;
            var budget = h.Named || i == 0 ? NamedChars : WideChars;
            var wholeMode = _retrieval.EntityText == EntityTextMode.Whole && budget == NamedChars;
            // Past the cap, whole mode still shows as much as the cap allows, not the 3000 of Pieces mode.
            if (wholeMode) budget = Math.Max(budget, _retrieval.EntityWholeMaxChars);
            var text = i >= WideResults ? Truncate(e.CanonicalText, SnippetChars)
                : EntityTextPieces.Matching(e.CanonicalText, e.Notes, h.Hit.PieceVectors, h.Question, budget, h.Best,
                    NamedFeatureStart(q.QueryText, e));
            var parts = _retrieval.EntityText == EntityTextMode.ModelPicks && i < WideResults
                && e.CanonicalText.Length > budget
                ? EntityTextPieces.Outline(e.CanonicalText)
                : null;
            return new EntitySearchResult(
                e.Id, e.Type, e.Name, e.SourceBook, e.Edition, e.Page, e.SettingTags,
                Relabel(e, text), h.Hit.Score, Authority: e.Authority, Parts: parts, RelatedLore: e.RelatedLore);
        }).ToList();
    }

    private string Relabel(EntityEnvelope e, string text) => classTables?.Relabel(e, text) ?? text;

    // The first results carry enough text to answer from: the chat model almost never asks for the rest of a cut
    // text, and fills the gap from memory. Bounded, because two searches share the chat's 8k context.
    private const int WideResults = 3;
    internal const int NamedChars = 3000;
    private const int WideChars = EntityTextPieces.MaxChars;
    private const int SnippetChars = 240;

    private const int DefaultSetCap = 50;
    private const int MaxSetCap = 200;

    // Upper bound on the spell set scanned for a castable-by-class join (spells are ~700 corpus-wide).
    private const int SpellClassMaxScan = 3000;

    // Upper bound on a structured full listing (a type and edition, such as all feats); far above any real set.
    private const int FullListMaxScan = 3000;

    public async Task<IReadOnlyList<EntityEnvelope>> ListFullAsync(EntitySearchQuery q, CancellationToken ct)
    {
        // The category is not a payload field, so every entity of the other filters is read and matched here; an
        // edition's Lore is far larger than the ordinary listing bound.
        var cap = q.FieldsCategory is null ? FullListMaxScan : int.MaxValue;
        var (_, hits) = await store.ListByFilterAsync(BuildFilters(q), cap, ct);
        return [.. hits.Select(h => h.Envelope).Where(e => q.FieldsCategory is null || HasCategory(e.Fields, q.FieldsCategory))];
    }

    private static bool HasCategory(JsonElement fields, string category) =>
        fields.ValueKind == JsonValueKind.Object
        && fields.TryGetProperty("category", out var c)
        && c.ValueKind == JsonValueKind.String
        && string.Equals(c.GetString(), category, StringComparison.OrdinalIgnoreCase);

    public async Task<EntitySetResult> ListAsync(EntitySearchQuery q, int cap, CancellationToken ct)
    {
        var clamped = Math.Clamp(cap <= 0 ? DefaultSetCap : cap, 1, MaxSetCap);

        // spell-class-join: a castable-by-class query needs a scroll-all-then-filter — the class
        // relationship isn't a payload field, so Qdrant can't filter it; total must be the
        // class-filtered count, not the raw spell count.
        if (!string.IsNullOrWhiteSpace(q.CastableByClass))
            return await ListSpellsByClassAsync(q, clamped, ct);

        // race-ability-filter: same query-time scroll-then-filter shape as CastableByClass —
        // the boosted-ability data isn't a payload field, so Qdrant can't filter it.
        if (!string.IsNullOrWhiteSpace(q.AbilityBonus))
            return await ListRacesByAbilityAsync(q, clamped, ct);

        // race-damage-defense-filter: same query-time scroll-then-filter shape — resist/immune
        // damage-type data isn't a payload field, so Qdrant can't filter it.
        if (!string.IsNullOrWhiteSpace(q.ResistDamage) || !string.IsNullOrWhiteSpace(q.ImmuneDamage))
            return await ListRacesByDamageDefenseAsync(q, clamped, ct);

        var (total, hits) = await store.ListByFilterAsync(BuildFilters(q), clamped, ct);
        var rows = hits.Select(h => ToRow(h.Envelope)).ToList();
        return new EntitySetResult(total, rows.Count, rows);
    }

    private async Task<EntitySetResult> ListSpellsByClassAsync(EntitySearchQuery q, int cap, CancellationToken ct)
    {
        var spellFilters = BuildFilters(q) with { Type = EntityType.Spell };
        var (_, hits) = await store.ListByFilterAsync(spellFilters, SpellClassMaxScan, ct);
        var matched = hits
            .Where(h => spellClassIndex.CanCast(q.CastableByClass!, h.Envelope.Name, h.Envelope.SourceBook))
            .ToList();
        var rows = matched.Take(cap).Select(h => ToRow(h.Envelope)).ToList();
        return new EntitySetResult(matched.Count, rows.Count, rows);
    }


    // Upper bound on the race set scanned for an ability-bonus join (races are a small corpus slice).
    private const int RaceAbilityMaxScan = 3000;

    private async Task<EntitySetResult> ListRacesByAbilityAsync(EntitySearchQuery q, int cap, CancellationToken ct)
    {
        var code = q.AbilityBonus!.Trim().ToLowerInvariant();
        var raceFilters = BuildFilters(q) with { Type = EntityType.Race };
        var (_, hits) = await store.ListByFilterAsync(raceFilters, RaceAbilityMaxScan, ct);
        var matched = hits
            .Where(h => RaceAbilityParser.BoostedAbilities(h.Envelope.Fields).Contains(code))
            .ToList();
        var rows = matched.Take(cap).Select(h => ToRow(h.Envelope)).ToList();
        return new EntitySetResult(matched.Count, rows.Count, rows);
    }

    private const int RaceDamageDefenseMaxScan = 3000;

    private async Task<EntitySetResult> ListRacesByDamageDefenseAsync(EntitySearchQuery q, int cap, CancellationToken ct)
    {
        var resist = string.IsNullOrWhiteSpace(q.ResistDamage) ? null : q.ResistDamage!.Trim().ToLowerInvariant();
        var immune = string.IsNullOrWhiteSpace(q.ImmuneDamage) ? null : q.ImmuneDamage!.Trim().ToLowerInvariant();
        var raceFilters = BuildFilters(q) with { Type = EntityType.Race };
        var (_, hits) = await store.ListByFilterAsync(raceFilters, RaceDamageDefenseMaxScan, ct);
        var matched = hits
            .Where(h =>
                (resist is null || RaceDamageDefenseParser.DamageTypes(h.Envelope.Fields, "resist").Contains(resist))
                && (immune is null || RaceDamageDefenseParser.DamageTypes(h.Envelope.Fields, "immune").Contains(immune)))
            .ToList();
        var rows = matched.Take(cap).Select(h => ToRow(h.Envelope)).ToList();
        return new EntitySetResult(matched.Count, rows.Count, rows);
    }

    private static EntityFilters BuildFilters(EntitySearchQuery q) => new(
        Type: q.Type, SourceBook: q.SourceBook, Edition: q.Edition,
        Keyword: q.Keyword,
        CrNumericLte: q.CrNumericLte, CrNumericGte: q.CrNumericGte,
        SpellLevel: q.SpellLevel, DamageType: q.DamageType,
        Srd: q.Srd, Srd52: q.Srd52, BasicRules2024: q.BasicRules2024, Name: q.Name);

    // Best-effort discriminators pulled from the entity's fields (present per type: cr/level/damageType).
    private static EntitySetRow ToRow(EntityEnvelope e)
    {
        string? cr = null;
        int? level = null;
        string? dmg = null;
        if (e.Fields.ValueKind == JsonValueKind.Object)
        {
            if (e.Fields.TryGetProperty("cr", out var crEl))
                cr = crEl.ValueKind == JsonValueKind.String ? crEl.GetString() : crEl.ToString();
            if (e.Fields.TryGetProperty("level", out var lvlEl)
                && lvlEl.ValueKind == JsonValueKind.Number && lvlEl.TryGetInt32(out var lv))
                level = lv;
            if (EntityTags.DamageTypes(e.Type, e.Fields) is { Count: > 0 } damage)
                dmg = string.Join(", ", damage);
        }
        return new EntitySetRow(e.Id, e.Type, e.Name, e.SourceBook, e.Page, cr, level, dmg);
    }

    public async Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery q, CancellationToken ct)
    {
        var hits = await ExecuteAsync(q, ct);
        return hits.Select(x => x.Hit).Select(h => new EntityDiagnosticResult(
            h.Envelope.Id, h.Envelope.Type, h.Envelope.Name,
            h.Envelope.SourceBook, h.Envelope.Edition, h.Envelope.Page,
            h.Envelope.SettingTags, h.PointId, h.Envelope.Fields, h.Score,
            Authority: h.Envelope.Authority
        )).ToList();
    }

    private async Task<IReadOnlyList<RankedHit>> ExecuteAsync(EntitySearchQuery q, CancellationToken ct)
    {
        var topK = Math.Min(q.TopK <= 0 ? 10 : q.TopK, _retrieval.MaxTopK);
        var vectors = await embeddings.EmbedAsync(new[] { q.QueryText }, ct);
        var vector = vectors[0];
        var filters = BuildFilters(q);

        bool shouldRerank = _rerankerOpts.Enabled && _rerankerOpts.RerankEntities;
        var poolSize = shouldRerank ? Math.Min(_rerankerOpts.CandidatePoolSize, _retrieval.MaxTopK) : topK;
        var pool = (IReadOnlyList<EntitySearchHit>)await store.SearchAsync(vector, filters, poolSize, ct);
        // The model's type is a guess ("Devour Intellect" as a Spell): other types join the pool, and stay
        // only when the query names them or one of their features.
        HashSet<string>? ofType = null;
        if (filters.Type is not null)
        {
            ofType = pool.Select(h => h.Envelope.Id).ToHashSet(StringComparer.Ordinal);
            var anyType = await store.SearchAsync(vector, filters with { Type = null }, poolSize, ct);
            pool = [.. pool, .. anyType.Where(h => !ofType.Contains(h.Envelope.Id))];
        }
        // What the query names joins the pool even when the vectors missed it ("Flurry of Blows" -> the monk).
        // Only names and headings: a question's plain words ("what does", "one day") are printed inside capitalised
        // runs all over the books ("What Quirk Does It Have?"), and a mere mention sorted above every scored hit pushed
        // the Travel Pace rule out of a fast-travel answer.
        var named = nameIndex is null ? []
            : await nameIndex.FindAsync(q.QueryText, filters.SourceBook, ct, mentions: false);
        var namedRank = named.ToDictionary(n => n.Id, n => n.NameLength, StringComparer.Ordinal);
        var missing = named.Select(n => n.Id).Where(id => pool.All(h => h.Envelope.Id != id)).ToList();
        if (missing.Count > 0)
        {
            var found = await store.GetByIdsAsync(missing, ct);
            pool = [.. pool, .. missing.Where(found.ContainsKey).Select(id => new EntitySearchHit(found[id], 0f, id))];
        }
        // Another type stays only when the query names it. Dropped before the ranking, which is the slow step.
        var candidates = pool
            .Select(h =>
            {
                // The entity's own name outranks one of its features ("Devour Intellect" names the Intellect Devourer).
                var rank = IsNamedIn(q.QueryText, h.Envelope) ? 1000 + h.Envelope.Name.Length
                    : NamedFeatureLength(q.QueryText, h.Envelope);
                return (Hit: h, NameRank: Math.Max(rank, namedRank.GetValueOrDefault(h.Envelope.Id)));
            })
            .Where(c => ofType is null || c.NameRank > 0 || ofType.Contains(c.Hit.Envelope.Id))
            .ToList();

        // Every candidate is ranked: a named entity may stand below topK.
        var ranked = shouldRerank
            ? await rerankingService.RerankByPieceAsync(
                q.QueryText, candidates, c => c.Hit.Envelope.CanonicalText, candidates.Count, ct)
            : candidates.Select(c => (Candidate: c, Best: EntityTextPieces.Split(c.Hit.Envelope.CanonicalText)[0])).ToList();

        return ranked
            .Select(r => new RankedHit(r.Candidate.Hit, r.Best, r.Candidate.NameRank > 0, r.Candidate.NameRank, vector))
            .OrderByDescending(r => r.NameRank)
            // On a tie the asked type wins: "banshee" as a Monster is the stat block, not the Banshee lore.
            .ThenByDescending(r => ofType is not null && ofType.Contains(r.Hit.Envelope.Id))
            .Take(topK)
            .ToList();
    }

    private sealed record RankedHit(EntitySearchHit Hit, TextPiece Best, bool Named, int NameRank, float[] Question);

    // A feature line of a stat block or class, as printed ("Devour Intellect. The intellect devourer targets…") or
    // as stored for search, indented with a colon ("  Devour Intellect: The…"). Stat lines ("Saving Throws: …")
    // are not indented, so they are not features.
    [GeneratedRegex(
        @"^(?:(?<f>[A-Z][\p{L}'’-]*(?: [\p{L}'’-]+){1,4})(?: \([^)\n]*\))?\. " +
        @"|[ ]{2,}(?<f>[A-Z][\p{L}'’-]*(?: [\p{L}'’-]+){1,4})(?: \([^)\n]*\))?: )",
        RegexOptions.Multiline)]
    private static partial Regex FeatureLine();

    /// <summary>The length of the longest feature of at least two words that the query names, else 0.</summary>
    private static int NamedFeatureLength(string query, EntityEnvelope entity) =>
        NamedFeature(query, entity)?.Length ?? 0;

    /// <summary>Where the longest feature the query names starts in the entity's text, else null.</summary>
    private static int? NamedFeatureStart(string query, EntityEnvelope entity) =>
        NamedFeature(query, entity)?.Index;

    private static Group? NamedFeature(string query, EntityEnvelope entity)
    {
        if (entity.Type is EntityType.Rule or EntityType.Lore) return null;
        var text = query.Replace('’', '\'');
        return FeatureLine().Matches(entity.CanonicalText)
            .Select(m => m.Groups["f"])
            .Where(f => Regex.IsMatch(text, $@"(?<!\w){Regex.Escape(f.Value.Replace('’', '\''))}(?!\w)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
            .MaxBy(f => f.Length);
    }

    /// <summary>
    /// Whether the query names the entity, as whole words. Questions hold words that are also names of rules and lore
    /// sections ("attack", "hit points"): those count only when the query is nothing else.
    /// </summary>
    private static bool IsNamedIn(string query, EntityEnvelope entity)
    {
        var name = entity.Name.Trim().Replace('’', '\'');
        if (name.Length == 0) return false;
        var text = query.Trim().Replace('’', '\'');
        if (text.Equals(name, StringComparison.OrdinalIgnoreCase)) return true;
        return entity.Type is not (EntityType.Rule or EntityType.Lore)
            && Regex.IsMatch(text, $@"(?<!\w){Regex.Escape(name)}(?:'?s|es)?(?!\w)",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    }

    private static string Truncate(string s, int max) =>
        s.Length <= max ? s : s.Substring(0, max) + "…";
}