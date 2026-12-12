using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.CharacterAdvice;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>One row of a class progression table; a count the book leaves blank ("—") is null.</summary>
public sealed record ProgressionRow(
    int Level, int? Cantrips, int? SpellsKnown, int? Prepared, int? InvocationsKnown, int? WeaponMastery = null);

/// <summary>A class entity's fields plus its progression-table rows, for one edition.</summary>
public sealed record ClassData(string Name, DndVersion Edition, ClassFields Fields, IReadOnlyList<ProgressionRow> Table);

/// <summary>The kinds of cited option list the level-up steps offer.</summary>
public enum ChoiceListKind
{
    Subclass, Feat, EpicBoon, Spell, Cantrip, FightingStyle, Metamagic, Invocation, Maneuver, Species, Background,
    /// <summary>Feats of one category ("O" = origin feats); the category code travels in the className argument.</summary>
    FeatCategory,
}

/// <summary>Cached class data for the level-up engine: class, subclass and cited option lists, all from the corpus.</summary>
public interface IClassDataSource
{
    /// <summary>The class of that exact name and edition, or null when the corpus lacks it.</summary>
    Task<ClassData?> GetClassAsync(string className, DndVersion edition, CancellationToken ct);

    /// <summary>The subclass of that exact name and edition, or null when the corpus lacks it.</summary>
    Task<SubclassFields?> GetSubclassAsync(string subclass, DndVersion edition, CancellationToken ct);

    /// <summary>The cited options of a kind. <paramref name="className"/> and <paramref name="spellLevel"/> matter for some kinds only.</summary>
    Task<IReadOnlyList<CitedOption>> OptionsAsync(
        ChoiceListKind kind, string className, int spellLevel, DndVersion edition, CancellationToken ct);
}
