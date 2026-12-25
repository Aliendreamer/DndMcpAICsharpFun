using System.Globalization;

using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>Short "how is this worked out" texts for the values the level-up engine computes, built from the sheet's own numbers.</summary>
internal static class ValueBreakdown
{
    public const string Generic = "Worked out from the class levels.";

    private static string Signed(int n) => n >= 0 ? $"+{n}" : $"{n}";

    private static readonly string[] AbilityNames = ["Strength", "Dexterity", "Constitution", "Intelligence", "Wisdom", "Charisma"];

    private static int Score(CharacterSheet s, string ability) => ability.ToLowerInvariant() switch
    {
        "strength" or "str" => s.Strength,
        "dexterity" or "dex" => s.Dexterity,
        "constitution" or "con" => s.Constitution,
        "intelligence" or "int" => s.Intelligence,
        "wisdom" or "wis" => s.Wisdom,
        "charisma" or "cha" => s.Charisma,
        _ => -1,
    };

    private static string? FullName(string ability) =>
        AbilityNames.FirstOrDefault(n => n.StartsWith(ability.Trim(), StringComparison.OrdinalIgnoreCase) && ability.Trim().Length >= 3);

    /// <summary>"Save DC 13 = 8 + proficiency 4 + Intelligence +1", plus any hand edit.</summary>
    public static string SaveDc(CharacterSheet s)
    {
        if (Recorded(s, "saveDc") is { } recorded && recorded.StartsWith($"Save DC {s.SpellSaveDC} =", StringComparison.Ordinal)) return recorded;
        return SaveDcText(s, []) ?? Generic;
    }

    /// <summary>"Save DC 15 = 8 + proficiency 4 + Intelligence +1 + Robe of the Archmagi +2", plus any hand edit; null when the
    /// parts do not add up to the sheet's value (only checked when items are given).</summary>
    public static string? SaveDcText(CharacterSheet s, IReadOnlyList<(string Item, int Amount)> items)
    {
        var name = FullName(s.SpellcastingAbility);
        if (name is null) return items.Count == 0 ? Generic : null;
        var mod = CharacterSheet.Modifier(Score(s, name));
        if (items.Count > 0 && 8 + s.ProficiencyBonus + mod + items.Sum(i => i.Amount) + s.SpellSaveDcAdjustment != s.SpellSaveDC) return null;
        var text = $"Save DC {s.SpellSaveDC} = 8 + proficiency {s.ProficiencyBonus} + {name} {Signed(mod)}"
            + string.Concat(items.Select(i => $" + {i.Item} {Signed(i.Amount)}"));
        return s.SpellSaveDcAdjustment == 0 ? text : $"{text}, {Signed(s.SpellSaveDcAdjustment)} hand edit";
    }

    /// <summary>"Attack bonus +5 = proficiency 4 + Intelligence +1", plus any hand edit.</summary>
    public static string SpellAttack(CharacterSheet s)
    {
        if (Recorded(s, "spellAttack") is { } recorded && recorded.StartsWith($"Attack bonus {Signed(s.SpellAttackBonus)} =", StringComparison.Ordinal)) return recorded;
        return SpellAttackText(s, []) ?? Generic;
    }

    /// <summary>"Attack bonus +7 = proficiency 4 + Intelligence +1 + Robe of the Archmagi +2", plus any hand edit; null when the
    /// parts do not add up to the sheet's value (only checked when items are given).</summary>
    public static string? SpellAttackText(CharacterSheet s, IReadOnlyList<(string Item, int Amount)> items)
    {
        var name = FullName(s.SpellcastingAbility);
        if (name is null) return items.Count == 0 ? Generic : null;
        var mod = CharacterSheet.Modifier(Score(s, name));
        if (items.Count > 0 && s.ProficiencyBonus + mod + items.Sum(i => i.Amount) + s.SpellAttackAdjustment != s.SpellAttackBonus) return null;
        var text = $"Attack bonus {Signed(s.SpellAttackBonus)} = proficiency {s.ProficiencyBonus} + {name} {Signed(mod)}"
            + string.Concat(items.Select(i => $" + {i.Item} {Signed(i.Amount)}"));
        return s.SpellAttackAdjustment == 0 ? text : $"{text}, {Signed(s.SpellAttackAdjustment)} hand edit";
    }

