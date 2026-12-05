using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Resolution;

/// <summary>
/// Deterministic multiclass rules for ANY class combination (caster or not): the ability-score
/// prerequisites to take a class as a multiclass, and the reduced proficiency subset it grants
/// (PHB "Multiclassing" — Proficiencies). No spellcasting is involved here.
/// </summary>
public static class MulticlassRules
{
    public sealed record PrereqResult(bool Allowed, string Reason);

    // Which ability scores (>=13) a class demands to multiclass into it. A class with alternatives
    // (Fighter: STR or DEX) is a list of any-of groups; each group is a set of all-of requirements.
    private static readonly Dictionary<string, (string Ability, Func<CharacterSheet, int> Score)[][]> Prereqs =
        new(StringComparer.OrdinalIgnoreCase)
        {
            // 2014 PHB p.163.
            ["Barbarian"] = [[("Strength", s => s.Strength)]],
            ["Bard"] = [[("Charisma", s => s.Charisma)]],
            ["Cleric"] = [[("Wisdom", s => s.Wisdom)]],
            ["Druid"] = [[("Wisdom", s => s.Wisdom)]],
            ["Fighter"] = [[("Strength", s => s.Strength)], [("Dexterity", s => s.Dexterity)]],
            ["Monk"] = [[("Dexterity", s => s.Dexterity), ("Wisdom", s => s.Wisdom)]],
            ["Paladin"] = [[("Strength", s => s.Strength), ("Charisma", s => s.Charisma)]],
            ["Ranger"] = [[("Dexterity", s => s.Dexterity), ("Wisdom", s => s.Wisdom)]],
            ["Rogue"] = [[("Dexterity", s => s.Dexterity)]],
            ["Sorcerer"] = [[("Charisma", s => s.Charisma)]],
            ["Warlock"] = [[("Charisma", s => s.Charisma)]],
            ["Wizard"] = [[("Intelligence", s => s.Intelligence)]],
            ["Artificer"] = [[("Intelligence", s => s.Intelligence)]],
        };

