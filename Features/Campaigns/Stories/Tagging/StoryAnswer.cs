using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DndMcpAICsharpFun.Features.Campaigns.Stories.Tagging;

public enum StoryPart { History, Note }

public sealed record AnswerPart(StoryPart Kind, string Title, int From, int To);

public sealed record AnswerFact(int Paragraph, StoryTag Kind, string? Hero, int? Number, string? Words);

/// <summary>The model's answer about one piece: numbers, titles, names and kinds, none of it trusted yet.</summary>
public sealed partial record StoryAnswer(string? Title, IReadOnlyList<AnswerPart> Parts, IReadOnlyList<AnswerFact> Facts)
{
    /// <summary>Reads the JSON, also inside a code fence or after some words; null when there is none with parts.</summary>
    public static StoryAnswer? Read(string? text)
    {
        var s = ThinkBlock().Replace(text ?? "", "");
        var start = s.IndexOf('{');
        var end = s.LastIndexOf('}');
        if (start < 0 || end <= start) return null;
        try
        {
            using var doc = JsonDocument.Parse(s[start..(end + 1)]);
            var root = doc.RootElement;
            if (Prop(root, "parts") is not { ValueKind: JsonValueKind.Array } parts) return null;
            var facts = Prop(root, "facts") is { ValueKind: JsonValueKind.Array } list
                ? list.EnumerateArray().Where(IsObject).Select(Fact).ToList()
                : [];
            return new StoryAnswer(
                Str(root, "title"), parts.EnumerateArray().Where(IsObject).Select(Part).OfType<AnswerPart>().ToList(), facts);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static bool IsObject(JsonElement e) => e.ValueKind == JsonValueKind.Object;

    /// <summary>Only "history" is read by everyone: any other kind is a note. A part with no start is left out.</summary>
    private static AnswerPart? Part(JsonElement e) =>
        Int(e, "from") is { } from
            ? new AnswerPart(
                string.Equals(Str(e, "kind")?.Trim(), "history", StringComparison.OrdinalIgnoreCase)
                    ? StoryPart.History
                    : StoryPart.Note,
                Str(e, "title") ?? "", from, Int(e, "to") ?? from)
            : null;

    private static AnswerFact Fact(JsonElement e) => new(
        Int(e, "paragraph") ?? 0,
        Str(e, "kind")?.Trim().ToLowerInvariant() switch
        {
            "roll" => StoryTag.Roll,
            "hp" => StoryTag.Hp,
            "spent" => StoryTag.Spent,
            "use" => StoryTag.Use,
            "xp" => StoryTag.Xp,
            "treasure" => StoryTag.Treasure,
            _ => StoryTag.Unknown,
        },
        Str(e, "hero"), Int(e, "number"), Str(e, "words"));

    private static JsonElement? Prop(JsonElement o, string name)
    {
        foreach (var p in o.EnumerateObject())
            if (p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) return p.Value;
        return null;
    }

    private static string? Str(JsonElement o, string name) =>
        Prop(o, name) is { ValueKind: JsonValueKind.String } v && !string.IsNullOrWhiteSpace(v.GetString())
            ? v.GetString()
            : null;

    private static int? Int(JsonElement o, string name) => Prop(o, name) switch
    {
        { ValueKind: JsonValueKind.Number } n when n.TryGetInt32(out var i) => i,
        { ValueKind: JsonValueKind.String } s
            when int.TryParse(s.GetString(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var i) => i,
        _ => null,
    };

    [GeneratedRegex(@"<think>.*?</think>", RegexOptions.Singleline | RegexOptions.IgnoreCase)]
    private static partial Regex ThinkBlock();
}