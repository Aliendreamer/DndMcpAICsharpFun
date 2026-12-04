using System.Text.RegularExpressions;

namespace DndMcpAICsharpFun.Features.Entities.CanonicalText;

/// <summary>
/// Finds a class or subclass feature inside the long text of its entry, in every form the books print a feature
/// heading: its own line ("Flurry of Blows\nImmediately after…", 2014), a run-in heading ("Flurry of Blows. You can…",
/// 2024), after a level ("Level 6: Aura of Protection\nYou radiate…"), or with the line break lost ("…modifier Flurry of
/// Blows Immediately…", as the store holds the 2014 monk). A mention in a sentence ("your Flurry of Blows, you can") and
/// a level-table row ("6th +3 Aura of Protection") are not headings.
/// </summary>
public static class FeatureSections
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(1);

    private static readonly HashSet<string> SmallWords = new(StringComparer.OrdinalIgnoreCase)
        { "of", "the", "and", "a", "an", "to", "in", "on", "for", "with", "or", "at", "by" };

    /// <summary>
    /// False for a phrase that starts or ends on a small word ("flurry of", "of protection"): a fragment of a
    /// feature name, not a name; it would match another feature ("Flurry of Healing and Harm").
    /// </summary>
    public static bool IsFeaturePhrase(string phrase)
    {
        var words = Regex.Split(phrase.Trim(), @"\W+").Where(w => w.Length > 0).ToList();
        return words.Count > 0 && !SmallWords.Contains(words[0]) && !SmallWords.Contains(words[^1]);
    }

    // A line that opens a feature, of any name: "Level 6:", or one to five capitalised words (small words allowed
    // between) closed by a line break + capital or by ". "/": " + capital. A wrapped prose line ("Bonus Action as a")
    // continues in lower case and is not one.
    private static readonly Regex AnyHeading = new(
        @"^(?:Level\s*[\dlI]+:|\p{Lu}[\p{L}'’-]*(?:[ ](?:of|the|and|a|an|to|in|on|for|with|\p{Lu}[\p{L}'’-]*)){0,4}(?:[ ]*\n\p{Lu}|[.:] \p{Lu}))",
        RegexOptions.Multiline | RegexOptions.CultureInvariant, Timeout);

    // A heading whose line break was lost, after the end of a sentence: two to five capitalised words (small words
    // allowed between, none at the ends) and a capitalised sentence start ("… bonus action. Patient Defense You can").
    private static readonly Regex InlineHeading = new(
        @"(?<=[.!?]\s+)\p{Lu}[\p{L}'’-]*(?:[ ](?:(?:of|the|and|a|an|to|in|on|for|with)[ ])*\p{Lu}[\p{L}'’-]*){1,4}(?=[ ]\p{Lu}\p{Ll})",
        RegexOptions.CultureInvariant, Timeout);

    // The patterns are cheap to build and the names come from model queries: nothing is cached.
    private static Regex Pattern(string name)
    {
        var words = name.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
            .SelectMany(w => Regex.Split(w, @"\W+")).Where(w => w.Length > 0).Select(Regex.Escape);
        var joined = string.Join(@"\W+", words);
        return new Regex(
            $@"(?<![\p{{L}}\p{{N}}])(?<lvl>(?i:level\s*[\dlI]+:\s*))?(?<h>(?i:{joined}))(?=\n\p{{Lu}}|[.:] \p{{Lu}}|[ ]\p{{Lu}}\p{{Ll}})",
            RegexOptions.CultureInvariant, Timeout);
    }

    private static bool LineStart(string text, int at) => at == 0 || text[at - 1] == '\n';

    private static bool AfterSentenceEnd(string text, int at)
    {
        var i = at - 1;
        if (i < 0 || !char.IsWhiteSpace(text[i])) return false;
        while (i >= 0 && char.IsWhiteSpace(text[i])) i--;
        return i >= 0 && text[i] is '.' or '!' or '?';
    }

    // Printed in title case: every word but the small ones starts with a capital.
    private static bool TitleCase(string heading) =>
        Regex.Split(heading, @"\W+").Where(w => w.Length > 0 && !SmallWords.Contains(w)).All(w => char.IsUpper(w[0]));

    /// <summary>The first match that is a heading: on a line of its own, after a level, after a sentence, or printed in title case before a capitalised sentence start.</summary>
    private static Match? Find(string text, string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return null;
        var m = Pattern(name).Match(text);
        while (m.Success)
        {
            var h = m.Groups["h"];
            var lead = m.Groups["lvl"].Success ? m.Groups["lvl"].Index : h.Index;
            var ok = LineStart(text, lead) || AfterSentenceEnd(text, h.Index)
                || (text[h.Index + h.Length] == ' ' && TitleCase(h.Value));
            if (ok) return m;
            m = m.NextMatch();
        }
        return null;
    }

    /// <summary>True when the text prints the feature as a heading (not a mere mention).</summary>
    public static bool Heads(string text, string name) => Find(text, name) is not null;


    /// <summary>
    /// When the line at <paramref name="at"/> is the title of a table the text since <paramref name="from"/> names
    /// ("… shown in the Beast Shapes table"), where the table's rows start: past the title and its header row.
    /// </summary>
    private static int? TableTitle(string text, int from, int at)
    {
        var lineEnd = text.IndexOf('\n', at);
        if (lineEnd < 0) return null;
        var title = text[at..lineEnd].Trim();
        if (title.Length == 0 || !text[from..at].Contains(title + " table", StringComparison.OrdinalIgnoreCase)) return null;
        var headerEnd = text.IndexOf('\n', lineEnd + 1);
        return headerEnd < 0 ? text.Length : headerEnd + 1;
    }


    /// <summary>
    /// The leading words of a run-in heading that the text since <paramref name="from"/> names as a table
    /// ("Beast Shapes" of "Beast Shapes Level", after "… shown in the Beast Shapes table"); null when none is.
    /// </summary>
    private static string? NamedTableTitle(string text, int from, Match heading)
    {
        var before = text[from..heading.Index];
        var words = heading.Value.Split(' ');
        for (var n = words.Length; n >= 1; n--)
        {
            var title = string.Join(' ', words[..n]);
            if (before.Contains(title + " table", StringComparison.OrdinalIgnoreCase)) return title;
        }
        return null;
    }

    /// <summary>The feature's name as printed in a sentence, across a line break or in any case.</summary>
    private static Regex Mention(string name)
    {
        var words = Regex.Split(name, @"\W+").Where(w => w.Length > 0).Select(Regex.Escape);
        return new Regex($@"(?<![\p{{L}}\p{{N}}])(?i:{string.Join(@"\W+", words)})(?![\p{{L}}\p{{N}}])",
            RegexOptions.CultureInvariant, Timeout);
    }

    private static readonly Regex LevelRow = new(@"^Level\s*[\dlI]+:", RegexOptions.CultureInvariant, Timeout);

    /// <summary>At most this many later features that change the asked one come with its section.</summary>
    private const int MaxChanges = 2;

    /// <summary>
    /// Later features, each on its own line, whose text names the feature: they change it ("Font of Inspiration …
    /// you regain all of your expended uses of Bardic Inspiration when you finish a short or long rest").
    /// </summary>
    private static string Changes(string text, int from, Regex ownName)
    {
        if (from >= text.Length) return "";
        var found = new List<string>();
        var heading = AnyHeading.Match(text, from);
        while (heading.Success && found.Count < MaxChanges)
        {
            var next = heading.Index + 1 < text.Length ? AnyHeading.Match(text, heading.Index + 1) : Match.Empty;
            var body = text[heading.Index..(next.Success ? next.Index : text.Length)].TrimEnd();
            var nameAt = ownName.Match(body);
            // A level row ("Level 6: … features: Aura of Protection") lists the feature; it does not change it.
            if (nameAt.Success && nameAt.Index > 0 && !LevelRow.IsMatch(body)) found.Add(body);
            heading = next;
        }
        return found.Count == 0 ? "" : "\n…\n" + string.Join("\n…\n", found);
    }

    // Prose again after a table's cells: a capitalised word and six lower-case words ("You can stay in a beast shape").
    private static readonly Regex ProseRun = new(
        @"(?<=\s)\p{Lu}[\p{L}'’-]*(?:[ ]\p{Ll}[\p{L}'’-]*){6}", RegexOptions.CultureInvariant, Timeout);

    /// <summary>
    /// The feature's section: its heading through the text before the next heading of any feature, at most
    /// <paramref name="maxChars"/> characters (cut at a sentence end when there is one); null when the text does not head it.
    /// </summary>
    public static string? Section(string text, string name, int maxChars = 1500)
    {
        if (Find(text, name) is not { } m) return null;
        var start = m.Index;
        var headEnd = m.Groups["h"].Index + m.Groups["h"].Length;
        var end = text.Length;
        var inlineFrom = headEnd;   // past a named table's title and header row, whose "Max. CR" reads like a run-in heading
        // The next heading starts a later line than the one the feature's heading sits on...
        var nl = text.IndexOf('\n', start);
        if (nl >= 0)
        {
            // Match(text, startat) lets ^ match at startat only when it is a line start; nl + 1 is one.
            var next = AnyHeading.Match(text, nl + 1);
            // A title the feature names as its table ("as shown in the Beast Shapes table") belongs to it, and so does
            // the table's header row under it ("Level Max. CR Limitations Example").
            while (next.Success && TableTitle(text, start, next.Index) is { } rowsFrom)
            {
                inlineFrom = Math.Max(inlineFrom, rowsFrom);
                next = rowsFrom < text.Length ? AnyHeading.Match(text, rowsFrom) : Match.Empty;
            }
            if (next.Success) end = next.Index;
        }
        // ...or sits in the same line when its line break was lost, after a sentence end.
        var inline = InlineHeading.Match(text, Math.Min(inlineFrom, text.Length));
        var ownName = Mention(name);
        while (inline.Success && inline.Index < end)
        {
            // A sentence that names the feature itself ("… fails. Once the Bardic Inspiration die is rolled") is not
            // a run-in heading ("Once the Bardic").
            var reach = Math.Min(text.Length, inline.Index + inline.Length + name.Length + 2);
            if (ownName.IsMatch(text[inline.Index..reach]))
            {
                inline = InlineHeading.Match(text, inline.Index + inline.Length);
                continue;
            }
            // A named table's title joined into the paragraph ("speed. Beast Shapes Level Max. CR …"): its header and
            // rows run on until prose resumes ("You can stay in a beast shape …").
            if (NamedTableTitle(text, start, inline) is not { } title) { end = inline.Index; break; }
            var prose = ProseRun.Match(text, inline.Index + title.Length);
            if (!prose.Success) break;
            inline = InlineHeading.Match(text, prose.Index);
        }
        var section = text[start..end].TrimEnd() + Changes(text, end, ownName);
        if (section.Length <= maxChars) return section;
        var cut = section.LastIndexOfAny(['.', '!', '?'], maxChars - 1);
        return cut >= maxChars / 2 ? section[..(cut + 1)] : section[..maxChars].TrimEnd();
    }
}
