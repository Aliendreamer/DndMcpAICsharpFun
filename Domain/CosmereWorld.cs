using System.Text.Json.Serialization;

namespace DndMcpAICsharpFun.Domain;

/// <summary>
/// What a Cosmere book is about, as the admin who added it said. Stored by name on the book row; a D&amp;D book has none.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<CosmereWorld>))]
public enum CosmereWorld
{
    Stormlight,
    Mistborn,
    Both,
}

public static class CosmereWorlds
{
    /// <summary>The name a person reads.</summary>
    public static string Title(this CosmereWorld world) => world == CosmereWorld.Both ? "Both worlds" : world.ToString();

    /// <summary>The names a form or a route may send, for a refusal.</summary>
    public static string Names => string.Join(", ", Enum.GetNames<CosmereWorld>());

    /// <summary>The world of the book's entries: null when the book is about both.</summary>
    public static string? OfEntries(this CosmereWorld? world) =>
        world is CosmereWorld.Stormlight or CosmereWorld.Mistborn ? world.ToString() : null;

    /// <summary>Reads a name; an unknown or empty text, or a number, is refused.</summary>
    public static bool TryParse(string? text, out CosmereWorld world)
    {
        foreach (var value in Enum.GetValues<CosmereWorld>())
        {
            if (string.Equals(value.ToString(), text?.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                world = value;
                return true;
            }
        }

        world = default;
        return false;
    }
}
