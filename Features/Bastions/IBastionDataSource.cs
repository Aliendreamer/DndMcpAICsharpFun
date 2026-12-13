namespace DndMcpAICsharpFun.Features.Bastions;

/// <summary>A prerequisite of a facility. For a focus prerequisite <c>Foci</c> are the accepted foci and <c>AnyFocus</c>
/// accepts any focus; <c>Label</c> is the book's wording (may be empty).</summary>
public sealed record Prerequisite(
    PrerequisiteKind Kind, IReadOnlyList<FocusKind> Foci, bool AnyFocus, string Label);

/// <summary>One option of an order a facility takes. <c>CostFrom</c> names the table the price comes from
/// ("Magic Item Crafting"), else null. <c>Rarities</c> lists the rarities the option may craft (null = any row of the table).</summary>
public sealed record OrderOption(
    BastionOrder Order, string Name, int? MinLevel, int? CostGp, int? Days, string Text, string? CostFrom = null,
    IReadOnlyList<string>? Rarities = null);

/// <summary>A Bastion facility from the book (the 2024 DMG), read from its entity.</summary>
public sealed record FacilityData(
    string Name, FacilityType Type, int Level, IReadOnlyList<Prerequisite> Prerequisites, IReadOnlyList<FacilitySpace> Spaces,
    int Hirelings, IReadOnlyList<BastionOrder> Orders, IReadOnlyList<OrderOption> Options, string Text, string Source, int Page,
    bool AllowMultiple = false);

/// <summary>Special facility slots a contributor of at least <c>Level</c> gives (the last row at or below the level wins).</summary>
public sealed record SlotRow(int Level, int Count);

/// <summary>Gold and days of one build.</summary>
public sealed record GpDays(int Gp, int Days);

/// <summary>Enlarging a basic facility from one space to the next.</summary>
public sealed record EnlargeRow(FacilitySpace From, FacilitySpace To, int Gp, int Days);

/// <summary>One row of the Bastion Events table: rolls <c>From</c> to <c>To</c> (d100).</summary>
public sealed record BastionEvent(int From, int To, string Name, string Text);

/// <summary>The Bastion tables of the book. Empty (<see cref="IsEmpty"/>) when the tables are not in the store.</summary>
public sealed record BastionRules(
    IReadOnlyList<SlotRow> SlotsByLevel,
    IReadOnlyDictionary<FacilitySpace, GpDays> AddCost,
    IReadOnlyList<EnlargeRow> Enlarge,
    IReadOnlyDictionary<string, GpDays> Crafting,
    IReadOnlyList<BastionEvent> Events)
{
    public static readonly BastionRules Empty = new(
        [], new Dictionary<FacilitySpace, GpDays>(), [], new Dictionary<string, GpDays>(), []);

    /// <summary>True when none of the tables was found.</summary>
    public bool IsEmpty => SlotsByLevel.Count == 0 && AddCost.Count == 0 && Enlarge.Count == 0 && Crafting.Count == 0 && Events.Count == 0;
}

/// <summary>Cached Bastion facility and rules data for the engine.</summary>
public interface IBastionDataSource
{
    /// <summary>Every 2024 Bastion facility, basic first then by level and name.</summary>
    Task<IReadOnlyList<FacilityData>> GetFacilitiesAsync(CancellationToken ct);

    /// <summary>The slot, price, crafting and event tables.</summary>
    Task<BastionRules> GetRulesAsync(CancellationToken ct);
}
