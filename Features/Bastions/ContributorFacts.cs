using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Bastions;

/// <summary>What one contributor (a linked hero, or the fun-mode ticks) brings to a Bastion.
/// <c>Foci</c> holds arcane, holy, druid, tool or any.</summary>
public sealed record ContributorFacts(
    long? HeroId, string Label, int Level, IReadOnlySet<string> Foci, bool Expertise, bool FightingStyle)
{
    private static readonly Dictionary<string, string> ClassFocus = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Sorcerer"] = "arcane", ["Warlock"] = "arcane", ["Wizard"] = "arcane",
        ["Cleric"] = "holy", ["Paladin"] = "holy",
        ["Druid"] = "druid", ["Ranger"] = "druid",
        ["Artificer"] = "tool",
    };

    /// <summary>Facts worked out from a hero's sheet: level, focus from class, expertise and fighting-style features.</summary>
    public static ContributorFacts FromSheet(long heroId, string name, CharacterSheet sheet)
    {
        var foci = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var c in sheet.Classes)
        {
            if (ClassFocus.TryGetValue(c.Class, out var focus))
                foci.Add(focus);
        }

        var expertise = sheet.Features.Any(f => f.Name.StartsWith("Expertise", StringComparison.OrdinalIgnoreCase));
        var style = sheet.Features.Any(f =>
            f.Name.StartsWith("Fighting Style", StringComparison.OrdinalIgnoreCase)
            || f.Name.Equals("Unarmored Defense", StringComparison.OrdinalIgnoreCase));
        return new ContributorFacts(heroId, name, sheet.Level, foci, expertise, style);
    }

    /// <summary>Facts of the "for fun" mode: a level and ticked prerequisites. The Any tick satisfies every focus.</summary>
    public static ContributorFacts FromTicks(int level, FocusTicks ticks)
    {
        var foci = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (ticks.Arcane) foci.Add("arcane");
        if (ticks.Holy) foci.Add("holy");
        if (ticks.Druid) foci.Add("druid");
        if (ticks.Tool) foci.Add("tool");
        if (ticks.Any) foci.Add("any");
        return new ContributorFacts(null, "Bastion", level, foci, ticks.Expertise, ticks.FightingStyle);
    }
}
