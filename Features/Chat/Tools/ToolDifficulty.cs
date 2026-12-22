using DndMcpAICsharpFun.Features.Encounters;

namespace DndMcpAICsharpFun.Features.Chat.Tools;

public static class ToolDifficulty
{
    /// <summary>
    /// Parses a caller-supplied difficulty string (case-insensitive) into a <see cref="Difficulty"/>.
    /// Defaults to <see cref="Difficulty.Medium"/> for anything unrecognized, since build_encounter
    /// requires some target and "Medium" is the least surprising default.
    /// </summary>
    public static Difficulty Parse(string? text) => text?.Trim().ToLowerInvariant() switch
    {
        "trivial" => Difficulty.Trivial,
        "easy" => Difficulty.Easy,
        "hard" => Difficulty.Hard,
        "deadly" => Difficulty.Deadly,
        _ => Difficulty.Medium,
    };
}
