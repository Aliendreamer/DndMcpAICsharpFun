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
            [EntityType.Class] = Set("hd", "classFeatures", "subclassTitle", "proficiency", "spellcastingAbility", "casterProgression", "classTableGroups", "startingProficiencies", "multiclassing",
                "cantripProgression", "spellsKnownProgression", "preparedSpells", "spellsKnownProgressionFixed"),
            [EntityType.Subclass] = Set("subclassFeatures", "subclassTableGroups", "spellcastingAbility", "casterProgression",
                "cantripProgression", "spellsKnownProgression"),
            [EntityType.Spell] = Set("level", "school", "range", "components", "duration", "time", "classes"),
            [EntityType.Monster] = Set("environment", "traitTags", "senseTags", "languageTags"),
        }.ToFrozenDictionary();

    /// <summary>The only fields filled onto a <c>programmatic</c> Class or Subclass entity (spell progressions that
    /// the extractor never reads); every other programmatic type stays skipped.</summary>
    private static readonly IReadOnlySet<string> ProgressionSubset = Set(
        "casterProgression", "cantripProgression", "spellsKnownProgression", "preparedSpells",
        "spellsKnownProgressionFixed", "subclassTableGroups", "spellcastingAbility");

    public static IReadOnlySet<string>? For(EntityType type) => Map.TryGetValue(type, out var s) ? s : null;

    /// <summary>The allowlist for a programmatic entity of <paramref name="type"/>: the progression subset for
    /// Class/Subclass, otherwise null (skipped).</summary>
    public static IReadOnlySet<string>? ForProgrammatic(EntityType type) =>
        type is EntityType.Class or EntityType.Subclass && Map.TryGetValue(type, out var s)
            ? s.Where(ProgressionSubset.Contains).ToFrozenSet()
            : null;

    private static IReadOnlySet<string> Set(params string[] fields) => fields.ToFrozenSet();
}