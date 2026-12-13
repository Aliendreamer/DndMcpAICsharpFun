namespace DndMcpAICsharpFun.Features.Bastions;

/// <summary>A prerequisite of a facility. <c>Kind</c> is focus, expertise, fightingStyle or other; <c>Values</c> are
/// the accepted values (focus: arcane, tool, holy, druid, any); <c>Label</c> is the book's wording (may be empty).</summary>
public sealed record Prerequisite(string Kind, IReadOnlyList<string> Values, string Label);

/// <summary>One option of an order a facility takes. <c>CostFrom</c> names the table the price comes from
/// ("Magic Item Crafting"), else null.</summary>
public sealed record OrderOption(
    string Order, string Name, int? MinLevel, int? CostGp, int? Days, string Text, string? CostFrom = null);

/// <summary>A Bastion facility from the book (the 2024 DMG), read from its entity.</summary>
public sealed record FacilityData(
    string Name, string Type, int Level, IReadOnlyList<Prerequisite> Prerequisites, IReadOnlyList<string> Spaces,
    int Hirelings, IReadOnlyList<string> Orders, IReadOnlyList<OrderOption> Options, string Text, string Source, int Page,
    bool AllowMultiple = false);

/// <summary>Special facility slots a contributor of at least <c>Level</c> gives (the last row at or below the level wins).</summary>
public sealed record SlotRow(int Level, int Count);

/// <summary>Gold and days of one build.</summary>
public sealed record GpDays(int Gp, int Days);

/// <summary>Enlarging a basic facility from one space to the next.</summary>
public sealed record EnlargeRow(string From, string To, int Gp, int Days);

/// <summary>One row of the Bastion Events table: rolls <c>From</c> to <c>To</c> (d100).</summary>
public sealed record BastionEvent(int From, int To, string Name, string Text);

/// <summary>The Bastion tables of the book. Empty (<see cref="IsEmpty"/>) when the tables are not in the store.</summary>
public sealed record BastionRules(
    IReadOnlyList<SlotRow> SlotsByLevel,
    IReadOnlyDictionary<string, GpDays> AddCost,
    IReadOnlyList<EnlargeRow> Enlarge,
    IReadOnlyDictionary<string, GpDays> Crafting,
    IReadOnlyList<BastionEvent> Events)
{
    public static readonly BastionRules Empty = new(
        [], new Dictionary<string, GpDays>(), [], new Dictionary<string, GpDays>(), []);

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
