using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Campaigns;

public static class HeroSummary
{
    public const string NoClass = "No class yet";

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