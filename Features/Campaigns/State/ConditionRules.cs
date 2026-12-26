using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Dice;

namespace DndMcpAICsharpFun.Features.Campaigns.State;

/// <summary>The conditions that change a roll, by name. Advantage and disadvantage together cancel; any entry in
/// <paramref name="Fails"/> means the save fails without dice.</summary>
public sealed record ConditionsOnRoll(
    IReadOnlyList<Condition> Advantage, IReadOnlyList<Condition> Disadvantage, IReadOnlyList<Condition> Fails);

/// <summary>
/// What conditions do, from their text in both editions. Worked out when asked, never stored. Exhaustion is
/// <see cref="ExhaustionRules"/>'. What depends on something the app does not know is a reminder and changes nothing.
/// <para>Every method takes the marked conditions and adds the included ones itself; a set already widened by
/// <see cref="With"/> gives the same effects. Only the marked set lets <see cref="ForRoll"/> name the condition a
/// player sees (Unconscious, not the Prone that it brings).</para>
/// </summary>
public static class ConditionRules
{
    /// <summary>The conditions in force: the marked ones, Unconscious at 0 hit points, and what those bring.</summary>
    public static IReadOnlySet<Condition> With(IEnumerable<Condition> marked, bool atZeroHp)
    {
        var on = new SortedSet<Condition>(marked);
        on.Remove(Condition.Exhaustion);
        if (atZeroHp) on.Add(Condition.Unconscious);
        if (on.Contains(Condition.Unconscious)) on.Add(Condition.Prone);
        if (on.Any(BringsIncapacitated)) on.Add(Condition.Incapacitated);
        return on;
    }

    public static ConditionsOnRoll ForRoll(DndVersion edition, IReadOnlySet<Condition> on, RollPurposeKind kind, Ability? save)
    {
        var advantage = new SortedSet<Condition>();
        var disadvantage = new SortedSet<Condition>();
        var fails = new SortedSet<Condition>();

        if (IsAttack(kind))
        {
            if (on.Contains(Condition.Invisible)) advantage.Add(Condition.Invisible);
            disadvantage.UnionWith(Marked(on, Condition.Poisoned, Condition.Blinded, Condition.Restrained));
            if (on.Contains(Condition.Prone)) disadvantage.Add(Condition.Prone);
            else if (on.Contains(Condition.Unconscious)) disadvantage.Add(Condition.Unconscious);
        }
        else if (IsCheck(kind))
        {
            disadvantage.UnionWith(Marked(on, Condition.Poisoned));
            if (kind == RollPurposeKind.Initiative && edition == DndVersion.Edition2024)
            {
                if (on.Contains(Condition.Invisible)) advantage.Add(Condition.Invisible);
                if (on.Contains(Condition.Incapacitated)) disadvantage.Add(Condition.Incapacitated);
                else disadvantage.UnionWith(on.Where(BringsIncapacitated));
            }
        }
        else if (kind == RollPurposeKind.Save && save is Ability.Strength or Ability.Dexterity)
        {
            fails.UnionWith(Marked(on, Condition.Stunned, Condition.Paralyzed, Condition.Petrified, Condition.Unconscious));
            if (save == Ability.Dexterity) disadvantage.UnionWith(Marked(on, Condition.Restrained));
        }

        return new ConditionsOnRoll([.. advantage], [.. disadvantage], [.. fails]);
    }

    /// <summary>Whether any condition can change such a roll, so that asking for a hero's conditions is worth it.</summary>
    public static bool CanChange(RollPurposeKind kind, Ability? save) =>
        IsAttack(kind) || IsCheck(kind)
        || kind == RollPurposeKind.Save && save is Ability.Strength or Ability.Dexterity;

