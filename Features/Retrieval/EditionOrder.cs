using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Retrieval;

/// <summary>Edition helpers: the year a <see cref="DndVersion"/> is shown as, and parsing it back.</summary>
public static class EditionOrder
{
    /// <summary>"2014" or "2024".</summary>
    public static string Year(DndVersion edition) => edition == DndVersion.Edition2024 ? "2024" : "2014";

    /// <summary>Accepts "2014", "2024", "Edition2014", "Edition2024" in any case; null otherwise.</summary>
    public static DndVersion? Parse(string? value) => value?.Trim().ToLowerInvariant() switch
    {
        "2014" or "edition2014" => DndVersion.Edition2014,
        "2024" or "edition2024" => DndVersion.Edition2024,
        _ => null,
    };
}
