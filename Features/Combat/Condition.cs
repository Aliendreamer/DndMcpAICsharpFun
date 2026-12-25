namespace DndMcpAICsharpFun.Features.Combat;

/// <summary>
/// The 15 standard D&amp;D conditions. Edition-independent: the 2024 revision changed Exhaustion's
/// mechanics but not the set of conditions, so one enum serves both editions. Marked on a hero or a
/// combatant; what it does is worked out by <c>ConditionRules</c> (Exhaustion by <c>ExhaustionRules</c>).
/// </summary>
public enum Condition
{
    Blinded,
    Charmed,
    Deafened,
    Frightened,
    Grappled,
    Incapacitated,
    Invisible,
    Paralyzed,
    Petrified,
    Poisoned,
    Prone,
    Restrained,
    Stunned,
    Unconscious,
    Exhaustion,
}