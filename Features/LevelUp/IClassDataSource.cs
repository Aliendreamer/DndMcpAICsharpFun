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

/// <summary>Extra hit points a feat, species, subrace or subclass gives for each level (the hand-added <c>hpPerLevel</c>
/// field): <c>Per</c> is "character" (every character level) or "class" (every level in the subclass's class).</summary>
public sealed record HpPerLevel(int Amount, string Per)
{
    /// <summary>Reads <c>{"amount": N, "per": "..."}</c> from an entity's <c>hpPerLevel</c> field; null when absent.</summary>
    public static HpPerLevel? From(System.Text.Json.JsonElement fields)
    {
        if (fields.ValueKind != System.Text.Json.JsonValueKind.Object
            || !fields.TryGetProperty("hpPerLevel", out var hp) || hp.ValueKind != System.Text.Json.JsonValueKind.Object
            || !hp.TryGetProperty("amount", out var amount) || amount.ValueKind != System.Text.Json.JsonValueKind.Number)
            return null;
        var per = hp.TryGetProperty("per", out var p) && p.ValueKind == System.Text.Json.JsonValueKind.String ? p.GetString()! : "character";
        return new HpPerLevel(amount.GetInt32(), per);
    }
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

    /// <summary>The extra hit points per level the books give the feat, race, subrace or subclass of that exact name;
    /// null when it gives none (or is not on file). Sources without the data need not override this.</summary>
    Task<HpPerLevel?> GetHpPerLevelAsync(
        DndMcpAICsharpFun.Domain.Entities.EntityType type, string name, DndVersion edition, CancellationToken ct) =>
        Task.FromResult<HpPerLevel?>(null);

    /// <summary>The bonuses of the magic item of that exact name and edition; null when no such item is on file.
    /// Sources without the data need not override this.</summary>
    Task<MagicItemBonuses?> GetMagicItemAsync(string name, DndVersion edition, CancellationToken ct) =>
        Task.FromResult<MagicItemBonuses?>(null);

    /// <summary>The experience points a hero needs for each level (1..20) in the edition's advancement table, read from
    /// the books; null when the table is not on file. Sources without the data need not override this.</summary>
    Task<IReadOnlyDictionary<int, int>?> GetAdvancementAsync(DndVersion edition, CancellationToken ct) =>
        Task.FromResult<IReadOnlyDictionary<int, int>?>(null);
}
