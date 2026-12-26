using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DndMcpAICsharpFun.Features.Campaigns.Stories.Tagging;

public enum StoryPart { History, Note }

public sealed record AnswerPart(StoryPart Kind, string Title, int From, int To);

public sealed record AnswerFact(int Paragraph, StoryTag Kind, string? Hero, int? Number, string? Words);

/// <summary>The model's answer about one piece: numbers, titles, names and kinds, none of it trusted yet.
/// <paramref name="Parts"/> are the model's own parts, then a note for each paragraph it lists as secret.</summary>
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
            return Ranges(parts) is { } ranges && Secrets(root) is { } secrets
                ? new StoryAnswer(Str(root, "title"), [.. ranges, .. secrets], facts)
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static bool IsObject(JsonElement e) => e.ValueKind == JsonValueKind.Object;

    /// <summary>
    /// The parts. Only "history" is read by everyone: any other kind is a note, and a note whose paragraphs can't be told
    /// (no readable "from" and "to") could be about any of them, so then there is no answer at all. A history part that
    /// can't be placed is left out, which makes its paragraphs notes.
    /// </summary>
    private static List<AnswerPart>? Ranges(JsonElement parts)
    {
        var ranges = new List<AnswerPart>();
        foreach (var e in parts.EnumerateArray())
        {
            var history = IsObject(e)
                && string.Equals(Str(e, "kind")?.Trim(), "history", StringComparison.OrdinalIgnoreCase);
            if (IsObject(e) && Int(e, "from") is { } from && (Int(e, "to") ?? (history ? from : null)) is { } to)
            {
                ranges.Add(new AnswerPart(
                    history ? StoryPart.History : StoryPart.Note, Str(e, "title") ?? "", from, to));
            }
            else if (!history)
            {
                return null;
            }
        }

        return ranges;
    }

    /// <summary>
    /// The paragraphs the model lists under "secret", each as a note of its own: a note beats history, so it stays private
    /// also when a history part names it. The list may be left out. One that is not a list, or that holds a secret whose
    /// paragraph can't be told (no readable "paragraph", and not a bare number), means there is no answer at all, as for a
    /// note part. Only the number is read: the model's "why" quotes the secret.
    /// </summary>
    private static List<AnswerPart>? Secrets(JsonElement root)
    {
        var secrets = new List<AnswerPart>();
        if (Prop(root, "secret") is not { } list) return secrets;
        if (list.ValueKind != JsonValueKind.Array) return null;
        foreach (var e in list.EnumerateArray())
        {
            if ((IsObject(e) ? Int(e, "paragraph") : Int(e)) is not { } paragraph) return null;
            secrets.Add(new AnswerPart(StoryPart.Note, "", paragraph, paragraph));
        }

        return secrets;
    }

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

    private static int? Int(JsonElement o, string name) => Prop(o, name) is { } v ? Int(v) : null;

    private static int? Int(JsonElement value) => value switch
    {
        { ValueKind: JsonValueKind.Number } n when n.TryGetInt32(out var i) => i,
        { ValueKind: JsonValueKind.String } s
            when int.TryParse(s.GetString(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var i) => i,
        _ => null,
    };

    [GeneratedRegex(@"<think>.*?</think>", RegexOptions.Singleline | RegexOptions.IgnoreCase)]
    private static partial Regex ThinkBlock();
}