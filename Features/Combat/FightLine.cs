using System.Text.Json;
using System.Text.Json.Serialization;

namespace DndMcpAICsharpFun.Features.Combat;

/// <summary>What one line of a fight's round says happened. Stored by name, so never rename one.</summary>
public enum FightLineKind { Hurt, Healed, Down, Dies, Stable, SaveMade, SaveFailed, Gains, Loses, Joins, Leaves, Missed, Text }

/// <summary>A fighter as it was named when the line was made; no id for one that has no row (a fight from a story).</summary>
public sealed record FightLineName(long? Id, string Name, string? PlayerName, bool Hidden, bool IsPlayer);

/// <summary>
/// One thing that happened in a fight. It holds the DM's values (amounts on monsters, hidden fighters): only
/// <c>FightLineTexts</c> turns it into words. <paramref name="Turn"/> is the fighter whose turn it was;
/// <paramref name="By"/> (who hit) and <paramref name="Text"/> only come from a story.
/// </summary>
public sealed record FightLine(
    int Seq, int Round, FightLineKind Kind, FightLineName? Turn, FightLineName? Who, int? Amount = null,
    Condition? Condition = null, string? Text = null, FightLineName? By = null, bool DmOnly = false);

/// <summary>The stored form of a fight's lines (<c>Combats.LinesJson</c>), enums by name.</summary>
public static class FightLineJson
{
    private static readonly JsonSerializerOptions Options = new()
    {
        Converters = { new JsonStringEnumConverter(namingPolicy: null, allowIntegerValues: false) },
        // A line without who or when would come back as an empty one, and could then be shown to players.
        RespectRequiredConstructorParameters = true,
    };

    public static string Write(IReadOnlyList<FightLine> lines) => JsonSerializer.Serialize(lines, Options);

    /// <summary>What can't be read is an empty list, never an exception: a fight must still open and end.</summary>
    public static IReadOnlyList<FightLine> Read(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return [];
        try
        {
            var lines = JsonSerializer.Deserialize<List<FightLine?>>(json, Options);
            return lines is null || lines.Contains(null) ? [] : [.. lines.Select(l => l!)];
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException)
        {
            return [];
        }
    }
}
