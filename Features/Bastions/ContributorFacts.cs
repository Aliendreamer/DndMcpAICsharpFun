using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Bastions;

/// <summary>What one contributor (a linked hero, or the fun-mode ticks) brings to a Bastion. <c>AnyFocus</c> is the fun-mode
/// "any focus" tick: it satisfies every focus prerequisite. <c>NotContributing</c> carries the reason a contributor gives
/// no slots (for example a 2014 hero).</summary>
public sealed record ContributorFacts(
    long? HeroId, string Label, int Level, IReadOnlySet<FocusKind> Foci, bool Expertise, bool FightingStyle,
    string? NotContributing = null, bool AnyFocus = false)
{
    private static readonly Dictionary<string, FocusKind> ClassFocus = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Sorcerer"] = FocusKind.Arcane, ["Warlock"] = FocusKind.Arcane, ["Wizard"] = FocusKind.Arcane,
        ["Cleric"] = FocusKind.Holy, ["Paladin"] = FocusKind.Holy,
        ["Druid"] = FocusKind.Druid, ["Ranger"] = FocusKind.Druid,
        ["Artificer"] = FocusKind.Tool,
    };

    /// <summary>The same facts marked as not contributing (no slots, every pick flagged with <paramref name="reason"/>).</summary>
    public ContributorFacts Excluded(string reason) => this with { NotContributing = reason };

    /// <summary>True when the contributor has some focus (a class focus, or the "any focus" tick).</summary>
    public bool HasAnyFocus => Foci.Count > 0 || AnyFocus;

    /// <summary>Facts worked out from a hero's sheet: level, focus from class, expertise and fighting-style features.</summary>
    public static ContributorFacts FromSheet(long heroId, string name, CharacterSheet sheet)
    {
        var foci = new HashSet<FocusKind>();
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
        var foci = new HashSet<FocusKind>();
        if (ticks.Arcane) foci.Add(FocusKind.Arcane);
        if (ticks.Holy) foci.Add(FocusKind.Holy);
        if (ticks.Druid) foci.Add(FocusKind.Druid);
        if (ticks.Tool) foci.Add(FocusKind.Tool);
        return new ContributorFacts(null, "Bastion", level, foci, ticks.Expertise, ticks.FightingStyle, AnyFocus: ticks.Any);
    }
}
