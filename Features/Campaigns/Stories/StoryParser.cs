using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace DndMcpAICsharpFun.Features.Campaigns.Stories;

public enum StoryTag { Session, With, History, Note, Roll, Fight, Fighters, Round, End, Hp, Spent, Use, Xp, Treasure, Unknown }

/// <summary>A tag line and the lines up to the next one. <paramref name="Line"/> is 1-based, <paramref name="Head"/> is the
/// rest of the tag line (the whole line for an unknown tag).</summary>
public sealed record StoryBlock(StoryTag Tag, int Line, string Head, string Body);

/// <summary><paramref name="Before"/> is the text above the first tag.</summary>
public sealed record Story(IReadOnlyList<StoryBlock> Blocks, string Before);

public sealed record SessionHead(DateOnly? Date, string Title);

public sealed record RollHead(string Subject, int? Total);

/// <summary>Cuts a tagged story into blocks. A tag is a '#' and a letter at the start of a line.</summary>
public static class StoryParser
{
    private static readonly Dictionary<string, StoryTag> Tags = new(StringComparer.OrdinalIgnoreCase)
    {
        ["session"] = StoryTag.Session,
        ["with"] = StoryTag.With,
        ["history"] = StoryTag.History,
        ["note"] = StoryTag.Note,
        ["roll"] = StoryTag.Roll,
        ["fight"] = StoryTag.Fight,
        ["fighters"] = StoryTag.Fighters,
        ["round"] = StoryTag.Round,
        ["end"] = StoryTag.End,
        ["hp"] = StoryTag.Hp,
        ["spent"] = StoryTag.Spent,
        ["use"] = StoryTag.Use,
        ["xp"] = StoryTag.Xp,
        ["treasure"] = StoryTag.Treasure,
    };

    public static Story Parse(string text)
    {
        var lines = Lines(text);
        var starts = Enumerable.Range(0, lines.Length)
            .Where(i => lines[i].Length > 1 && lines[i][0] == '#' && char.IsLetter(lines[i][1]))
            .ToList();
        var blocks = new List<StoryBlock>(starts.Count);
        for (var n = 0; n < starts.Count; n++)
        {
            var at = starts[n];
            var next = n + 1 < starts.Count ? starts[n + 1] : lines.Length;
            var line = lines[at][1..];
            var word = line.TakeWhile(c => !char.IsWhiteSpace(c)).Count();
            var tag = Tags.GetValueOrDefault(line[..word], StoryTag.Unknown);
            blocks.Add(new StoryBlock(
                tag,
                at + 1,
                // A mistyped tag is named whole, so the preview can show it.
                tag == StoryTag.Unknown ? lines[at].TrimEnd() : line[word..].Trim(),
                Join(lines[(at + 1)..next])));
        }

        return new Story(blocks, Join(lines[..(starts.Count > 0 ? starts[0] : lines.Length)]));
    }

    public static bool IsLater(StoryTag tag) => tag is >= StoryTag.Fight and <= StoryTag.Treasure;

    public static SessionHead ReadSession(string head)
    {
        var parts = head.Trim().Split((char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries);
        return parts.Length > 0
            && DateOnly.TryParseExact(parts[0], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
                ? new SessionHead(date, parts.Length > 1 ? parts[1].Trim() : "")
                : new SessionHead(null, head.Trim());
    }

    public static IReadOnlyList<string> ReadNames(string head) =>
        head.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

    public static RollHead ReadRoll(string head)
    {
        var text = head.Trim();
        var cut = text.Length;
        while (cut > 0 && !char.IsWhiteSpace(text[cut - 1]))
            cut--;
        return int.TryParse(text[cut..], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var total)
            ? new RollHead(text[..cut].TrimEnd(), total)
            : new RollHead(text, null);
    }

    public static string Hash(string text) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(Join(Lines(text)))));

    private static string[] Lines(string text) => text.ReplaceLineEndings("\n").Split('\n');

    /// <summary>The lines as one text, without the blank ones at either end.</summary>
    private static string Join(string[] lines)
    {
        var from = 0;
        var to = lines.Length;
        while (from < to && string.IsNullOrWhiteSpace(lines[from]))
            from++;
        while (to > from && string.IsNullOrWhiteSpace(lines[to - 1]))
            to--;
        return string.Join('\n', lines[from..to]);
    }
}