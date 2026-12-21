using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.Encounters;      // MonsterCr
using DndMcpAICsharpFun.Features.Lore;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

namespace DndMcpAICsharpFun.Features.Npc;

/// <summary>
/// Grounds an NPC to a real corpus stat block: the caller (chat LLM) picks the archetype fitting a
/// concept, this validates it exists as a Monster entity by exact name and returns its real stats;
/// a miss (or a CR over maxCr) yields the not-in-corpus flag + the archetype menu. Not ownership-gated;
/// does NOT call an LLM — the persona invents the flavour around the returned numbers.
/// </summary>
public sealed class NpcGenerationService(IEntityRetrievalService retrieval, SettingLoreService? lore = null)
{
    /// <summary>Like <see cref="GenerateAsync"/>, plus cited setting passages when a setting or campaign is given.</summary>
    public async Task<GeneratedNpc> GenerateWithSettingAsync(
        long userId, string? setting, long? campaignId,
        string concept, string archetype, double? maxCr, DndVersion edition, CancellationToken ct)
    {
        var npc = await GenerateAsync(concept, archetype, maxCr, edition, ct);
        var passages = await FetchLoreAsync(userId, setting, campaignId,
            $"names, peoples, factions and places for {concept}", ct);
        return passages is null ? npc : npc with { SettingLore = passages };
    }

    /// <summary>Like <see cref="GeneratePartyAsync"/>, plus cited setting passages (fetched once for the party).</summary>
    public async Task<GeneratedNpcParty> GeneratePartyWithSettingAsync(
        long userId, string? setting, long? campaignId, string theme, DndVersion edition, CancellationToken ct)
    {
        var party = await GeneratePartyAsync(theme, edition, ct);
        var passages = await FetchLoreAsync(userId, setting, campaignId,
            $"names, peoples, factions and places for {theme}", ct);
        return passages is null ? party : party with { SettingLore = passages };
    }

    // Same access rule as ask_setting_lore: a campaign the caller can't use falls back to the books alone.
    private async Task<SettingLoreResult?> FetchLoreAsync(
        long userId, string? setting, long? campaignId, string question, CancellationToken ct)
    {
        if (lore is null || (string.IsNullOrWhiteSpace(setting) && campaignId is null))
            return null;
        if (campaignId is not { } id)
            return await lore.AskAsync(setting, question, ct);
        try
        {
            return await lore.AskForUserAsync(userId, id, question, version: null, ct);
        }
        catch (UnauthorizedAccessException)
        {
            return await lore.AskAsync(setting, question, ct);
        }
    }

    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    /// <summary>The edition's Monster Manual book key (mm14 "MM", mm24 "XMM"): an exact-name match
    /// can only come from that book, never from a supplement that reuses a name.</summary>
    internal static string MonsterManualKey(DndVersion edition) =>
        edition == DndVersion.Edition2024 ? "XMM" : "MM";

    public async Task<GeneratedNpc> GenerateAsync(
        string concept, string archetype, double? maxCr, DndVersion edition, CancellationToken ct)
    {
        archetype = NpcArchetypes.Normalize(archetype, edition);
        var hits = await retrieval.SearchDiagnosticAsync(
            new EntitySearchQuery(
                QueryText: archetype, Type: EntityType.Monster, SourceBook: MonsterManualKey(edition), Edition: edition.ToString(),
                BookType: null, SettingTag: null, Keyword: null, CrNumericLte: null, CrNumericGte: null,
                SpellLevel: null, DamageType: null, TopK: 5),
            ct);

        var hit = hits.FirstOrDefault(
            r => string.Equals(r.Name, archetype, StringComparison.OrdinalIgnoreCase));

        // Not found, or the resolved CR exceeds the caller's cap → suggest the roster.
        if (hit is null
            || (maxCr is { } cap && MonsterCr.TryRead(hit.Fields, out var hitCr) && hitCr > cap))
        {
            return new GeneratedNpc(concept, archetype, StatBlock: null,
                ArchetypeInCorpus: false, AvailableArchetypes: NpcArchetypes.For(edition));
        }

        // Fetch the full envelope for the rendered stat-block text.
        var full = await retrieval.GetByIdAsync(hit.Id, ct);
        var canonicalText = full?.Envelope.CanonicalText ?? string.Empty;
        var fields = full?.Envelope.Fields ?? hit.Fields;

        double? cr = MonsterCr.TryRead(hit.Fields, out var crVal) ? crVal : null;
        MonsterFields? mf = TryDeserialize(fields);

        var block = new NpcStatBlock(
            hit.Name, hit.SourceBook, cr, mf?.Hp?.Average,
            mf?.Str, mf?.Dex, mf?.Con, mf?.Int, mf?.Wis, mf?.Cha, canonicalText);

        return new GeneratedNpc(concept, archetype, block,
            ArchetypeInCorpus: true, AvailableArchetypes: []);
    }


    public async Task<GeneratedNpcParty> GeneratePartyAsync(string theme, DndVersion edition, CancellationToken ct)
    {
        var (templateName, roster) = NpcPartyTemplates.Resolve(theme, edition);
        var members = new List<NpcPartyMember>(roster.Count);
        foreach (var (role, archetype) in roster)
        {
            var npc = await GenerateAsync(concept: role, archetype: archetype, maxCr: null, edition, ct);
            members.Add(new NpcPartyMember(role, npc));
        }
        return new GeneratedNpcParty(theme, templateName, members);
    }

    private static MonsterFields? TryDeserialize(JsonElement fields)
    {
        try { return fields.Deserialize<MonsterFields>(JsonOpts); }
        catch (JsonException) { return null; } // structured fields are a convenience; CanonicalText is the base
    }
}