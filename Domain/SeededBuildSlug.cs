namespace DndMcpAICsharpFun.Domain;

/// <summary>A starting-list build short name the seeder has handled, so an admin's delete or rename sticks.</summary>
public sealed class SeededBuildSlug
{
    public string Slug { get; set; } = "";
    public DateTimeOffset SeededAt { get; set; }

    /// <summary>When the seeder filled this build's per-level picks; null until it has.</summary>
    public DateTimeOffset? PicksSeededAt { get; set; }

    /// <summary>When the seeder filled this build's ability order; null until it has.</summary>
    public DateTimeOffset? AbilityOrderSeededAt { get; set; }
}