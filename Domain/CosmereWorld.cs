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

    /// <summary>More than one world: its entries claim none and fit any.</summary>
    Several,
}

public static class CosmereWorlds
{
    /// <summary>The worlds as the chat's tools name them to the model: a new world is added here too.</summary>
    public const string Choices = $"{nameof(CosmereWorld.Stormlight)} or {nameof(CosmereWorld.Mistborn)}";

    /// <summary>The worlds an entry can be of.</summary>
    public static IReadOnlyList<string> OfOne { get; } =
        [.. Enum.GetValues<CosmereWorld>().Where(w => w != CosmereWorld.Several).Select(w => w.ToString())];

    /// <summary>The eras a campaign in this world can be played in; empty when its books know none.</summary>
    public static IReadOnlyList<int> Eras(this CosmereWorld world) => world == CosmereWorld.Mistborn ? [1, 2] : [];

    /// <summary>The books a new campaign in this world starts with, by the slugs their titles give.</summary>
    public static IReadOnlyList<string> CoreBooks(this CosmereWorld world)
    {
        var name = world.ToString().ToLowerInvariant();
        return [$"{name}-handbook", $"{name}-world-guide"];
    }

    /// <summary>The name a person reads.</summary>
    public static string Title(this CosmereWorld world) =>
        world == CosmereWorld.Several ? "More than one world" : world.ToString();

    /// <summary>The names a form or a route may send, for a refusal.</summary>
    public static string Names => string.Join(", ", Enum.GetNames<CosmereWorld>());

    /// <summary>The world of the book's entries: null when the book is about more than one.</summary>
    public static string? OfEntries(this CosmereWorld? world) => world is null or CosmereWorld.Several ? null : world.ToString();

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