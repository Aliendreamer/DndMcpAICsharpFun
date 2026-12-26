using System.Text.Json.Serialization;

namespace DndMcpAICsharpFun.Domain;

/// <summary>The game a registered book belongs to. Stored by name on the book row.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<GameSystem>))]
public enum GameSystem
{
    [JsonStringEnumMemberName(GameSystems.DndName)]
    Dnd,

    [JsonStringEnumMemberName(GameSystems.CosmereName)]
    Cosmere,
}

/// <summary>The one place a game's wire name (routes, forms, the book extractor) and its shown name stand.</summary>
public static class GameSystems
{
    public const string DndName = "dnd";
    public const string CosmereName = "cosmere";

    public static string WireName(this GameSystem game) => game switch
    {
        GameSystem.Dnd => DndName,
        GameSystem.Cosmere => CosmereName,
        _ => throw new ArgumentOutOfRangeException(nameof(game), game, "Unknown game."),
    };

    /// <summary>The name a person reads.</summary>
    public static string Title(this GameSystem game) => game switch
    {
        GameSystem.Dnd => "D&D",
        GameSystem.Cosmere => "Cosmere",
        _ => throw new ArgumentOutOfRangeException(nameof(game), game, "Unknown game."),
    };

    /// <summary>Reads a wire name; an unknown or empty text is refused, never taken for another game.</summary>
    public static bool TryParse(string? text, out GameSystem game)
    {
        foreach (var value in Enum.GetValues<GameSystem>())
        {
            if (string.Equals(value.WireName(), text?.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                game = value;
                return true;
            }
        }

        game = default;
        return false;
    }
}