    /// <summary>The ability score text with what carried items did to it: "Strength 19 = Gauntlets of Ogre Power (sets 19)", or
    /// the plain text of the score before the items followed by each addition. Null when the parts do not add up.</summary>
    public static string? AbilityTextWithItems(
        string key, int before, int after, string? beforeText, IReadOnlyList<(string Item, int Amount)> adds, (string Item, int Value)? set)
    {
        if (!KeyNames.TryGetValue(key, out var name)) return null;
        var afterAdds = before + adds.Sum(a => a.Amount);
        if (set is { } s && after == s.Value && s.Value > afterAdds) return $"{name} {after} = {s.Item} (sets {s.Value})";
        if (adds.Count == 0 || afterAdds != after || beforeText is null) return null;
        var rest = beforeText[(beforeText.IndexOf(" = ", StringComparison.Ordinal) + 3)..];
        return $"{name} {after} = {rest}{string.Concat(adds.Select(a => $" + {a.Item} {Signed(a.Amount)}"))}";
    }

    /// <summary>"Speed 90 ft = 30 + Unarmored Movement 15 × 2 Boots of Speed", plus any hand edit; null when nothing changed
    /// or the parts do not add up.</summary>
    public static string? SpeedTextWithItems(
        int baseSpeed, int total, IReadOnlyList<MagicItemBonuses> items, int movement = 0, int adjustment = 0)
    {
        var text = baseSpeed.ToString(CultureInfo.InvariantCulture);
        var running = baseSpeed + movement;
        var changed = movement != 0 || adjustment != 0;
        if (movement != 0) text += $" + Unarmored Movement {movement}";
        foreach (var i in items.Where(i => i.WalkSet is not null))
        {
            if (i.WalkSet!.Value <= running) continue;
            running = i.WalkSet.Value;
            text = $"{i.Name} (sets {running})";
            changed = true;
        }
        foreach (var i in items.Where(i => i.WalkAdd != 0))
        {
            running += i.WalkAdd;
            text += $" {(i.WalkAdd > 0 ? "+" : "-")} {i.Name} {Math.Abs(i.WalkAdd)}";
            changed = true;
        }
        foreach (var i in items.Where(i => i.WalkMultiply > 1))
        {
            running *= i.WalkMultiply;
            text += $" × {i.WalkMultiply} {i.Name}";
            changed = true;
        }
        if (adjustment != 0)
        {
            running += adjustment;
            text += $", {Signed(adjustment)} hand edit";
        }
        return changed && running == total ? $"Speed {total} ft = {text}" : null;
    }

    // What was typed over the number the last replay wrote (the value shown against what the app works out); null when
    // nothing was, or the replay recorded no number (a hand-typed hero, or a save from before it did).
    private static (int Worked, int Edit)? HandEdit(int shown, int? derived, int adjustment) =>
        derived - adjustment is { } worked && shown != worked ? (worked, shown - worked) : null;

    /// <summary>The Max HP split into the Constitution part and the rest (hit dice, features such as Tough).</summary>
    public static string MaxHp(CharacterSheet s)
    {
        if (Recorded(s, "maxHp") is { } recorded && recorded.StartsWith($"Max HP {s.MaxHitPoints} =", StringComparison.Ordinal)) return recorded;
        var level = s.Level;
        if (level <= 0) return Generic;
        var conMod = CharacterSheet.Modifier(s.Constitution);
        var conPart = conMod * level;
        var engineTotal = s.MaxHitPoints - s.MaxHpAdjustment;
        var text = $"Max HP {s.MaxHitPoints} = hit dice and features {engineTotal - conPart}, + Constitution {Signed(conMod)} x {level} levels";
        return s.MaxHpAdjustment == 0 ? text : $"{text}, {Signed(s.MaxHpAdjustment)} hand edit";
    }

