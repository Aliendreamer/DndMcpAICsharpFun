using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Combat;

public enum CombatStatus
{
    Active,
    Ended,
}

/// <summary>
/// A tracked fight for a campaign: the parent aggregate of a set of <see cref="Combatant"/> rows.
/// Campaign- and user-scoped; at most one <see cref="CombatStatus.Active"/> combat per campaign.
/// </summary>
public sealed class Combat
{
    public long Id { get; set; }
    public long CampaignId { get; set; }
    public long UserId { get; set; }
    public string Name { get; set; } = "";
    public DndVersion Edition { get; set; }
    public CombatStatus Status { get; set; }
    public int Round { get; set; } = 1;
    public long? CurrentTurnCombatantId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public bool ShowAllToPlayers { get; set; }
    public bool FirstTurnPassed { get; set; }

    /// <summary>The campaign encounter the fight was started from; null without one, or once it is removed.</summary>
    public long? CampaignEncounterId { get; set; }

    /// <summary>The DM ended the fight with its encounter defeated.</summary>
    public bool Defeated { get; set; }

    /// <summary>What happened in each round (<see cref="FightLineJson"/>); the DM's values, never for players.</summary>
    public string? LinesJson { get; set; }

    /// <summary>The fight was pasted from a story.</summary>
    public bool FromStory { get; set; }
}

/// <summary>An ended fight as a list shows it; its lines are read one fight at a time.</summary>
public sealed record PastFight(long Id, string Name, int Round, DateTime? EndedAt, bool FromStory, bool HasLines);