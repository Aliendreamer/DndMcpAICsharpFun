using DndMcpAICsharpFun.Domain.Entities;

namespace DndMcpAICsharpFun.Features.Retrieval.Entities;

public sealed record EntitySearchQuery(
    string QueryText,
    EntityType? Type,
    string? SourceBook,
    string? Edition,
    string? BookType,
    string? SettingTag,
    string? Keyword,
    double? CrNumericLte,
    double? CrNumericGte,
    int? SpellLevel,
    string? DamageType,
    int TopK,
    bool? Srd = null,
    bool? Srd52 = null,
    bool? BasicRules2024 = null,
    // spell-class-join: restrict to spells this class can cast (resolved via SpellClassIndex).
    string? CastableByClass = null,
    // Restrict a full listing (ListFullAsync) to entities whose fields.category is this; not a payload field.
    string? FieldsCategory = null,
    // race-ability-filter: restrict to races that boost this ability (fixed or choosable).
    string? AbilityBonus = null,
    // race-damage-defense-filter: restrict to races that resist / are immune to a damage type.
    string? ResistDamage = null,
    string? ImmuneDamage = null,
    // exact entity name (payload keyword match, case-sensitive); the structured listings honour it, no embedding.
    string? Name = null);