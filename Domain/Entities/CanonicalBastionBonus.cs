namespace DndMcpAICsharpFun.Domain.Entities;

/// <summary>When a Bastion gives a bonus. <see cref="Stay"/>: for spending the days of a turn in the facility.</summary>
public enum BonusWhen { LongRest, ShortRest, Order, Stay }

public enum BonusEffectKind { Spell, TempHp, Saves, Skill, Slot, Text }

/// <summary>What a bonus does; which values are set depends on <see cref="Kind"/>.</summary>
/// <param name="EveryHero">An order's bonus for each hero who took part, not for one.</param>
public sealed record BonusEffect(
    BonusEffectKind Kind,
    string? Spell = null,
    int? PerLevel = null,
    bool OnlyInBastion = false,
    bool GiversLevel = false,
    int? MaxSlotLevel = null,
    int? Count = null,
    IReadOnlyList<string>? From = null,
    bool EveryHero = false);

/// <summary>One bonus of a facility, as a book file's <c>bastionBonuses</c> says it. Entries with the same facility and
/// option are a choice of one.</summary>
/// <param name="EntityId">The facility's entity.</param>
/// <param name="Option">The option of the order; null when the bonus has none.</param>
/// <param name="OddRollOnly">The server rolls a die, and an even number gives nothing.</param>
/// <param name="BackOnLongRest">A used one stays with 0 uses, so it can't be had again, until a long rest removes it.</param>
/// <param name="Sentences">The book's own sentences that say it.</param>
public sealed record CanonicalBastionBonus(
    string EntityId,
    string Key,
    string Name,
    BonusWhen When,
    string? Option,
    int? Days,
    int? Uses,
    BonusEffect Effect,
    bool OddRollOnly,
    bool BackOnLongRest,
    IReadOnlyList<string> Sentences);