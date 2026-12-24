using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.State;

namespace DndMcpAICsharpFun.Features.Campaigns;

public static class HeroSummary
{
    public const string NoClass = "No class yet";

    /// <summary>The hit point maximum a hero card shows: the sheet's, as the hero's exhaustion leaves it.</summary>
    public static int MaxHp(Hero hero, DndVersion edition) => ExhaustionRules.MaxHp(
        edition, hero.State?.Exhaustion ?? 0, hero.LatestSnapshot?.Sheet.MaxHitPoints ?? 0);

    /// <summary>The current hit points a hero card shows: what the state says, at most that maximum.</summary>
    public static int CurrentHp(Hero hero, DndVersion edition) =>
        Math.Max(0, Math.Min(hero.State?.CurrentHp ?? 0, MaxHp(hero, edition)));

    public static string ClassLine(CharacterSheet? sheet)
    {
        if (sheet is null || sheet.Classes.Count == 0)
            return NoClass;

        return string.Join(" / ", sheet.Classes.Select(c =>
            string.IsNullOrWhiteSpace(c.Subclass)
                ? $"{c.Class} {c.Level}"
                : $"{c.Class} {c.Level} ({c.Subclass})"));
    }
}