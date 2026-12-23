using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Campaigns;

public static class HeroSummary
{
    public const string NoClass = "No class yet";

    /// <summary>The current hit points a hero card shows: what the state says, at most the sheet's maximum.</summary>
    public static int CurrentHp(Hero hero) =>
        Math.Max(0, Math.Min(hero.State?.CurrentHp ?? 0, hero.LatestSnapshot?.Sheet.MaxHitPoints ?? 0));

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