    // Reduced proficiency grants when the class is taken as a multiclass (NOT the full first-class set).
    private static readonly Dictionary<string, string[]> ProficiencySubsets =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["Barbarian"] = ["shields", "simple weapons", "martial weapons"],
            ["Bard"] = ["light armor", "one skill", "one musical instrument"],
            ["Cleric"] = ["light armor", "medium armor", "shields"],
            ["Druid"] = ["light armor", "medium armor", "shields"],
            ["Fighter"] = ["light armor", "medium armor", "shields", "simple weapons", "martial weapons"],
            ["Monk"] = ["simple weapons", "shortswords"],
            ["Paladin"] = ["light armor", "medium armor", "shields", "simple weapons", "martial weapons"],
            ["Ranger"] = ["light armor", "medium armor", "shields", "simple weapons", "martial weapons", "one skill"],
            ["Rogue"] = ["light armor", "one skill", "thieves' tools"],
            ["Sorcerer"] = [],
            ["Warlock"] = ["light armor", "simple weapons"],
            ["Wizard"] = [],
            ["Artificer"] = ["light armor", "medium armor", "shields", "thieves' tools", "tinker's tools"],
        };

    /// <summary>
    /// The 13 supported class names — the single source for the hero-editor class dropdown. Kept identical
    /// to the prerequisite/proficiency map keys (unit-tested), so the UI can never offer a name the rules
    /// engine does not understand.
    /// </summary>
    public static readonly IReadOnlyList<string> KnownClasses =
    [
        "Barbarian", "Bard", "Cleric", "Druid", "Fighter", "Monk", "Paladin",
        "Ranger", "Rogue", "Sorcerer", "Warlock", "Wizard", "Artificer",
    ];

    // 2024 PHB (XPHB). Primary abilities per 5etools/class/class-*.json (XPHB entries, `primaryAbility`):
    // the 2024 rule is "a score of at least 13 in the primary ability of the new class AND of your current
    // classes" (books/canonical/phb24.json, Multiclassing). Ranger is now Dexterity AND Wisdom; no Artificer.
    private static readonly Dictionary<string, (string Ability, Func<CharacterSheet, int> Score)[][]> Prereqs2024 =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["Barbarian"] = [[("Strength", s => s.Strength)]],
            ["Bard"] = [[("Charisma", s => s.Charisma)]],
            ["Cleric"] = [[("Wisdom", s => s.Wisdom)]],
            ["Druid"] = [[("Wisdom", s => s.Wisdom)]],
            ["Fighter"] = [[("Strength", s => s.Strength)], [("Dexterity", s => s.Dexterity)]],
            ["Monk"] = [[("Dexterity", s => s.Dexterity), ("Wisdom", s => s.Wisdom)]],
            ["Paladin"] = [[("Strength", s => s.Strength), ("Charisma", s => s.Charisma)]],
            ["Ranger"] = [[("Dexterity", s => s.Dexterity), ("Wisdom", s => s.Wisdom)]],
            ["Rogue"] = [[("Dexterity", s => s.Dexterity)]],
            ["Sorcerer"] = [[("Charisma", s => s.Charisma)]],
            ["Warlock"] = [[("Charisma", s => s.Charisma)]],
            ["Wizard"] = [[("Intelligence", s => s.Intelligence)]],
        };

    // 2024 "As a Multiclass Character" traits, from 5etools XPHB `multiclassing.proficienciesGained`
    // (confirmed against the phb24 class pages). Druid loses medium armor; Barbarian gains martial weapons only.
    private static readonly Dictionary<string, string[]> ProficiencySubsets2024 =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["Barbarian"] = ["shields", "martial weapons"],
            ["Bard"] = ["light armor", "one skill", "one musical instrument"],
            ["Cleric"] = ["light armor", "medium armor", "shields"],
            ["Druid"] = ["light armor", "shields"],
            ["Fighter"] = ["light armor", "medium armor", "shields", "martial weapons"],
            ["Monk"] = [],
            ["Paladin"] = ["light armor", "medium armor", "shields", "martial weapons"],
            ["Ranger"] = ["light armor", "medium armor", "shields", "martial weapons", "one skill"],
            ["Rogue"] = ["light armor", "one skill", "thieves' tools"],
            ["Sorcerer"] = [],
            ["Warlock"] = ["light armor"],
            ["Wizard"] = [],
        };

    private static readonly IReadOnlyList<string> KnownClasses2024 =
    [
        "Barbarian", "Bard", "Cleric", "Druid", "Fighter", "Monk", "Paladin",
        "Ranger", "Rogue", "Sorcerer", "Warlock", "Wizard",
    ];

    private static Dictionary<string, (string Ability, Func<CharacterSheet, int> Score)[][]> PrereqsFor(DndVersion edition) =>
        edition == DndVersion.Edition2024 ? Prereqs2024 : Prereqs;

    /// <summary>The supported class names for the edition (2024 has no Artificer).</summary>
    public static IReadOnlyList<string> KnownClassesFor(DndVersion edition) =>
        edition == DndVersion.Edition2024 ? KnownClasses2024 : KnownClasses;

    public static PrereqResult CanMulticlassInto(string @class, CharacterSheet sheet) =>
        CanMulticlassInto(@class, sheet, DndVersion.Edition2014);

    public static PrereqResult CanMulticlassInto(string @class, CharacterSheet sheet, DndVersion edition)
    {
        var table = PrereqsFor(edition);
        if (!table.TryGetValue(@class, out var groups))
            return new PrereqResult(false, edition == DndVersion.Edition2024 && string.Equals(@class, "Artificer", StringComparison.OrdinalIgnoreCase)
                ? "Artificer is not in the 2024 rules."
                : $"Unknown class '{@class}'.");

        // Allowed if ANY group is fully satisfied (each group is an all-of set of ability >= 13).
        var targetOk = groups.Any(group => group.All(req => req.Score(sheet) >= 13));
        if (!targetOk)
            return new PrereqResult(false, $"Requires {Requirement(@class, edition)}.");

        if (edition == DndVersion.Edition2024)
        {
            // 2024 also requires the primary ability of EVERY current class.
            foreach (var current in sheet.Classes.Select(c => c.Class).Distinct(StringComparer.OrdinalIgnoreCase))
            {
                if (!table.TryGetValue(current, out var currentGroups)) continue;
                if (!currentGroups.Any(group => group.All(req => req.Score(sheet) >= 13)))
                    return new PrereqResult(false,
                        $"Requires {Requirement(current, edition)} for your current {current} levels.");
            }
        }

        return new PrereqResult(true, "");
    }

    /// <summary>The prerequisite as the rule prints it ("Dexterity 13 and Wisdom 13", "Strength 13 or Dexterity 13"); null for an unknown class.</summary>
    public static string? Requirement(string @class) => Requirement(@class, DndVersion.Edition2014);

    public static string? Requirement(string @class, DndVersion edition) =>
        PrereqsFor(edition).TryGetValue(@class, out var groups)
            ? string.Join(" or ", groups.Select(g => string.Join(" and ", g.Select(r => $"{r.Ability} 13"))))
            : null;

    public static IReadOnlyList<string> MulticlassProficiencies(string @class) =>
        MulticlassProficiencies(@class, DndVersion.Edition2014);

    public static IReadOnlyList<string> MulticlassProficiencies(string @class, DndVersion edition)
    {
        var subsets = edition == DndVersion.Edition2024 ? ProficiencySubsets2024 : ProficiencySubsets;
        return subsets.TryGetValue(@class, out var p) ? p : [];
    }
}