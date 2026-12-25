using System.Globalization;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Features.Dice;

/// <summary>Works out the bonus a hero adds to a roll from the sheet. Pure: no I/O.</summary>
public static class RollBonuses
{
    private const string ExpertisePrefix = "Expertise: ";

    private static readonly RollBonus Unknown = new(null, []);

    private static readonly Dictionary<string, Ability> SkillAbilities = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Acrobatics"] = Ability.Dexterity,
        ["Animal Handling"] = Ability.Wisdom,
        ["Arcana"] = Ability.Intelligence,
        ["Athletics"] = Ability.Strength,
        ["Deception"] = Ability.Charisma,
        ["History"] = Ability.Intelligence,
        ["Insight"] = Ability.Wisdom,
        ["Intimidation"] = Ability.Charisma,
        ["Investigation"] = Ability.Intelligence,
        ["Medicine"] = Ability.Wisdom,
        ["Nature"] = Ability.Intelligence,
        ["Perception"] = Ability.Wisdom,
        ["Performance"] = Ability.Charisma,
        ["Persuasion"] = Ability.Charisma,
        ["Religion"] = Ability.Intelligence,
        ["Sleight of Hand"] = Ability.Dexterity,
        ["Stealth"] = Ability.Dexterity,
        ["Survival"] = Ability.Wisdom,
    };

    /// <summary>The ability a skill is based on. Throws for a name that is not one of the 18 skills.</summary>
    public static Ability AbilityOf(string skill) => SkillAbilities[skill];

    /// <summary>The ability a check, save or weapon attack uses; null for every other roll and when it can't be known.
    /// </summary>
    public static Ability? AbilityUsed(CharacterSheet sheet, RollPurpose purpose, WeaponInfo? weapon) => purpose.Kind switch
    {
        RollPurposeKind.Skill => purpose.Name is { } skill && SkillAbilities.TryGetValue(skill, out var of) ? of : null,
        RollPurposeKind.Save or RollPurposeKind.Ability => TryAbility(purpose.Name, out var named) ? named : null,
        RollPurposeKind.Initiative => Ability.Dexterity,
        RollPurposeKind.WeaponAttack => weapon is null ? null : WeaponAbility(sheet, weapon),
        _ => null,
    };

    /// <summary>Whether a hero's roll names something real: one of the 18 skills, an ability for a save or check, and
    /// any non-blank name for a weapon (a weapon the app has no data for still rolls, with "bonus unknown").
    /// Initiative, spell attack and a free roll need no name. A DM roll is never a hero's.</summary>
    public static bool HasKnownName(RollPurpose purpose) => purpose.Kind switch
    {
        RollPurposeKind.Skill => purpose.Name is not null && SkillAbilities.ContainsKey(purpose.Name),
        RollPurposeKind.Save or RollPurposeKind.Ability => TryAbility(purpose.Name, out _),
        RollPurposeKind.WeaponAttack or RollPurposeKind.WeaponDamage => !string.IsNullOrWhiteSpace(purpose.Name),
        RollPurposeKind.Initiative or RollPurposeKind.SpellAttack or RollPurposeKind.Free => true,
        _ => false,
    };

    /// <param name="items">The hero's items that add to saves or checks (attuned when they need it), looked up when the roll
    /// is a save, a skill or an ability check; null = not known, which makes those rolls "unknown" when the hero is attuned to
    /// anything.</param>
    public static RollBonus For(
        CharacterSheet sheet, DndVersion edition, RollPurpose purpose, WeaponInfo? weapon, IReadOnlyList<ItemBonus>? items = null,
        AuraSource? aura = null, bool? oneWeaponInHand = null)
    {
        // Without the item data an attuned item may add to the roll (Cloak of Protection, Luckstone): unknown, not a wrong number.
        if (purpose.Kind is RollPurposeKind.Save or RollPurposeKind.DeathSave or RollPurposeKind.Skill or RollPurposeKind.Ability
            && items is null && sheet.AttunedItems.Count > 0)
            return Unknown;
        return purpose.Kind switch
        {
            RollPurposeKind.Skill => WithItems(SkillBonus(sheet, edition, purpose.Name), items, i => i.Check),
            RollPurposeKind.Save => WithItems(SaveBonus(sheet, edition, purpose.Name, aura), items, i => i.Save),
            RollPurposeKind.DeathSave => WithItems(DeathSaveBonus(aura), items, i => i.Save),
            RollPurposeKind.Ability => WithItems(AbilityCheck(sheet, purpose.Name, edition), items, i => i.Check),
            RollPurposeKind.Initiative => new RollBonus(sheet.Initiative, [Signed("Initiative", sheet.Initiative)]),
            RollPurposeKind.SpellAttack => SpellAttack(sheet),
            RollPurposeKind.WeaponAttack => WeaponAttack(sheet, weapon),
            RollPurposeKind.WeaponDamage => WeaponDamage(sheet, weapon, oneWeaponInHand),
            _ => Unknown,
        };
    }

    public static IReadOnlyList<RollPurpose> Choices(CharacterSheet sheet, IReadOnlyList<WeaponInfo> knownWeapons)
    {
        var list = new List<RollPurpose>();
        list.AddRange(RetrievalOriginData.AllSkills.Select(s => new RollPurpose(RollPurposeKind.Skill, s)));
        foreach (var a in Enum.GetValues<Ability>())
            list.Add(new RollPurpose(RollPurposeKind.Save, a.ToString()));
        foreach (var a in Enum.GetValues<Ability>())
            list.Add(new RollPurpose(RollPurposeKind.Ability, a.ToString()));
        list.Add(new RollPurpose(RollPurposeKind.Initiative, null));
        if (!string.IsNullOrWhiteSpace(sheet.SpellcastingAbility))
            list.Add(new RollPurpose(RollPurposeKind.SpellAttack, null));
        // The weapons are already the hero's: WeaponLookup matched them to the equipment.
        foreach (var w in knownWeapons)
        {
            list.Add(new RollPurpose(RollPurposeKind.WeaponAttack, w.Name));
            list.Add(new RollPurpose(RollPurposeKind.WeaponDamage, w.Name));
        }
        list.Add(new RollPurpose(RollPurposeKind.Free, null));
        return list;
    }

    private static RollBonus SkillBonus(CharacterSheet sheet, DndVersion edition, string? skill)
    {
        if (skill is null || !SkillAbilities.TryGetValue(skill, out var ability))
            return Unknown;
        var parts = new List<string> { AbilityPart(sheet, ability) };
        var total = Mod(sheet, ability);
        var proficient = sheet.SkillProficiencies.Contains(skill, StringComparer.OrdinalIgnoreCase);
        if (proficient)
        {
            var expert = sheet.Features.Any(f => string.Equals(f.Name, ExpertisePrefix + skill, StringComparison.OrdinalIgnoreCase));
            var prof = sheet.ProficiencyBonus * (expert ? 2 : 1);
            total += prof;
            parts.Add(Signed(expert ? "Expertise" : "Proficiency", prof));
        }
        else
            AddHalfProficiency(sheet, edition, ability, withSkill: true, parts, ref total);
        return new RollBonus(total, parts);
    }

    private static RollBonus AbilityCheck(CharacterSheet sheet, string? name, DndVersion edition)
    {
        if (!TryAbility(name, out var ability))
            return Unknown;
        var parts = new List<string> { AbilityPart(sheet, ability) };
        var total = Mod(sheet, ability);
        AddHalfProficiency(sheet, edition, ability, withSkill: false, parts, ref total);
        return new RollBonus(total, parts);
    }

    // The Rogue's level 15 feature: Wisdom saves; in 2024 Wisdom and Charisma saves.
    private const string SlipperyMind = "Slippery Mind";
    // Proficiency in every save: the Monk's level 14 feature in 2014 and 2024.
    private static readonly string[] AllSavesFeatures = ["Diamond Soul", "Disciplined Survivor"];
    // Resilient gives proficiency in the save of the ability it raised: "feat:Resilient|WIS+1" in the level history,
    // or a name that says it, "Resilient (Wisdom)".
    private const string Resilient = "Resilient";
    private const string FeatPrefix = "feat:";
    private static readonly Dictionary<string, Ability> AbilityKeys = new(StringComparer.OrdinalIgnoreCase)
    {
        ["STR"] = Ability.Strength,
        ["DEX"] = Ability.Dexterity,
        ["CON"] = Ability.Constitution,
        ["INT"] = Ability.Intelligence,
        ["WIS"] = Ability.Wisdom,
        ["CHA"] = Ability.Charisma,
    };
    private const string Archery = "Archery";
    private const int ArcheryBonus = 2;
    private const string Dueling = "Dueling";
    private const int DuelingBonus = 2;
    private const int AuraMinimum = 1;

    /// <summary>Whether the hero has Dueling and the weapon is a melee weapon that is not two-handed: the only damage
    /// roll that asks whether the other hand is free.</summary>
    public static bool AsksDueling(CharacterSheet sheet, WeaponInfo? weapon) =>
        weapon is { Ranged: false, TwoHanded: false } && HasFeature(sheet, Dueling);

    private static bool StartsWithAny(IEnumerable<string> names, string[] prefixes) =>
        names.Any(n => prefixes.Any(p => n.StartsWith(p, StringComparison.OrdinalIgnoreCase)));

    private static bool HasFeature(CharacterSheet sheet, string name) =>
        sheet.Features.Any(f => string.Equals(f.Name, name, StringComparison.OrdinalIgnoreCase));

    /// <summary>Adds each item's bonus of this kind, named; an unknown bonus stays unknown.</summary>
    private static RollBonus WithItems(RollBonus bonus, IReadOnlyList<ItemBonus>? items, Func<ItemBonus, int> amount)
    {
        if (bonus.Value is not { } total)
            return bonus;
        var parts = bonus.Parts.ToList();
        foreach (var item in items ?? [])
        {
            if (amount(item) == 0) continue;
            total += amount(item);
            parts.Add(Signed(item.Name, amount(item)));
        }
        return new RollBonus(total, parts);
    }

    private static RollBonus SaveBonus(CharacterSheet sheet, DndVersion edition, string? name, AuraSource? aura)
    {
        if (!TryAbility(name, out var ability))
            return Unknown;
        if (aura is { ChaMod: null })
            return Unknown;
        var profs = SavingThrowProficiencies.For(sheet.Class);
        if (profs is null || !TryResilientSaves(sheet, out var resilient))
            return Unknown;
        var parts = new List<string> { AbilityPart(sheet, ability) };
        var total = Mod(sheet, ability);
        var (p1, p2) = profs.Value;
        if (TryAbility(p1, out var a1) && a1 == ability || TryAbility(p2, out var a2) && a2 == ability
            || AllSavesFeatures.Any(f => HasFeature(sheet, f)) || resilient.Contains(ability)
            || SlipperyMindGives(sheet, edition, ability))
        {
            total += sheet.ProficiencyBonus;
            parts.Add(Signed("Proficiency", sheet.ProficiencyBonus));
        }
        AddAura(aura, parts, ref total);
        return new RollBonus(total, parts);
    }

    /// <summary>A saving throw without an ability: no modifier and no proficiency, only what is added to every save.</summary>
    private static RollBonus DeathSaveBonus(AuraSource? aura)
    {
        if (aura is { ChaMod: null })
            return Unknown;
        var parts = new List<string>();
        var total = 0;
        AddAura(aura, parts, ref total);
        return new RollBonus(total, parts);
    }

    private static void AddAura(AuraSource? aura, List<string> parts, ref int total)
    {
        if (aura?.ChaMod is not { } cha)
            return;
        var bonus = Math.Max(AuraMinimum, cha);
        total += bonus;
        parts.Add(Signed($"Aura ({aura.PaladinName})", bonus));
    }

    private static bool SlipperyMindGives(CharacterSheet sheet, DndVersion edition, Ability ability) =>
        HasFeature(sheet, SlipperyMind)
        && (ability == Ability.Wisdom || edition == DndVersion.Edition2024 && ability == Ability.Charisma);

    /// <summary>The saves the hero's Resilient feats give; false when a Resilient feat does not say which (never guess).</summary>
    private static bool TryResilientSaves(CharacterSheet sheet, out HashSet<Ability> saves)
    {
        saves = [];
        var unnamed = 0;
        foreach (var feature in sheet.Features)
        {
            var name = feature.Name.Trim();
            if (string.Equals(name, Resilient, StringComparison.OrdinalIgnoreCase))
                unnamed++;
            else if (name.StartsWith(Resilient + " (", StringComparison.OrdinalIgnoreCase) && name.EndsWith(')')
                     && TryAbility(name[(Resilient.Length + 2)..^1].Trim(), out var named))
                saves.Add(named);
        }
        if (unnamed == 0)
            return true;

        var picked = sheet.LevelHistory.SelectMany(step => step.Choices.Values)
            .Select(ResilientPick).OfType<Ability>().ToList();
        saves.UnionWith(picked);
        return picked.Count >= unnamed;
    }

    // "feat:Resilient|WIS+1" (or "Resilient|WIS+1") → Wisdom; anything else → null.
    private static Ability? ResilientPick(string choice)
    {
        var text = choice.Trim();
        if (text.StartsWith(FeatPrefix, StringComparison.OrdinalIgnoreCase))
            text = text[FeatPrefix.Length..];
        var bar = text.IndexOf('|');
        if (bar < 0 || !string.Equals(text[..bar].Trim(), Resilient, StringComparison.OrdinalIgnoreCase))
            return null;
        var first = text[(bar + 1)..].Split(',', StringSplitOptions.TrimEntries)[0];
        var plus = first.IndexOf('+');
        return plus > 0 && AbilityKeys.TryGetValue(first[..plus], out var ability) ? ability : null;
    }

    private static RollBonus SpellAttack(CharacterSheet sheet)
        => string.IsNullOrWhiteSpace(sheet.SpellcastingAbility)
            ? Unknown
            : new RollBonus(sheet.SpellAttackBonus, [Signed("Spell attack", sheet.SpellAttackBonus)]);

    private static RollBonus WeaponAttack(CharacterSheet sheet, WeaponInfo? weapon)
    {
        if (weapon is null)
            return Unknown;
        var ability = WeaponAbility(sheet, weapon);
        var proficiency = WeaponProficiency.Check(sheet.WeaponProficiencies, weapon);
        if (proficiency == ProficiencyMatch.Unknown)
            return Unknown;
        var parts = new List<string> { AbilityPart(sheet, ability) };
        var total = Mod(sheet, ability);
        if (proficiency == ProficiencyMatch.Proficient)
        {
            total += sheet.ProficiencyBonus;
            parts.Add(Signed("Proficiency", sheet.ProficiencyBonus));
        }
        if (weapon.Ranged && HasFeature(sheet, Archery))
        {
            total += ArcheryBonus;
            parts.Add(Signed(Archery, ArcheryBonus));
        }
        AddMagic(weapon, parts, ref total);
        return new RollBonus(total, parts);
    }

    private static RollBonus WeaponDamage(CharacterSheet sheet, WeaponInfo? weapon, bool? oneWeaponInHand)
    {
        // Dueling's +2 depends on what the other hand holds: the player's answer, or unknown when it was not given.
        var asksDueling = AsksDueling(sheet, weapon);
        if (weapon is null || asksDueling && oneWeaponInHand is null)
            return Unknown;
        var ability = WeaponAbility(sheet, weapon);
        var parts = new List<string> { AbilityPart(sheet, ability) };
        var total = Mod(sheet, ability);
        AddMagic(weapon, parts, ref total);
        if (asksDueling && oneWeaponInHand == true)
        {
            total += DuelingBonus;
            parts.Add(string.Create(CultureInfo.InvariantCulture, $"+{DuelingBonus} {Dueling}"));
        }
        return new RollBonus(total, parts);
    }

    private static void AddMagic(WeaponInfo weapon, List<string> parts, ref int total)
    {
        if (weapon.MagicBonus <= 0)
            return;
        total += weapon.MagicBonus;
        parts.Add(string.Create(CultureInfo.InvariantCulture, $"+{weapon.MagicBonus} weapon"));
    }

    private static Ability WeaponAbility(CharacterSheet sheet, WeaponInfo weapon)
    {
        if (weapon.Finesse)
            return Mod(sheet, Ability.Dexterity) > Mod(sheet, Ability.Strength) ? Ability.Dexterity : Ability.Strength;
        return weapon.Ranged ? Ability.Dexterity : Ability.Strength;
    }

    private static void AddHalfProficiency(
        CharacterSheet sheet, DndVersion edition, Ability ability, bool withSkill, List<string> parts, ref int total)
    {
        if (SheetNumberRules.HalfProficiency(sheet, edition, ability, withSkill) is not { } half)
            return;
        total += half.Amount;
        parts.Add(Signed(half.Name, half.Amount));
    }

    private static bool TryAbility(string? name, out Ability ability)
        => Enum.TryParse(name, ignoreCase: true, out ability) && Enum.IsDefined(ability);

    private static int Mod(CharacterSheet sheet, Ability ability) => CharacterSheet.Modifier(ability switch
    {
        Ability.Strength => sheet.Strength,
        Ability.Dexterity => sheet.Dexterity,
        Ability.Constitution => sheet.Constitution,
        Ability.Intelligence => sheet.Intelligence,
        Ability.Wisdom => sheet.Wisdom,
        _ => sheet.Charisma,
    });

    private static string AbilityPart(CharacterSheet sheet, Ability ability) => Signed(ability.ToString(), Mod(sheet, ability));

    private static string Signed(string label, int value)
        => string.Create(CultureInfo.InvariantCulture, $"{label} {(value >= 0 ? "+" : "")}{value}");
}