    /// <summary>An ability score: the base score plus what background, species and level-up choices added.</summary>
    public static string AbilityScore(CharacterSheet s, string ability)
    {
        var name = FullName(ability);
        if (name is null) return Generic;
        var now = Score(s, name);
        if (Recorded(s, ability.Trim().ToUpperInvariant()) is { } recorded && recorded.StartsWith($"{name} {now} =", StringComparison.Ordinal)) return recorded;
        if (s.BaseScores is not { } b) return Generic;
        var baseScore = name switch
        {
            "Strength" => b.Str, "Dexterity" => b.Dex, "Constitution" => b.Con,
            "Intelligence" => b.Int, _ => name == "Wisdom" ? b.Wis : b.Cha,
        };
        return now == baseScore
            ? $"{name} {now} = base score {baseScore}"
            : $"{name} {now} = base {baseScore} {Signed(now - baseScore)} from background, species and level-up choices";
    }

    /// <summary>The spell slots follow the caster levels of the class levels.</summary>
    public static string SpellSlots(CharacterSheet s)
    {
        if (s.Classes.Count == 0) return Generic;
        return $"Spell slots from the spellcasting table at {string.Join(" / ", s.Classes.Select(c => $"{c.Class} {c.Level}"))}.";
    }

    public static string Xp(CharacterSheet s) => $"XP follows the level (level {s.Level}).";

