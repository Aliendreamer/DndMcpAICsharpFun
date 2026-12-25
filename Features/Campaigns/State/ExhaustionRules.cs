using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Dice;

namespace DndMcpAICsharpFun.Features.Campaigns.State;

/// <summary>What exhaustion does to a d20 roll: 2014 gives <paramref name="Disadvantage"/>, 2024 takes
/// <paramref name="Penalty"/> (a positive number) off the total.</summary>
public sealed record ExhaustionOnRoll(int Level, bool Disadvantage, int Penalty);

/// <summary>
/// What a level of exhaustion does, from the condition's text in both editions. Worked out when asked, never stored:
/// the sheet keeps its own values. Level 6 is death, which is the DM's to play.
/// </summary>
public static class ExhaustionRules
{
    public static int MaxHp(DndVersion edition, int level, int sheetMax)
    {
        var max = Math.Max(0, sheetMax);
        return HalvesMaxHp(edition, level) ? Half(max) : max;
    }

    /// <summary>Rounded down.</summary>
    public static int Half(int max) => max / 2;

    public static bool HalvesMaxHp(DndVersion edition, int level) =>
        edition == DndVersion.Edition2014 && level >= 4;

    /// <summary>Rounded down, never below 0.</summary>
    public static int Speed(DndVersion edition, int level, int speed)
    {
        var left = edition == DndVersion.Edition2024 ? speed - 5 * Math.Max(0, level)
            : level >= 5 ? 0
            : level >= 2 ? speed / 2
            : speed;
        return Math.Max(0, left);
    }

    /// <summary>Null when it does nothing to such a roll. Initiative is an ability check.</summary>
    public static ExhaustionOnRoll? ForRoll(DndVersion edition, int level, RollPurposeKind kind)
    {
        var check = kind is RollPurposeKind.Skill or RollPurposeKind.Ability or RollPurposeKind.Initiative;
        var attackOrSave = kind is RollPurposeKind.Save or RollPurposeKind.DeathSave
            or RollPurposeKind.SpellAttack or RollPurposeKind.WeaponAttack;
        if (level <= 0 || !(check || attackOrSave)) return null;
        if (edition == DndVersion.Edition2024) return new ExhaustionOnRoll(level, false, 2 * level);
        return check || level >= 3 ? new ExhaustionOnRoll(level, true, 0) : null;
    }

    public static string Note(int level) => $"Exhaustion {level}";

    /// <summary>How a roll names what exhaustion did: "Exhaustion 2: -4", or disadvantage when nothing was taken off.</summary>
    public static string RollText(int level, int penalty, bool cancelsAdvantage)
    {
        var what = penalty > 0 ? $"-{penalty}" : cancelsAdvantage ? "cancels advantage" : "disadvantage";
        return $"{Note(level)}: {what}";
    }
}