namespace DndMcpAICsharpFun.Features.Campaigns.Stories.Tagging;

/// <summary><paramref name="First"/> is the number of the first paragraph, counted from 1 through the whole text.</summary>
public sealed record StoryPiece(int First, IReadOnlyList<string> Paragraphs);

/// <summary>
/// Cuts a story into numbered paragraphs and those into pieces small enough for one question to the model. A paragraph
/// keeps its line ends and the blank lines after it, so the paragraphs together are the text, character for character.
/// </summary>
public static class StoryPieces
{
    public const int PieceMax = 6_000;

    public static IReadOnlyList<StoryPiece> Cut(string text)
    {
        var pieces = new List<StoryPiece>();
        var piece = new List<string>();
        var size = 0;
        var first = 1;
        foreach (var paragraph in Paragraphs(text).SelectMany(Short))
        {
            if (size + paragraph.Length > PieceMax && piece.Count > 0)
            {
                pieces.Add(new StoryPiece(first, piece));
                first += piece.Count;
                piece = [];
                size = 0;
            }

            piece.Add(paragraph);
            size += paragraph.Length;
        }

        if (piece.Count > 0) pieces.Add(new StoryPiece(first, piece));
        return pieces;
    }

    /// <summary>A blank line ends a paragraph; in a text without blank lines, every line is one.</summary>
    private static List<string> Paragraphs(string text)
    {
        var lines = Lines(text).ToList();
        var written = lines.FindIndex(l => !string.IsNullOrWhiteSpace(l));
        var last = lines.FindLastIndex(l => !string.IsNullOrWhiteSpace(l));
        if (written < 0) return text.Length == 0 ? [] : [text];
        var spaced = lines.Skip(written).Take(last - written).Any(string.IsNullOrWhiteSpace);

        var paragraphs = new List<string>();
        var from = 0;
        for (var i = written + 1; i <= last; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]) || (spaced && !string.IsNullOrWhiteSpace(lines[i - 1]))) continue;
            paragraphs.Add(string.Concat(lines[from..i]));
            from = i;
        }

        paragraphs.Add(string.Concat(lines[from..]));
        return paragraphs;
    }

    /// <summary>The lines of the text, each with its line end.</summary>
    private static IEnumerable<string> Lines(string text)
    {
        var from = 0;
        while (from < text.Length)
        {
            var end = text.IndexOf('\n', from);
            var to = end < 0 ? text.Length : end + 1;
            yield return text[from..to];
            from = to;
        }
    }

    /// <summary>A paragraph too long for one piece, cut after a line, else after a sentence, else between words.</summary>
    private static IEnumerable<string> Short(string paragraph)
    {
        var from = 0;
        while (paragraph.Length - from > PieceMax)
        {
            var window = paragraph.AsSpan(from, PieceMax);
            var cut = window.LastIndexOf('\n') + 1;
            if (cut == 0) cut = AfterSentence(window);
            if (cut == 0) cut = window.LastIndexOf(' ') + 1;
            if (cut == 0) cut = char.IsHighSurrogate(window[^1]) ? PieceMax - 1 : PieceMax;
            yield return paragraph.Substring(from, cut);
            from += cut;
        }

        yield return paragraph[from..];
    }

    private static int AfterSentence(ReadOnlySpan<char> window)
    {
        for (var i = window.Length - 2; i > 0; i--)
        {
            if (window[i + 1] == ' ' && window[i] is '.' or '!' or '?') return i + 2;
        }

        return 0;
    }
}