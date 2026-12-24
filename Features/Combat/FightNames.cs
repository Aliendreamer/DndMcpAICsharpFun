namespace DndMcpAICsharpFun.Features.Combat;

/// <summary>The name a fight gets when nobody types one.</summary>
public static class FightNames
{
    public const string Default = "New fight";

    /// <summary>
    /// The name of a fight started from an encounter. Players see a fight's name, so a hidden encounter's name (which says
    /// what is coming) is never used.
    /// </summary>
    public static string ForEncounter(string? name, bool hidden) =>
        hidden || string.IsNullOrWhiteSpace(name) ? Default : name.Trim();
}
