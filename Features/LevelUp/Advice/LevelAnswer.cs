using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DndMcpAICsharpFun.Features.LevelUp.Advice;

/// <summary>The model's JSON, also inside a code fence or after some words; nothing of it is trusted yet, and an answer
/// that can't be read gives nothing.</summary>
public static partial class LevelAnswer
{
    /// <summary>{"picks":{"key":["name"]}}: what it says for each choice.</summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<string>> Picks(string? text) =>
        Read(text, "picks", value => value.ValueKind switch
        {
            JsonValueKind.String => [value.GetString()!],
            JsonValueKind.Array => [.. value.EnumerateArray()
                .Where(e => e.ValueKind == JsonValueKind.String).Select(e => e.GetString()!)],
            _ => (IReadOnlyList<string>?)null,
        });

    /// <summary>{"classes":{"5":"name"}}: the class it says for each level.</summary>
    public static IReadOnlyDictionary<int, string> Classes(string? text) =>
        Read(text, "classes", value => value.ValueKind == JsonValueKind.String ? value.GetString() : null)
            .Where(c => int.TryParse(c.Key, CultureInfo.InvariantCulture, out _))
            .ToDictionary(c => int.Parse(c.Key, CultureInfo.InvariantCulture), c => c.Value);

    private static Dictionary<string, T> Read<T>(string? text, string property, Func<JsonElement, T?> read)
        where T : class
    {
        var found = new Dictionary<string, T>(StringComparer.Ordinal);
        var s = ThinkBlock().Replace(text ?? "", "");
        var start = s.IndexOf('{');
        var end = s.LastIndexOf('}');
        if (start < 0 || end <= start) return found;
        try
        {
            using var doc = JsonDocument.Parse(s[start..(end + 1)]);
            if (doc.RootElement.TryGetProperty(property, out var map) && map.ValueKind == JsonValueKind.Object)
                foreach (var entry in map.EnumerateObject())
                    if (read(entry.Value) is { } value) found[entry.Name] = value;
        }
        catch (JsonException)
        {
            // Not JSON: nothing was said.
        }

        return found;
    }

    [GeneratedRegex(@"<think>.*?</think>", RegexOptions.Singleline | RegexOptions.IgnoreCase)]
    private static partial Regex ThinkBlock();
}
