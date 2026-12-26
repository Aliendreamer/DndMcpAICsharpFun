namespace DndMcpAICsharpFun.Domain.Entities;

public sealed record CanonicalBookMetadata(
    string SourceBook,
    string Edition,
    string FileHash,
    string DisplayName);

public sealed record CanonicalJsonFile(
    string SchemaVersion,
    CanonicalBookMetadata Book,
    IReadOnlyList<EntityEnvelope> Entities,
    IReadOnlyList<CanonicalTable> Tables = null!,
    IReadOnlyList<CanonicalChoiceSet> ChoiceSets = null!,
    IReadOnlyList<CanonicalFeatureUse> FeatureUses = null!,
    IReadOnlyList<CanonicalItemWeight> ItemWeights = null!,
    IReadOnlyList<CanonicalStartingEquipment> StartingEquipment = null!,
    IReadOnlyList<CanonicalMagicItemGuide> MagicItemGuide = null!,
    IReadOnlyList<CanonicalTreasureTable> TreasureTables = null!,
    IReadOnlyList<CanonicalItemCharge> ItemCharges = null!,
    IReadOnlyList<CanonicalBastionBonus> BastionBonuses = null!)
{
    public IReadOnlyList<CanonicalTable> Tables { get; init; } = Tables ?? [];
    public IReadOnlyList<CanonicalChoiceSet> ChoiceSets { get; init; } = ChoiceSets ?? [];

    /// <summary>Not written when empty (see <c>CanonicalJson.WriteOptions</c>).</summary>
    public IReadOnlyList<CanonicalFeatureUse> FeatureUses { get; init; } = FeatureUses ?? [];

    /// <summary>Not written when empty, like <see cref="FeatureUses"/>.</summary>
    public IReadOnlyList<CanonicalItemWeight> ItemWeights { get; init; } = ItemWeights ?? [];

    /// <summary>Not written when empty, like <see cref="FeatureUses"/>.</summary>
    public IReadOnlyList<CanonicalStartingEquipment> StartingEquipment { get; init; } = StartingEquipment ?? [];

    /// <summary>Not written when empty, like <see cref="FeatureUses"/>.</summary>
    public IReadOnlyList<CanonicalMagicItemGuide> MagicItemGuide { get; init; } = MagicItemGuide ?? [];

    /// <summary>Not written when empty, like <see cref="FeatureUses"/>.</summary>
    public IReadOnlyList<CanonicalTreasureTable> TreasureTables { get; init; } = TreasureTables ?? [];

    /// <summary>Not written when empty, like <see cref="FeatureUses"/>.</summary>
    public IReadOnlyList<CanonicalItemCharge> ItemCharges { get; init; } = ItemCharges ?? [];

    /// <summary>Not written when empty, like <see cref="FeatureUses"/>.</summary>
    public IReadOnlyList<CanonicalBastionBonus> BastionBonuses { get; init; } = BastionBonuses ?? [];
}

public static class CanonicalJsonSchema
{
    public const string CurrentVersion = "2";

    /// <summary>Version written by the legacy qwen3 extraction pipeline; "2" means programmatic with checks/provenance.</summary>
    public const string LegacyVersion = "1";

    public static readonly IReadOnlyList<string> SupportedVersions = ["1", "2"];
}