using DndMcpAICsharpFun.Domain.Entities;

namespace DndMcpAICsharpFun.Domain;

/// <summary>
/// A named table extracted from a D&amp;D source book (e.g. "Dragonborn Draconic Ancestry").
/// ColumnsJson holds the column header array as a JSON string.
/// </summary>
public sealed class StructuredTable
{
    public long Id { get; set; }

    public string CanonicalId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    /// <summary>JSON array of column header strings.</summary>
    public string ColumnsJson { get; set; } = string.Empty;

    public string SourceBook { get; set; } = string.Empty;
}

/// <summary>
/// One row in a <see cref="StructuredTable"/>. RowIndex is 0-based.
/// CellsJson holds the cell values as a JSON array of strings.
/// </summary>
public sealed class StructuredTableRow
{
    public long Id { get; set; }

    public long TableId { get; set; }

    public int RowIndex { get; set; }

    /// <summary>JSON array of cell values (parallel to the parent table's columns).</summary>
    public string CellsJson { get; set; } = string.Empty;
}

/// <summary>
/// A "choose one from a list" set (e.g. tool proficiency options, background feature choices).
/// OptionsJson holds the option strings as a JSON array.
/// </summary>
public sealed class ChoiceSetRow
{
    public long Id { get; set; }

    public string CanonicalId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    /// <summary>JSON array of option strings.</summary>
    public string OptionsJson { get; set; } = string.Empty;
}

/// <summary>
/// One entry of a book's <c>featureUses</c>. UseJson holds the resolved use; the other columns name whose it is.
/// Book data like <see cref="StructuredTable"/>: no row-level security.
/// </summary>
public sealed class FeatureUseRow
{
    public long Id { get; set; }

    public string Key { get; set; } = string.Empty;

    public string Edition { get; set; } = string.Empty;

    public string EntityType { get; set; } = string.Empty;

    public string EntityName { get; set; } = string.Empty;

    public string SourceBook { get; set; } = string.Empty;

    public string UseJson { get; set; } = string.Empty;
}

/// <summary>
/// The weight of one item name of one book: the only source of weights at run time. <c>Pounds</c> null: the book has
/// the item and nobody knows its weight. Book data like <see cref="StructuredTable"/>: no row-level security.
/// </summary>
public sealed class ItemWeightRow
{
    public long Id { get; set; }

    public string Edition { get; set; } = string.Empty;

    public string SourceBook { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public decimal? Pounds { get; set; }

    public ItemWeightOrigin? Origin { get; set; }
}

/// <summary>What a class or background of a book gives a new hero. Book data like <see cref="StructuredTable"/>: no
/// row-level security.</summary>
public sealed class StartingEquipmentRow
{
    public long Id { get; set; }

    public string Edition { get; set; } = string.Empty;

    public string SourceBook { get; set; } = string.Empty;

    /// <summary>Class or Background.</summary>
    public EntityType EntityType { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>A <see cref="CanonicalStartingEquipment"/>.</summary>
    public string PackageJson { get; set; } = string.Empty;
}

/// <summary>How many magic items a book suggests for a hero of these levels. No row-level security, like the packages.</summary>
public sealed class MagicItemGuideRow
{
    public long Id { get; set; }

    public string Edition { get; set; } = string.Empty;

    public string SourceBook { get; set; } = string.Empty;

    public int FromLevel { get; set; }

    public int ToLevel { get; set; }

    /// <summary>Null: the book has one row for every campaign.</summary>
    public MagicCampaign? Campaign { get; set; }

    public int Common { get; set; }

    public int Uncommon { get; set; }

    public int Rare { get; set; }

    public int VeryRare { get; set; }
}

/// <summary>One treasure table of a book. No row-level security, like the packages.</summary>
public sealed class TreasureTableDbRow
{
    public long Id { get; set; }

    public string Edition { get; set; } = string.Empty;

    public string SourceBook { get; set; } = string.Empty;

    public string Key { get; set; } = string.Empty;

    /// <summary>A <see cref="CanonicalTreasureTable"/>.</summary>
    public string TableJson { get; set; } = string.Empty;
}

/// <summary>The charges of one item name of one book. Book data like <see cref="StructuredTable"/>: no row-level
/// security.</summary>
public sealed class ItemChargeRow
{
    public long Id { get; set; }

    public string Edition { get; set; } = string.Empty;

    public string SourceBook { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    /// <summary>A <see cref="CanonicalItemCharge"/>.</summary>
    public string RuleJson { get; set; } = string.Empty;

    public bool NeedsAttunement { get; set; }
}

/// <summary>One bonus a Bastion facility gives, of one book. Book data like <see cref="StructuredTable"/>: no row-level
/// security.</summary>
public sealed class BastionBonusRow
{
    public long Id { get; set; }

    public string SourceBook { get; set; } = string.Empty;

    public string Key { get; set; } = string.Empty;

    public string Facility { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string When { get; set; } = string.Empty;

    public string? Option { get; set; }

    public int? Days { get; set; }

    public int? Uses { get; set; }

    public string EffectJson { get; set; } = string.Empty;

    public string Text { get; set; } = string.Empty;
}
