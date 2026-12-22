using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.LevelUp.Choices;

/// <param name="Cap">The highest score this increase can reach.</param>
internal sealed record AbilityIncrease(string Key, int Amount, int Cap, string Source = "");

/// <summary>The sheet being rebuilt at one level, and what the replay collects from its picks.</summary>
internal sealed class ApplyContext
{
    public required CharacterSheet Sheet { get; init; }

    /// <summary>The class taking this level, already raised to it.</summary>
    public required ClassLevel ClassLevel { get; init; }

    /// <summary>The character level.</summary>
    public required int Level { get; init; }

    public required DndVersion Edition { get; init; }

    /// <summary>Ability increases by character level; added to the scores after the last level.</summary>
    public required List<(int Level, AbilityIncrease Inc)> Increases { get; init; }

    public required List<string> FeatsTaken { get; init; }

    public required List<DroppedChoice> Dropped { get; init; }

    /// <summary>The edition as a reason names its books.</summary>
    public string Books => Edition == DndVersion.Edition2024 ? "2024" : "2014";

    /// <summary>Where a pick came from, as features say it ("Fighter 3").</summary>
    public string Source => $"{ClassLevel.Class} {ClassLevel.Level}";
}