    /// <summary>How a roll names what conditions did: "disadvantage: Poisoned", "fails: Paralyzed", "conditions
    /// unknown"; empty when they did nothing.</summary>
    public static string RollText(
        IReadOnlyList<Condition>? advantage, IReadOnlyList<Condition>? disadvantage, IReadOnlyList<Condition>? fails,
        bool unknown, bool heavyLoad = false, IReadOnlyList<string>? boons = null)
    {
        var parts = new List<string>();
        Add("fails", Names(fails));
        // A Bastion's boon is named beside the conditions that give the same.
        Add("advantage", Names(advantage).Concat(boons ?? []));
        List<string> worse = [.. Names(disadvantage)];
        if (heavyLoad) worse.Add(CarryingRules.HeavyText);
        Add("disadvantage", worse);
        if (unknown) parts.Add("conditions unknown");
        return string.Join(", ", parts);

        static IEnumerable<string> Names(IReadOnlyList<Condition>? conditions) =>
            (conditions ?? []).Select(c => c.ToString());

        void Add(string what, IEnumerable<string> names)
        {
            if (names.Any()) parts.Add($"{what}: {string.Join(" and ", names)}");
        }
    }

    public static int Speed(IReadOnlySet<Condition> on, DndVersion edition, int speed) =>
        SpeedStopper(on, edition) is null ? speed : 0;

    /// <summary>The condition to name beside a speed of 0, or null.</summary>
    public static Condition? SpeedStopper(IReadOnlySet<Condition> on, DndVersion edition)
    {
        foreach (var condition in on.Order())
        {
            var stops = condition is Condition.Grappled or Condition.Restrained or Condition.Paralyzed
                            or Condition.Petrified or Condition.Unconscious
                        || (condition == Condition.Stunned && edition == DndVersion.Edition2014);
            if (stops) return condition;
        }

        return null;
    }

    /// <summary>Rules on the hero's own roll that depend on what the app does not know.</summary>
    public static IReadOnlyList<string> RollReminders(DndVersion edition, IReadOnlySet<Condition> on, RollPurposeKind kind)
    {
        var check = IsCheck(kind);
        var attack = IsAttack(kind);
        var reminders = new List<string>();
        if (check && on.Contains(Condition.Blinded))
            reminders.Add("Blinded: a check that needs sight fails.");
        if (check && on.Contains(Condition.Deafened))
            reminders.Add("Deafened: a check that needs hearing fails.");
        if ((check || attack) && on.Contains(Condition.Frightened))
            reminders.Add("Frightened: disadvantage while the source of the fear is in sight.");
        if (attack && on.Contains(Condition.Charmed))
            reminders.Add("Charmed: can't attack the charmer.");
        if (attack && edition == DndVersion.Edition2024 && on.Contains(Condition.Grappled))
            reminders.Add("Grappled: disadvantage against anyone but the grappler.");
        return reminders;
    }

    /// <summary>What attackers of this creature get.</summary>
    public static IReadOnlyList<string> AgainstReminders(DndVersion edition, IReadOnlySet<Condition> on)
    {
        // Both editions say the same of attacks against a creature; the edition stays in the signature for its callers.
        _ = edition;
        var all = With(on, atZeroHp: false);
        var reminders = new List<string>();
        foreach (var condition in all)
        {
            var text = condition switch
            {
                Condition.Blinded or Condition.Restrained or Condition.Petrified or Condition.Stunned =>
                    "attacks against it have advantage.",
                Condition.Paralyzed or Condition.Unconscious =>
                    "attacks against it have advantage; a hit from within 5 feet is a critical hit.",
                Condition.Invisible => "attacks against it have disadvantage.",
                Condition.Charmed => "the charmer has advantage on social checks against it.",
                Condition.Prone => "attacks within 5 feet have advantage, others disadvantage.",
                _ => null,
            };
            if (text is not null) reminders.Add($"{condition}: {text}");
        }

        return reminders;
    }

    private static IEnumerable<Condition> Marked(IReadOnlySet<Condition> on, params Condition[] which) => which.Where(on.Contains);

    private static bool BringsIncapacitated(Condition condition) =>
        condition is Condition.Paralyzed or Condition.Petrified or Condition.Stunned or Condition.Unconscious;

    private static bool IsAttack(RollPurposeKind kind) =>
        kind is RollPurposeKind.SpellAttack or RollPurposeKind.WeaponAttack;

    /// <summary>Initiative is an ability check.</summary>
    private static bool IsCheck(RollPurposeKind kind) =>
        kind is RollPurposeKind.Skill or RollPurposeKind.Ability or RollPurposeKind.Initiative;
}