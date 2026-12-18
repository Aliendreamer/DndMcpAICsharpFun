using System.Globalization;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Features.Dice;

/// <summary>Works out the bonus a hero adds to a roll from the sheet. Pure: no I/O.</summary>
public static class RollBonuses
{
    private const string JackOfAllTrades = "Jack of All Trades";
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

    public static RollBonus For(CharacterSheet sheet, DndVersion edition, RollPurpose purpose, WeaponInfo? weapon)
    {
        return purpose.Kind switch
        {
            RollPurposeKind.Skill => SkillBonus(sheet, purpose.Name),
            RollPurposeKind.Save => SaveBonus(sheet, purpose.Name),
            RollPurposeKind.Ability => AbilityCheck(sheet, purpose.Name, edition),
            RollPurposeKind.Initiative => new RollBonus(sheet.Initiative, [Signed("Initiative", sheet.Initiative)]),
            RollPurposeKind.SpellAttack => SpellAttack(sheet),
            RollPurposeKind.WeaponAttack => WeaponAttack(sheet, weapon),
            RollPurposeKind.WeaponDamage => WeaponDamage(sheet, weapon),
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

    private static RollBonus SkillBonus(CharacterSheet sheet, string? skill)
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
        else if (HasJackOfAllTrades(sheet))
            AddJack(sheet, parts, ref total);
        return new RollBonus(total, parts);
    }

    private static RollBonus AbilityCheck(CharacterSheet sheet, string? name, DndVersion edition)
    {
        if (!TryAbility(name, out var ability))
            return Unknown;
        var parts = new List<string> { AbilityPart(sheet, ability) };
        var total = Mod(sheet, ability);
        // 2014 Jack of All Trades covers any ability check; the 2024 one only a check with a skill the hero lacks.
        if (edition != DndVersion.Edition2024 && HasJackOfAllTrades(sheet))
            AddJack(sheet, parts, ref total);
        return new RollBonus(total, parts);
    }

    // Things that change a save, an attack or damage that these rules do not count yet. When a hero has one, the bonus
    // is "unknown" rather than a wrong number (never guess). Matched by the start of the name: "Resilient (Wisdom)".
    private static readonly string[] UncountedSaveFeatures =
        ["Aura of Protection", "Resilient", "Diamond Soul", "Disciplined Survivor", "Slippery Mind"];
    private static readonly string[] UncountedSaveItems = ["Cloak of Protection", "Ring of Protection"];
    private const string Archery = "Archery";
    private const string Dueling = "Dueling";

    private static bool StartsWithAny(IEnumerable<string> names, string[] prefixes) =>
        names.Any(n => prefixes.Any(p => n.StartsWith(p, StringComparison.OrdinalIgnoreCase)));

    private static bool HasFeature(CharacterSheet sheet, string name) =>
        sheet.Features.Any(f => string.Equals(f.Name, name, StringComparison.OrdinalIgnoreCase));

    private static RollBonus SaveBonus(CharacterSheet sheet, string? name)
    {
        if (!TryAbility(name, out var ability))
            return Unknown;
        if (StartsWithAny(sheet.Features.Select(f => f.Name), UncountedSaveFeatures)
            || StartsWithAny(sheet.AttunedItems, UncountedSaveItems))
            return Unknown;
        var profs = SavingThrowProficiencies.For(sheet.Class);
        if (profs is null)
            return Unknown;
        var parts = new List<string> { AbilityPart(sheet, ability) };
        var total = Mod(sheet, ability);
        var (p1, p2) = profs.Value;
        if (TryAbility(p1, out var a1) && a1 == ability || TryAbility(p2, out var a2) && a2 == ability)
        {
            total += sheet.ProficiencyBonus;
            parts.Add(Signed("Proficiency", sheet.ProficiencyBonus));
        }
        return new RollBonus(total, parts);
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
        if (proficiency == ProficiencyMatch.Unknown || weapon.Ranged && HasFeature(sheet, Archery))
            return Unknown;
        var parts = new List<string> { AbilityPart(sheet, ability) };
        var total = Mod(sheet, ability);
        if (proficiency == ProficiencyMatch.Proficient)
        {
            total += sheet.ProficiencyBonus;
            parts.Add(Signed("Proficiency", sheet.ProficiencyBonus));
        }
        AddMagic(weapon, parts, ref total);
        return new RollBonus(total, parts);
    }

    private static RollBonus WeaponDamage(CharacterSheet sheet, WeaponInfo? weapon)
    {
        // Dueling's +2 depends on what the other hand holds, which the sheet does not say.
        if (weapon is null || !weapon.Ranged && HasFeature(sheet, Dueling))
            return Unknown;
        var ability = WeaponAbility(sheet, weapon);
        var parts = new List<string> { AbilityPart(sheet, ability) };
        var total = Mod(sheet, ability);
        AddMagic(weapon, parts, ref total);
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

    private static bool HasJackOfAllTrades(CharacterSheet sheet)
        => sheet.Features.Any(f => string.Equals(f.Name, JackOfAllTrades, StringComparison.OrdinalIgnoreCase));

    private static void AddJack(CharacterSheet sheet, List<string> parts, ref int total)
    {
        var half = sheet.ProficiencyBonus / 2;
        total += half;
        parts.Add(Signed(JackOfAllTrades, half));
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