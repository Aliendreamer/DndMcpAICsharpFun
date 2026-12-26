using System.Globalization;

using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Campaigns.Corrections;

/// <summary>What differs between two sheets, one line per changed value. Pure.</summary>
public static class SheetChanges
{
    /// <summary>What a line shows for no value.</summary>
    public const string Nothing = "—";

    public const string ArmorClass = "Armor class";
    public const string ArmorWorn = "Armor worn";
    public const string Shield = "Shield";
    public const string ArmorMagicBonus = "Armor magic bonus";
    public const string Strength = "Strength";
    public const string Dexterity = "Dexterity";
    public const string Constitution = "Constitution";
    public const string Intelligence = "Intelligence";
    public const string Wisdom = "Wisdom";
    public const string Charisma = "Charisma";
    public const string MaxHitPoints = "Maximum hit points";
    public const string Speed = "Speed";
    public const string Initiative = "Initiative";
    public const string SpellSaveDc = "Spell save DC";
    public const string SpellAttack = "Spell attack bonus";
    public const string ItemProficiency = "Item proficiency bonus";

    /// <summary>The properties of <see cref="CharacterSheet"/> that give no line of their own: what the app keeps for
    /// itself or works out from a listed one. A new property is listed or named here (a test insists).</summary>
    public static readonly IReadOnlySet<string> LeftOut = new HashSet<string>
    {
        nameof(CharacterSheet.Unreadable), nameof(CharacterSheet.Filtered),
        // Read from the classes, the level and the equipment.
        nameof(CharacterSheet.Class), nameof(CharacterSheet.Subclass), nameof(CharacterSheet.Level),
        nameof(CharacterSheet.ProficiencyBonus), nameof(CharacterSheet.EquipmentNames),
        // The hit points are the hero's state's, the used slots too; the sheet's copies are not read.
        nameof(CharacterSheet.CurrentHitPoints), nameof(CharacterSheet.UsedSpellSlots),
        // A typed number is listed as the number it makes, not as the difference that keeps it.
        nameof(CharacterSheet.MaxHpAdjustment), nameof(CharacterSheet.ArmorClassAdjustment),
        nameof(CharacterSheet.SpeedAdjustment), nameof(CharacterSheet.InitiativeAdjustment),
        nameof(CharacterSheet.SpellSaveDcAdjustment), nameof(CharacterSheet.SpellAttackAdjustment),
        nameof(CharacterSheet.SpellSlotAdjustment),
        // What the app records about how the hero was made.
        nameof(CharacterSheet.BaseScores), nameof(CharacterSheet.Origin), nameof(CharacterSheet.LevelHistory),
        nameof(CharacterSheet.Baseline), nameof(CharacterSheet.HandEdits), nameof(CharacterSheet.Derived),
    };

    public static IReadOnlyList<string> Between(CharacterSheet before, CharacterSheet after)
    {
        var lines = new List<string>();

        void Text(string label, string? was, string? now)
        {
            var (a, b) = (Shown(was), Shown(now));
            if (a != b) lines.Add($"{label}: {a} → {b}");
        }

        void Number(string label, int was, int now)
        {
            if (was != now) lines.Add(Line(label, was, now));
        }

        void List(string label, IEnumerable<string> was, IEnumerable<string> now)
        {
            var (a, b) = (Names(was), Names(now));
            foreach (var added in Without(b, a)) lines.Add($"{label}: + {added}");
            foreach (var gone in Without(a, b)) lines.Add($"{label}: − {gone}");
        }

        Text("Race", before.Race, after.Race);
        Classes(before, after, lines);
        Text("Background", before.Background, after.Background);
        Text("Alignment", before.Alignment, after.Alignment);
        Number("Experience points", before.ExperiencePoints, after.ExperiencePoints);
        Number(Strength, before.Strength, after.Strength);
        Number(Dexterity, before.Dexterity, after.Dexterity);
        Number(Constitution, before.Constitution, after.Constitution);
        Number(Intelligence, before.Intelligence, after.Intelligence);
        Number(Wisdom, before.Wisdom, after.Wisdom);
        Number(Charisma, before.Charisma, after.Charisma);
        Number(MaxHitPoints, before.MaxHitPoints, after.MaxHitPoints);
        Number(ArmorClass, before.ArmorClass, after.ArmorClass);
        Number(Speed, before.Speed, after.Speed);
        Number(Initiative, before.Initiative, after.Initiative);
        Number(ItemProficiency, before.ItemProficiencyBonus, after.ItemProficiencyBonus);
        Text("Spellcasting ability", before.SpellcastingAbility, after.SpellcastingAbility);
        Number(SpellSaveDc, before.SpellSaveDC, after.SpellSaveDC);
        Number(SpellAttack, before.SpellAttackBonus, after.SpellAttackBonus);
        for (var i = 0; i < 9; i++)
            Number($"Level {i + 1} spell slots",
                before.SpellSlots.ElementAtOrDefault(i), after.SpellSlots.ElementAtOrDefault(i));
        List("Spells", before.SpellsKnown, after.SpellsKnown);
        List("Armor proficiencies", before.ArmorProficiencies, after.ArmorProficiencies);
        List("Weapon proficiencies", before.WeaponProficiencies, after.WeaponProficiencies);
        List("Tool proficiencies", before.ToolProficiencies, after.ToolProficiencies);
        List("Languages", before.Languages, after.Languages);
        List("Skill proficiencies", before.SkillProficiencies, after.SkillProficiencies);
        Features(before, after, lines);
        Equipment(before, after, lines);
        List("Attuned items", before.AttunedItems, after.AttunedItems);
        foreach (var key in before.ResolvedChoices.Keys.Union(after.ResolvedChoices.Keys).Order(StringComparer.Ordinal))
            Text($"Choice {key}", before.ResolvedChoices.GetValueOrDefault(key), after.ResolvedChoices.GetValueOrDefault(key));
        Text(ArmorWorn, before.WornArmor?.ArmorName, after.WornArmor?.ArmorName);
        Text(Shield, Worn(before.WornArmor?.Shield), Worn(after.WornArmor?.Shield));
        Number(ArmorMagicBonus, before.WornArmor?.MagicBonus ?? 0, after.WornArmor?.MagicBonus ?? 0);
        return lines;
    }

