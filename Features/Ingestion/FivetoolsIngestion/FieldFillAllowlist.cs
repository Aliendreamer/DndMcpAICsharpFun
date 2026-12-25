using System.Collections.Frozen;

using DndMcpAICsharpFun.Domain.Entities;

namespace DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;

/// <summary>Per-type STRUCTURED-field allowlist for the 5etools field-fill. Structured mechanics only —
/// never <c>entries</c>/prose (extraction owns content). Covering a type = adding an entry here.</summary>
public static class FieldFillAllowlist
{
    private static readonly FrozenDictionary<EntityType, IReadOnlySet<string>> Map =
        new Dictionary<EntityType, IReadOnlySet<string>>
        {
            [EntityType.Class] = Set("hd", "classFeatures", "subclassTitle", "proficiency", "spellcastingAbility", "casterProgression", "classTableGroups", "startingProficiencies", "multiclassing", "primaryAbility",
                "cantripProgression", "spellsKnownProgression", "preparedSpells", "spellsKnownProgressionFixed",
                // Which optional features (fighting styles: "FS:F"...) the class picks, read by the level-up engine.
                "optionalfeatureProgression"),
            [EntityType.Subclass] = Set("subclassFeatures", "subclassTableGroups", "spellcastingAbility", "casterProgression",
                "cantripProgression", "spellsKnownProgression",
                // Which optional features (maneuvers "MV:B", fighting styles) the subclass picks.
                "optionalfeatureProgression"),
            [EntityType.Spell] = Set("level", "school", "range", "components", "duration", "time", "classes", "damageInflict"),
            [EntityType.Monster] = Set("environment", "traitTags", "senseTags", "languageTags"),
            // Origin grants the hero creator reads (granted and open proficiencies, feat picks, speed, ability bonuses).
            [EntityType.Race] = RaceFields,
            [EntityType.Subrace] = RaceFields,
            [EntityType.Background] = Set("skillProficiencies", "languageProficiencies", "toolProficiencies", "feats", "ability"),
            // "category" is what separates origin feats ("O") from general ones; the picker filters on it.
            [EntityType.Feat] = Set("category", "prerequisite", "ability", "repeatable"),
            // The 5etools optionalfeature record behind a Lore option (a fighting style): "featureType" says which
            // classes can take it ("FS:F", "FS:P"...). Filled from optionalfeatures.json, see EntityFieldFillService.
            [EntityType.Lore] = Set("featureType"),
            // The bonuses a magic item gives its wearer, read by the level-up engine (attunement from reqAttune).
            [EntityType.MagicItem] = Set("bonusAc", "bonusSpellAttack", "bonusSpellSaveDc", "bonusSavingThrow", "bonusAbilityCheck",
                "bonusProficiencyBonus", "bonusWeapon", "bonusWeaponAttack", "bonusWeaponDamage", "ability", "modifySpeed", "resist", "reqAttuneTags"),
        }.ToFrozenDictionary();

    private static IReadOnlySet<string> RaceFields => Set(
        "skillProficiencies", "languageProficiencies", "toolProficiencies", "weaponProficiencies", "armorProficiencies",
        "feats", "additionalSpells", "speed", "darkvision", "resist", "ability");

    /// <summary>The only fields filled onto a <c>programmatic</c> Class or Subclass entity (spell progressions that
    /// the extractor never reads); every other programmatic type stays skipped.</summary>
    private static readonly IReadOnlySet<string> ProgressionSubset = Set(
        "casterProgression", "cantripProgression", "spellsKnownProgression", "preparedSpells",
        "spellsKnownProgressionFixed", "subclassTableGroups", "spellcastingAbility",
        // The multiclass rules (2014 requirements + proficienciesGained; 2024 primaryAbility), read by MulticlassRules.
        "multiclassing", "primaryAbility",
        // The class table columns (Sneak Attack dice and the like), read by the hero summary.
        "classTableGroups",
        // The optional features a class or subclass picks ("FS:F", "MV:B"), read by the level-up engine.
        "optionalfeatureProgression");

    /// <summary>The only fields filled onto a <c>programmatic</c> Monster: its environments, which the encounter
    /// builder uses to keep a fight to one terrain, and its trait tags, which lists filter by.</summary>
    private static readonly IReadOnlySet<string> MonsterProgrammaticFields = Set("environment", "traitTags");

    /// <summary>The only field filled onto a <c>programmatic</c> Spell: the damage types it deals, which lists filter by.</summary>
    private static readonly IReadOnlySet<string> SpellProgrammaticFields = Set("damageInflict");

    public static IReadOnlySet<string>? For(EntityType type) => Map.TryGetValue(type, out var s) ? s : null;

    /// <summary>The allowlist for a programmatic entity of <paramref name="type"/>: the progression subset for
    /// Class/Subclass, the whole structured allowlist for the origin types (Race, Subrace, Background, Feat: their
    /// extractor never reads these fields) Lore (only <c>featureType</c>) and MagicItem (the bonus fields), otherwise null (skipped).</summary>
    public static IReadOnlySet<string>? ForProgrammatic(EntityType type) =>
        type is EntityType.Class or EntityType.Subclass && Map.TryGetValue(type, out var s)
            ? s.Where(ProgressionSubset.Contains).ToFrozenSet()
            : type == EntityType.Monster
                ? MonsterProgrammaticFields
            : type == EntityType.Spell
                ? SpellProgrammaticFields
            : type is EntityType.Race or EntityType.Subrace or EntityType.Background or EntityType.Feat or EntityType.Lore or EntityType.MagicItem
                ? For(type)
                : null;

    private static IReadOnlySet<string> Set(params string[] fields) => fields.ToFrozenSet();
}