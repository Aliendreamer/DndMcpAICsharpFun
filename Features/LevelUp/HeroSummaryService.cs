using System.Text.Json;
using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.PopularBuilds;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>A hero at a glance: headline facts, what it is good and bad at, and the popular build it matches.</summary>
public sealed record HeroSummary(
    IReadOnlyList<string> Facts,
    IReadOnlyList<string> Strengths,
    IReadOnlyList<string> WeakSpots,
    PopularBuild? MatchingBuild);

/// <summary>Works the summary out of the sheet alone (its features, classes, proficiencies and slots); no model is
/// involved.</summary>
public sealed class HeroSummaryService(PopularBuildRepository builds, IClassDataSource classes)
{
    // "simple" and "martial" count: both categories include ranged weapons (shortbow, light crossbow, longbow...).
    private static readonly string[] RangedWeaponWords = ["simple", "martial", "bow", "crossbow", "sling", "dart", "blowgun", "net"];

    public async Task<HeroSummary> BuildAsync(CharacterSheet sheet, DndVersion edition, CancellationToken ct)
    {
        var featureNames = sheet.Features.Select(f => f.Name).ToList();
        var attacks = AttacksPerTurn(featureNames);
        var rogue = LevelOf(sheet, "Rogue");
        // Sneak Attack dice come from the Rogue class's table column; no column, no fact.
        var sneak = rogue > 0
            ? SneakAttack((await classes.GetClassAsync("Rogue", edition, ct))?.Fields.ClassTableGroups, rogue)
            : null;
        var sneakDice = sneak?.Count ?? 0;
        var hasAura = featureNames.Any(n => n.StartsWith("Aura of", StringComparison.OrdinalIgnoreCase));
        var hasProtection = featureNames.Any(n => n.StartsWith("Aura of Protection", StringComparison.OrdinalIgnoreCase));
        var highestSlot = HighestSlot(sheet.SpellSlots);
        var pact = MulticlassSpellcasting.WarlockPact(sheet.Classes);
        var conMod = CharacterSheet.Modifier(sheet.Constitution);

        var facts = new List<string> { $"Attacks per turn: {attacks}" };
        if (sneak is not null) facts.Add($"Sneak Attack: {sneak.Text}");
        if (hasProtection)
        {
            var bonus = Math.Max(1, CharacterSheet.Modifier(sheet.Charisma));
            facts.Add($"Aura of Protection: +{bonus} to saving throws for nearby allies");
        }
        if (highestSlot > 0 && sheet.SpellSlots[highestSlot - 1] > 0)
            facts.Add($"Top spell slots: {sheet.SpellSlots[highestSlot - 1]} at level {highestSlot}");
        if (pact is not null)
            facts.Add($"Pact Magic: {pact.SlotCount} slot{(pact.SlotCount == 1 ? "" : "s")} at level {pact.SlotLevel}");
        if (sheet.SpellSaveDC > 0) facts.Add($"Spell save DC: {sheet.SpellSaveDC}");
        facts.Add($"Max hit points: {sheet.MaxHitPoints}");
        facts.Add($"Proficiency bonus: +{sheet.ProficiencyBonus}");

        var strengths = new List<string>();
        var weak = new List<string>();
        if (attacks >= 2 && sheet.ArmorProficiencies.Any(a => a.Contains("heavy", StringComparison.OrdinalIgnoreCase)))
            strengths.Add("Front-line fighter: heavy armour and several attacks a turn");
        if (hasAura) strengths.Add("Protects allies nearby: an aura helps everyone close to the hero");
        if (highestSlot >= 5) strengths.Add("Strong spellcaster: spell slots of level 5 or higher");
        if (sneakDice >= 5) strengths.Add("Big single hits: Sneak Attack of 5 dice or more");
        if (IsSkillExpert(sheet, featureNames)) strengths.Add("Skill expert: trained in many skills");

        if (conMod <= 0) weak.Add("Fragile: low Constitution means fewer hit points");
        if (sheet.ArmorProficiencies.Count == 0) weak.Add("Needs protection: no armour training");
        var hasSpells = sheet.SpellsKnown.Count > 0 || sheet.SpellSlots.Any(s => s > 0);
        var hasRanged = sheet.WeaponProficiencies.Any(w => RangedWeaponWords.Any(r => w.Contains(r, StringComparison.OrdinalIgnoreCase)));
        // Without prose parsing the spells themselves can't be told apart, so any spell counts as a ranged option.
        if (!hasSpells && !hasRanged) weak.Add("Few ranged options: no spells and no ranged weapon training");

        var match = await FindBuildAsync(sheet, edition, ct);
        return new HeroSummary(facts, strengths, weak, match);
    }

    /// <summary>The companion chat link prefill for a hero snapshot.</summary>
    public static string AskPrompt(long snapshotId, string heroName) =>
        $"Write a play guide for hero snapshot {snapshotId} ({heroName}): how to play it each round, its strengths and its weak spots.";