    /// <summary>The line of a changed number.</summary>
    public static string Line(string label, int was, int now) => $"{label}: {was} → {now}";

    private static string Worn(bool? shield) => shield == true ? "worn" : "not worn";

    private static string Shown(string? text) => string.IsNullOrWhiteSpace(text) ? Nothing : text.Trim();

    private static List<string> Names(IEnumerable<string>? names) =>
        [.. (names ?? []).Select(n => n?.Trim() ?? "").Where(n => n.Length > 0)];

    // What one list has more of than the other, each as often as it is missing there.
    private static IEnumerable<string> Without(List<string> list, List<string> other)
    {
        var left = other.ToList();
        foreach (var name in list)
        {
            var at = left.FindIndex(l => string.Equals(l, name, StringComparison.OrdinalIgnoreCase));
            if (at < 0) yield return name;
            else left.RemoveAt(at);
        }
    }

    // Each name of both lists, in the order it first appears.
    private static IEnumerable<string> Each(IEnumerable<string> was, IEnumerable<string> now) =>
        was.Concat(now).Distinct(StringComparer.OrdinalIgnoreCase);

    private static bool Same(string a, string b) => string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);

    private static void Classes(CharacterSheet before, CharacterSheet after, List<string> lines)
    {
        foreach (var name in Each(before.Classes.Select(c => c.Class.Trim()), after.Classes.Select(c => c.Class.Trim())))
        {
            var was = before.Classes.Where(c => Same(c.Class, name)).ToList();
            var now = after.Classes.Where(c => Same(c.Class, name)).ToList();
            static string One(ClassLevel c) =>
                string.IsNullOrWhiteSpace(c.Subclass) ? $"{c.Level}" : $"{c.Level} ({c.Subclass.Trim()})";
            var (a, b) = (string.Join(" + ", was.Select(One)), string.Join(" + ", now.Select(One)));
            if (a == b) continue;
            static string Named(string name, ClassLevel c) =>
                string.IsNullOrWhiteSpace(c.Subclass) ? $"{name} {c.Level}" : $"{name} ({c.Subclass.Trim()}) {c.Level}";
            if (was.Count == 0) lines.AddRange(now.Select(c => $"Class: + {Named(name, c)}"));
            else if (now.Count == 0) lines.AddRange(was.Select(c => $"Class: − {Named(name, c)}"));
            else lines.Add($"Class {name}: {a} → {b}");
        }
    }

    private static void Features(CharacterSheet before, CharacterSheet after, List<string> lines)
    {
        foreach (var name in Each(before.Features.Select(f => f.Name.Trim()), after.Features.Select(f => f.Name.Trim())))
        {
            var was = before.Features.Where(f => Same(f.Name, name)).Select(f => f.Description).ToList();
            var now = after.Features.Where(f => Same(f.Name, name)).Select(f => f.Description).ToList();
            var shown = name.Length == 0 ? Nothing : name;
            if (was.Count == 0) lines.Add($"Feature: + {shown}");
            else if (now.Count == 0) lines.Add($"Feature: − {shown}");
            else if (!was.SequenceEqual(now))
                lines.Add($"Feature {shown}: \"{string.Join(" / ", was)}\" → \"{string.Join(" / ", now)}\"");
        }
    }

    // One line per item name: its quantity and marks before and after.
    private static void Equipment(CharacterSheet before, CharacterSheet after, List<string> lines)
    {
        foreach (var name in Each(before.Equipment.Select(l => l.Name.Trim()), after.Equipment.Select(l => l.Name.Trim())))
        {
            var was = before.Equipment.Where(l => Same(l.Name, name)).Select(Described).Order(StringComparer.Ordinal).ToList();
            var now = after.Equipment.Where(l => Same(l.Name, name)).Select(Described).Order(StringComparer.Ordinal).ToList();
            if (was.SequenceEqual(now)) continue;
            var (a, b) = (string.Join("; ", was), string.Join("; ", now));
            if (was.Count == 0) lines.Add(b == "1" ? $"Equipment: + {name}" : $"Equipment: + {name} ({b})");
            else if (now.Count == 0) lines.Add(a == "1" ? $"Equipment: − {name}" : $"Equipment: − {name} ({a})");
            else lines.Add($"Equipment {name}: {a} → {b}");
        }
    }

    private static string Described(EquipmentLine line) =>
        line.Quantity.ToString(CultureInfo.InvariantCulture)
        + (line.Carried ? "" : ", not carried")
        + (line.Weight is { } weight ? $", {weight.ToString("0.##", CultureInfo.InvariantCulture)} lb" : "")
        + (line.Secret ? ", secret" : "");
}
