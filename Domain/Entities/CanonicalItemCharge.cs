using System.Text.Json.Serialization;

namespace DndMcpAICsharpFun.Domain.Entities;

/// <summary>When an item gets charges back.</summary>
public enum ChargeTime { Dawn }

/// <summary>What happens to an item whose last charge is spent.</summary>
public enum ChargeOutcome { Destroyed, LosesMagic, Changes, Regains }

/// <summary>One thing that can happen at the last charge.</summary>
/// <param name="On">The face of the die that brings it; null when the book asks for no roll.</param>
/// <param name="Regain">Outcome Regains: the dice.</param>
public sealed record ChargeResult(
    [property: JsonRequired] ChargeOutcome Result,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? On = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Regain = null);

/// <summary>The book's rule for the last charge.</summary>
/// <param name="Die">The die the book says to roll (20), or null when it just happens.</param>
public sealed record LastCharge(
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? Die,
    IReadOnlyList<ChargeResult> Outcomes);

/// <summary>The charges of one magic item, as a book file's <c>itemCharges</c> says them.</summary>
/// <param name="Sentences">The book's own sentences that say it.</param>
/// <param name="Regain">Dice ("1d6+1"), "all" or a number; null: nothing comes back.</param>
public sealed record CanonicalItemCharge(
    string EntityId,
    [property: JsonRequired] int Charges,
    IReadOnlyList<string> Sentences,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Regain = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] ChargeTime? When = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] LastCharge? LastCharge = null)
{
    /// <summary>The <see cref="Regain"/> that gives every spent charge back.</summary>
    public const string All = "all";
}