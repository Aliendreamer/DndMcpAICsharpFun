using DndMcpAICsharpFun.Features.Combat;

namespace DndMcpAICsharpFun.Domain;

/// <summary>
/// What a hero has used up, kept apart from the versions of its sheet: the sheet says how much there is, this says how
/// much is used. One row per hero.
/// </summary>
public sealed class HeroState
{
    public const int SlotLevels = 9;

    public long HeroId { get; set; }
    public int CurrentHp { get; set; }
    public int TempHp { get; set; }

    /// <summary>Used spell slots of levels 1 to 9, Pact Magic not included.</summary>
    public int[] UsedSlots { get; set; } = new int[SlotLevels];

    public int UsedPactSlots { get; set; }

    /// <summary>Spent Hit Dice: die size to number spent.</summary>
    public Dictionary<int, int> SpentHitDice { get; set; } = [];

    public int Exhaustion { get; set; }

    /// <summary>The marked conditions, without what they bring and never Exhaustion, which is a level of its own.</summary>
    public List<Condition> Conditions { get; set; } = [];

    /// <summary>Used counters of the books, by their key; one that is full has no entry.</summary>
    public Dictionary<string, FeatureSpent> UsedFeatures { get; set; } = [];

    public List<OwnCounter> OwnCounters { get; set; } = [];

    public Coins Coins { get; set; } = new();

    /// <summary>Used charges of magic items. A database trigger keeps it in step with the sheet's equipment.</summary>
    public List<ItemChargeState> ItemCharges { get; set; } = [];

    /// <summary>Bonuses a Bastion gave the hero.</summary>
    public List<Boon> Boons { get; set; } = [];

    /// <summary>The open short rest; null when there is none.</summary>
    public OpenShortRest? ShortRest { get; set; }

    public DateTime? LastLongRestAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}