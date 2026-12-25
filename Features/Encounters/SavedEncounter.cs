using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Encounters.Treasure;

namespace DndMcpAICsharpFun.Features.Encounters;

/// <summary>
/// One line of a saved encounter: a monster and how many of it. Carries what a fight needs to take the monsters in
/// (challenge rating, XP, initiative, hit points, AC) so adding a saved encounter to a fight never has to look anything up.
/// </summary>
public sealed record EncounterMonster(
    string Id, string Name, int Count, double Cr, int Xp, int InitiativeModifier = 0, int AverageHp = 0, string? HpFormula = null, int? Ac = null)
{
    /// <summary>The flat per-combatant list (a count of 3 is three entries) the assessor and the fight use.</summary>
    public static IReadOnlyList<MonsterRef> Flatten(IEnumerable<EncounterMonster> lines) =>
        lines.SelectMany(l => Enumerable.Repeat(
            new MonsterRef(l.Id, l.Name, l.Cr, l.Xp, l.InitiativeModifier, l.AverageHp, l.HpFormula, l.Ac), l.Count)).ToList();

    /// <summary>The grouped lines of a flat monster list, first appearance first.</summary>
    public static IReadOnlyList<EncounterMonster> From(IReadOnlyList<MonsterRef> monsters) =>
        MonsterGrouping.Group(monsters).Select(g => new EncounterMonster(
            g.Monster.Id, g.Monster.Name, g.Count, g.Monster.Cr, g.Monster.Xp, g.Monster.InitiativeModifier,
            g.Monster.AverageHp, g.Monster.HpFormula, g.Monster.Ac)).ToList();
}

/// <summary>The rating a list shows for a kept encounter.</summary>
public static class ListedRating
{
    /// <summary>
    /// 2024 rows are rated anew from their stored party and XP, so a row saved under the older reading of the budgets
    /// agrees with the builder. A row without a party, and every 2014 row, shows what was stored. Nothing is rewritten.
    /// </summary>
    public static Difficulty Of(
        DndVersion edition, Difficulty stored, IReadOnlyList<int> party, int totalXp, IReadOnlyList<EncounterMonster> monsters) =>
        edition == DndVersion.Edition2024 && party.Count > 0
            ? EncounterMath.Classify(totalXp, party, monsters.Sum(m => m.Count), edition)
            : stored;
}

/// <summary>A user's named encounter. Row-level security: only its owner reads or writes it.</summary>
public sealed class SavedEncounter
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string Name { get; set; } = "";
    public DndVersion Edition { get; set; }
    public List<EncounterMonster> Monsters { get; set; } = [];
    /// <summary>The difficulty the builder was asked for.</summary>
    public Difficulty Target { get; set; }
    /// <summary>The rating of the monsters for the party used, when it was saved.</summary>
    public Difficulty Rated { get; set; }
    public int TotalXp { get; set; }
    public int AdjustedXp { get; set; }
    public string? Environment { get; set; }
    public string? Theme { get; set; }
    /// <summary>The party it was rated for: one level per hero.</summary>
    public List<int> PartyLevels { get; set; } = [];
    /// <summary>The real heroes the party was made of (their total levels are in <see cref="PartyLevels"/>); empty for a quick party.
    /// Loading restores those the reader can still read.</summary>
    public List<long> PartyHeroIds { get; set; } = [];
    /// <summary>What it gives; null when it never had a reward (an empty one means "No reward").</summary>
    public EncounterReward? Reward { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

/// <summary>
/// A copy of an encounter kept in a campaign: editing or deleting the source later never changes it. Visible to the
/// campaign's Owner and Co-DMs only.
/// </summary>
public sealed class CampaignEncounter
{
    public long Id { get; set; }
    public long CampaignId { get; set; }
    /// <summary>The encounter it was copied from; null once that encounter is deleted.</summary>
    public long? SourceEncounterId { get; set; }
    /// <summary>Who added it; null once that account is gone.</summary>
    public long? AddedByUserId { get; set; }
    public string Name { get; set; } = "";
    public DndVersion Edition { get; set; }
    public List<EncounterMonster> Monsters { get; set; } = [];
    public Difficulty Target { get; set; }
    public Difficulty Rated { get; set; }
    public int TotalXp { get; set; }
    public int AdjustedXp { get; set; }
    public string? Environment { get; set; }
    public string? Theme { get; set; }
    public List<int> PartyLevels { get; set; } = [];
    /// <summary>The copy's own reward; see <see cref="SavedEncounter.Reward"/>.</summary>
    public EncounterReward? Reward { get; set; }
    /// <summary>When the reward was given to the party; once set, the reward is neither changed nor given again.</summary>
    public DateTime? RewardGivenAt { get; set; }
    public DateTime AddedAt { get; set; }
}