    private async Task<PopularBuild?> FindBuildAsync(CharacterSheet sheet, DndVersion edition, CancellationToken ct)
    {
        var heroClasses = sheet.Classes.Select(c => c.Class).Where(c => c.Length > 0)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (heroClasses.Count == 0) return null;
        var editionText = edition == DndVersion.Edition2024 ? "2024" : "2014";
        var subclasses = sheet.Classes.Select(c => c.Subclass).Where(s => s.Length > 0).ToList();

        var candidates = (await builds.ListAsync(ct))
            .Where(b => b.Edition == editionText
                && b.Classes.ToHashSet(StringComparer.OrdinalIgnoreCase).SetEquals(heroClasses))
            .ToList();
        if (candidates.Count == 0) return null;

        int Score(PopularBuild b)
        {
            var text = string.Join('\n', [b.Summary, b.HowItWorks, .. b.Progression.Select(p => p.Gains)]);
            return subclasses.Count(s => text.Contains(s, StringComparison.OrdinalIgnoreCase));
        }
        return candidates.OrderByDescending(Score).ThenBy(b => b.Name, StringComparer.OrdinalIgnoreCase).First();
    }

    private static int AttacksPerTurn(IEnumerable<string> featureNames)
    {
        var attacks = 1;
        foreach (var raw in featureNames)
        {
            var n = raw.Trim();
            if (n.Contains("Three Extra Attacks", StringComparison.OrdinalIgnoreCase)
                || n.Equals("Extra Attack (3)", StringComparison.OrdinalIgnoreCase)) attacks = Math.Max(attacks, 4);
            else if (n.Contains("Two Extra Attacks", StringComparison.OrdinalIgnoreCase)
                || n.Equals("Extra Attack (2)", StringComparison.OrdinalIgnoreCase)) attacks = Math.Max(attacks, 3);
            else if (n.Equals("Extra Attack", StringComparison.OrdinalIgnoreCase)) attacks = Math.Max(attacks, 2);
        }
        return attacks;
    }

    private static bool IsSkillExpert(CharacterSheet sheet, List<string> featureNames) =>
        sheet.SkillProficiencies.Count > 6
        || (sheet.SkillProficiencies.Count >= 4 && featureNames.Any(n => n.StartsWith("Expertise", StringComparison.OrdinalIgnoreCase)));

    private sealed record Dice(int Count, string Text);

    /// <summary>The Sneak Attack dice at a Rogue level, read from the class table column labelled "Sneak Attack"
    /// (cells are {"type":"dice","toRoll":[{"number":3,"faces":6}]} or a "{@dice 3d6}" string); null when absent.</summary>
    private static Dice? SneakAttack(JsonElement? groups, int rogueLevel)
    {
        if (groups is not { ValueKind: JsonValueKind.Array } arr) return null;
        foreach (var group in arr.EnumerateArray())
        {
            if (group.ValueKind != JsonValueKind.Object
                || !group.TryGetProperty("colLabels", out var labels) || labels.ValueKind != JsonValueKind.Array
                || !group.TryGetProperty("rows", out var rows) || rows.ValueKind != JsonValueKind.Array) continue;
            var index = labels.EnumerateArray().ToList().FindIndex(l =>
                l.ValueKind == JsonValueKind.String && l.GetString()!.Contains("Sneak Attack", StringComparison.OrdinalIgnoreCase));
            if (index < 0) continue;
            var row = rows.EnumerateArray().ElementAtOrDefault(Math.Min(rogueLevel, rows.GetArrayLength()) - 1);
            if (row.ValueKind != JsonValueKind.Array || row.GetArrayLength() <= index) return null;
            return ReadDice(row[index]);
        }
        return null;
    }

    private static Dice? ReadDice(JsonElement cell)
    {
        if (cell.ValueKind == JsonValueKind.Object && cell.TryGetProperty("toRoll", out var roll) && roll.ValueKind == JsonValueKind.Array)
        {
            var parts = roll.EnumerateArray()
                .Where(r => r.TryGetProperty("number", out _) && r.TryGetProperty("faces", out _))
                .Select(r => (N: r.GetProperty("number").GetInt32(), F: r.GetProperty("faces").GetInt32())).ToList();
            return parts.Count == 0 ? null : new Dice(parts.Sum(p => p.N), string.Join(" + ", parts.Select(p => $"{p.N}d{p.F}")));
        }
        if (cell.ValueKind == JsonValueKind.String)
        {
            var m = Regex.Match(cell.GetString()!, @"(\d+)d(\d+)");
            if (m.Success) return new Dice(int.Parse(m.Groups[1].Value), m.Value);
        }
        return null;
    }

    private static int HighestSlot(int[] slots)
    {
        for (var i = slots.Length - 1; i >= 0; i--)
            if (slots[i] > 0) return i + 1;
        return 0;
    }

    private static int LevelOf(CharacterSheet sheet, string className) =>
        sheet.Classes.Where(c => c.Class.Equals(className, StringComparison.OrdinalIgnoreCase)).Sum(c => c.Level);
}
