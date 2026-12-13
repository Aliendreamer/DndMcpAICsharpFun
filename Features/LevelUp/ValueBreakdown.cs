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
        var name = FullName(s.SpellcastingAbility);
        if (name is null) return Generic;
        var mod = CharacterSheet.Modifier(Score(s, name));
        var text = $"Save DC {s.SpellSaveDC} = 8 + proficiency {s.ProficiencyBonus} + {name} {Signed(mod)}";
        return s.SpellSaveDcAdjustment == 0 ? text : $"{text}, {Signed(s.SpellSaveDcAdjustment)} hand edit";
    }

    /// <summary>"Attack bonus +5 = proficiency 4 + Intelligence +1", plus any hand edit.</summary>
    public static string SpellAttack(CharacterSheet s)
    {
        var name = FullName(s.SpellcastingAbility);
        if (name is null) return Generic;
        var mod = CharacterSheet.Modifier(Score(s, name));
        var text = $"Attack bonus {Signed(s.SpellAttackBonus)} = proficiency {s.ProficiencyBonus} + {name} {Signed(mod)}";
        return s.SpellAttackAdjustment == 0 ? text : $"{text}, {Signed(s.SpellAttackAdjustment)} hand edit";
    }

    /// <summary>The Max HP split into the Constitution part and the rest (hit dice, features such as Tough).</summary>
    public static string MaxHp(CharacterSheet s)
    {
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
}
