using System.Collections.Concurrent;
using System.Text.RegularExpressions;

namespace DndMcpAICsharpFun.Features.Entities.CanonicalText;

/// <summary>
/// Finds a class or subclass feature inside the long text of its entry, in every form the books print a feature
/// heading: its own line ("Flurry of Blows\nImmediately after…", 2014), a run-in heading ("Flurry of Blows. You can…",
/// 2024), after a level ("Level 6: Aura of Protection\nYou radiate…"), or with the line break lost ("…modifier Flurry of
/// Blows Immediately…"). A mention in a sentence ("your Flurry of Blows, you can") and a level-table row
/// ("6th +3 Aura of Protection") are not headings.
/// </summary>
public static class FeatureSections
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(1);
    private static readonly ConcurrentDictionary<string, Regex> HeadingPatterns = new(StringComparer.Ordinal);

    // A line that opens a feature, of any name: "Level 6:", or one to five capitalised words (small words allowed
    // between) closed by a line break + capital or by ". "/": " + capital. A wrapped prose line ("Bonus Action as a")
    // continues in lower case and is not one.
    private static readonly Regex AnyHeading = new(
        @"^(?:Level\s*[\dlI]+:|\p{Lu}[\p{L}'’-]*(?:[ ](?:of|the|and|a|to|in|on|for|with|\p{Lu}[\p{L}'’-]*)){0,4}(?:[ ]*\n\p{Lu}|[.:] \p{Lu}))",
        RegexOptions.Multiline | RegexOptions.CultureInvariant, Timeout);

    private static Regex Pattern(string name)
    {
        var words = name.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
            .SelectMany(w => Regex.Split(w, @"\W+")).Where(w => w.Length > 0).Select(Regex.Escape);
        var joined = string.Join(@"\W+", words);
        return HeadingPatterns.GetOrAdd(joined, j => new Regex(
            $@"(?im:^(?:level\s*[\dlI]+:\s*)?{j})(?-i:\n\p{{Lu}}|[.:] \p{{Lu}}|[ ]\p{{Lu}}\p{{Ll}})" +
            $@"|(?i:\b{j})(?-i: \p{{Lu}}\p{{Ll}})",
            RegexOptions.CultureInvariant, Timeout));
    }

    /// <summary>True when the text prints the feature as a heading (not a mere mention).</summary>
    public static bool Heads(string text, string name) =>
        !string.IsNullOrWhiteSpace(name) && Pattern(name).IsMatch(text);

    /// <summary>
    /// The feature's section: its heading through the text before the next heading of any feature, at most
    /// <paramref name="maxChars"/> characters (cut at a sentence end when there is one); null when the text does not head it.
    /// </summary>
    public static string? Section(string text, string name, int maxChars = 1500)
    {
        if (string.IsNullOrWhiteSpace(name)) return null;
        var m = Pattern(name).Match(text);
        if (!m.Success) return null;
        var start = m.Index;
        // The next heading starts a later line than the one the feature's heading sits on.
        var nl = text.IndexOf('\n', start);
        var end = text.Length;
        if (nl >= 0)
        {
            var next = AnyHeading.Match(text, nl + 1);
            // Match(text, startat) lets ^ match at startat only when it is a line start; nl + 1 is one.
            if (next.Success) end = next.Index;
        }
        var section = text[start..end].TrimEnd();
        if (section.Length <= maxChars) return section;
        var cut = section.LastIndexOfAny(['.', '!', '?'], maxChars - 1);
        return cut >= maxChars / 2 ? section[..(cut + 1)] : section[..maxChars].TrimEnd();
    }
}