    private static readonly Dictionary<string, string> KeyNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ["STR"] = "Strength", ["DEX"] = "Dexterity", ["CON"] = "Constitution",
        ["INT"] = "Intelligence", ["WIS"] = "Wisdom", ["CHA"] = "Charisma",
    };

    /// <summary>"Strength 18 = base 15 + background +1 + level 4 ASI +2"; null when the parts do not add up to the total
    /// (a score capped at 20, say).</summary>
    public static string? AbilityText(string key, int total, int start, int origin, IReadOnlyList<(int Level, string Source, int Amount)> levelUps)
    {
        if (!KeyNames.TryGetValue(key, out var name)) return null;
        if (start + origin + levelUps.Sum(l => l.Amount) != total) return null;
        var text = $"{name} {total} = base {start}";
        if (origin != 0) text += $" + background and species {Signed(origin)}";
        foreach (var (level, source, amount) in levelUps) text += $" + level {level} {source} {Signed(amount)}";
        return text;
    }

    /// <summary>"Max HP 112 = Fighter d10: 10 at level 1 + 6 x 8 levels, + Constitution +4 x 9 levels, + Tough +2 x 9";
    /// null when the parts do not add up to the total.</summary>
    public static string? MaxHpText(
        int total, int conMod, IReadOnlyList<(string Class, int Faces, bool First, int Gain)> levels, int earlierLevels, int handEdit,
        IReadOnlyList<(string Name, int Amount, int Times)> extras)
    {
        var sum = earlierLevels + handEdit + conMod * levels.Count + extras.Sum(e => e.Amount * e.Times) + levels.Sum(l => l.Gain);
        if (sum != total) return null;

        var parts = new List<string>();
        if (earlierLevels != 0) parts.Add($"earlier levels {earlierLevels}");
        foreach (var group in levels.GroupBy(l => l.Class, StringComparer.OrdinalIgnoreCase))
        {
            var text = $"{group.Key} d{group.First().Faces}:";
            var first = group.FirstOrDefault(l => l.First);
            var rest = group.Where(l => !l.First).Select(l => l.Gain).ToList();
            var pieces = new List<string>();
            if (group.Any(l => l.First)) pieces.Add($"{first.Gain} (level 1)");
            if (rest.Count > 0) pieces.Add(string.Join(", ", rest));
            parts.Add($"{text} {string.Join(" + ", pieces)}");
        }
        if (levels.Count > 0 && conMod != 0) parts.Add($"Constitution {Signed(conMod)} × {levels.Count} levels");
        foreach (var (name, amount, times) in extras) parts.Add($"{name} {Signed(amount)} × {times}");
        if (handEdit != 0) parts.Add($"hand edit {Signed(handEdit)}");
        return $"Max HP {total} = {string.Join(" + ", parts)}";
    }

    /// <summary>The engine's own breakdown for a value, when the last replay wrote one.</summary>
    public static string? Recorded(CharacterSheet s, string key) =>
        s.Derived?.Breakdowns.GetValueOrDefault(key);

    /// <summary>The species' walking speed; 30 when none is recorded.</summary>
    public static int SpeedFor(CharacterSheet s) => s.Origin is { Speed: > 0 } o ? o.Speed : 30;

    public static string SpeedText(CharacterSheet s)
    {
        if (Recorded(s, "speed") is { } recorded && recorded.StartsWith($"Speed {s.Speed} ft =", StringComparison.Ordinal)) return recorded;
        if (HandEdit(s.Speed, s.Derived?.Speed, s.SpeedAdjustment) is { } h)
            return $"Speed {s.Speed} ft = {h.Worked} worked out by the app, {Signed(h.Edit)} hand edit";
        var movement = Resolution.SheetNumberRules.UnarmoredMovement(s, s.Derived?.UnarmoredMovement ?? 0);
        if (movement != 0 && s.Speed == SpeedFor(s) + movement)
            return $"Speed {s.Speed} ft = the walking speed {SpeedFor(s)} + Unarmored Movement {movement}";
        return s.Origin is { Speed: > 0 } o
            ? $"Speed {o.Speed} ft = the walking speed of {(string.IsNullOrWhiteSpace(o.Species) ? "the species" : o.Species)}"
            : "Speed 30 ft = the standard walking speed (the species has none recorded)";
    }

    public static string InitiativeText(CharacterSheet s)
    {
        if (Recorded(s, "initiative") is { } recorded
            && recorded.StartsWith($"Initiative {Signed(s.Initiative)} =", StringComparison.Ordinal)) return recorded;
        if (HandEdit(s.Initiative, s.Derived?.Initiative, s.InitiativeAdjustment) is { } h)
            return $"Initiative {Signed(s.Initiative)} = {Signed(h.Worked)} worked out by the app, {Signed(h.Edit)} hand edit";
        var dex = CharacterSheet.Modifier(s.Dexterity);
        return InitiativeText(dex, [], 0);
    }

    /// <summary>"Initiative +8 = Dexterity +2 + Alert +5, +1 hand edit".</summary>
    public static string InitiativeText(int dex, IReadOnlyList<(string Name, int Amount)> bonuses, int adjustment)
    {
        var text = $"Initiative {Signed(dex + bonuses.Sum(b => b.Amount) + adjustment)} = Dexterity {Signed(dex)}"
            + string.Concat(bonuses.Select(b => $" + {b.Name} {Signed(b.Amount)}"));
        return adjustment == 0 ? text : $"{text}, {Signed(adjustment)} hand edit";
    }

    /// <summary>The armour class of the worn armour, or null when the armour is not in the catalog.</summary>
    public static int? ArmorClassFor(CharacterSheet s)
    {
        var fact = Resolution.CharacterResolutionService.ResolveArmorClass(s);
        return fact.Confidence == "ok" && int.TryParse(fact.Value, out var ac) ? ac : null;
    }

    /// <summary>"AC 15 = Breastplate 14 + DEX +1 (max 2) + Shield 2".</summary>
    public static string ArmorClassText(CharacterSheet s)
    {
        if (Recorded(s, "ac") is { } recorded && recorded.StartsWith($"AC {s.ArmorClass} =", StringComparison.Ordinal)) return recorded;
        var (value, parts) = ArmorClassParts(s);
        if (value is not { } ac) return parts;
        // Items the last replay found add to what is worn now; their names are written again on the next save.
        var item = s.Derived?.ItemArmorClass ?? 0;
        var edit = s.Derived?.ArmorClass is null ? 0 : s.ArmorClass - (ac + item);
        var text = $"AC {ac + item + edit} = {parts}";
        if (item != 0) text += $" + magic items {Signed(item)}";
        return edit == 0 ? text : $"{text}, {Signed(edit)} hand edit";
    }

    /// <summary>"AC 16 = Breastplate 14 + DEX +1 (max 2) + Cloak of Protection +1"; null when the worn armour is not in the catalog.</summary>
    public static string? ArmorClassTextWithItems(CharacterSheet s, IReadOnlyList<(string Item, int Amount)> items)
    {
        var (value, parts) = ArmorClassParts(s);
        if (value is not { } ac) return null;
        var text = $"AC {ac + items.Sum(i => i.Amount) + s.ArmorClassAdjustment} = {parts}"
            + string.Concat(items.Select(i => $" + {i.Item} {Signed(i.Amount)}"));
        return s.ArmorClassAdjustment == 0 ? text : $"{text}, {Signed(s.ArmorClassAdjustment)} hand edit";
    }

    // The armour class of the worn armour alone and the parts it adds up from (or, with no value, why there is none).
    private static (int? Value, string Parts) ArmorClassParts(CharacterSheet s)
    {
        var fact = Resolution.CharacterResolutionService.ResolveArmorClass(s);
        if (fact.Confidence != "ok" || !int.TryParse(fact.Value, out var ac))
            return (null, $"{s.WornArmor?.ArmorName} is not in the armour catalog, so the armour class is kept as it was.");
        var medium = Resolution.ArmorCatalog.Lookup(s.WornArmor?.ArmorName ?? "") is { Category: Resolution.ArmorCategory.Medium };
        var parts = new List<string>();
        foreach (var c in fact.Components)
            parts.Add(c.Label switch
            {
                "dex" => $"DEX {c.Value}{(medium ? " (max 2)" : "")}",
                "shield" => $"Shield {c.Value.TrimStart('+')}",
                "unarmored defense" => $"Unarmored Defense {c.Value}",
                "draconic resilience" => $"Draconic Resilience {c.Value}",
                "defense" => $"Defense {c.Value}",
                "magic" => $"magic {c.Value}",
                "armor" => c.Value,
                _ => c.Value,
            });
        return (ac, string.Join(" + ", parts));
    }

    private static bool Has(IEnumerable<string> equipment, string name) =>
        equipment.Any(e => e.Equals(name, StringComparison.OrdinalIgnoreCase)
            || e.StartsWith(name + " ", StringComparison.OrdinalIgnoreCase) || e.StartsWith(name + ",", StringComparison.OrdinalIgnoreCase));

    /// <summary>The armour the hero carries (it is in the equipment list), plus the one worn now so it is never lost.
    /// A magic one keeps its bonus: equipment "Plate Armor +2" gives the option "Plate +2".</summary>
    public static IReadOnlyList<string> ArmorOptions(IEnumerable<string> equipment, string? worn)
    {
        var list = equipment.ToList();
        var options = new List<string>();
        foreach (var n in Resolution.ArmorCatalog.Names)
        {
            foreach (var e in list.Where(e => Has([e], n)).Select(e => Equipment.MagicVariantName.Split(e).Bonus).Distinct().Order())
                options.Add(Equipment.MagicVariantName.Compose(n, e));
            if (worn is not null && Equipment.MagicVariantName.Split(worn).Base.Equals(n, StringComparison.OrdinalIgnoreCase)
                && !options.Contains(worn, StringComparer.OrdinalIgnoreCase))
                options.Add(worn);
        }
        return options;
    }

    public static bool HasShield(IEnumerable<string> equipment) => Has(equipment, "Shield");
}
