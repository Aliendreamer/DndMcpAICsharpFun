using System.Text.RegularExpressions;

namespace DndMcpAICsharpFun.Features.Cosmere.Search;

/// <summary>Which entries a question names. Pure.</summary>
public static partial class CosmereNames
{
    // Words that only ask: a one-word name among nothing but these is what the question is about.
    private static readonly HashSet<string> Asking =
    [
        .. new[]
        {
            "a", "an", "the", "is", "are", "was", "were", "be", "what", "whats", "which", "who", "how", "when",
            "where", "why", "do", "does", "did", "can", "could", "will", "would", "should", "may", "of", "on", "in",
            "at", "to", "for", "about", "and", "or", "with", "it", "its", "my", "me", "i", "you", "this", "that",
            "tell", "explain", "show", "describe", "give", "list", "find", "work", "works", "mean", "means", "use",
            "uses", "rule", "rules", "please", "there",
        }.Select(Stem),
    ];

    private readonly record struct Word(string Value, bool CapitalInside);

    /// <summary>The entries the question names: longer names first, the one-word names after them.</summary>
    public static IReadOnlyList<CosmereEntry> Find(string question, IReadOnlyList<CosmereEntry> entries, int take)
    {
        var words = Words(question);
        var telling = words.Where(w => !Asking.Contains(w.Value)).Select(w => w.Value).Distinct().ToList();

        // Where the name stands, word for word or, for a longer name, by what is done ("folding wick" for "Fold Wick").
        List<int> Places(string[] name, bool byDoing) =>
        [
            .. Enumerable.Range(0, Math.Max(0, words.Count - name.Length + 1))
                .Where(at => name.Select((w, i) => byDoing ? Done(words[at + i].Value) == Done(w) : words[at + i].Value == w)
                    .All(same => same)),
        ];

        var named = entries
            .Select(e => (Entry: e, Name: Words(e.Record.Name).Select(w => w.Value).ToArray()))
            .Where(x => x.Name.Length > 0)
            .GroupBy(x => string.Join(' ', x.Name), StringComparer.Ordinal)
            .Select(g => (Name: g.First().Name, Entries: g.Select(x => x.Entry).ToList()))
            .Select(n => (n.Name, n.Entries, Exact: Places(n.Name, byDoing: false)))
            .OrderByDescending(n => n.Name.Length)
            .ThenByDescending(n => n.Exact.Count > 0)
            .ThenByDescending(n => n.Name.Sum(w => w.Length))
            .ToList();

        var taken = new List<(int Start, int Length)>();
        var found = new List<CosmereEntry>();
        foreach (var (name, of, exact) in named)
        {
            // A place inside a longer found name is that name's, not this one's; and what is said exactly is no other name.
            var byDoing = exact.Count == 0 && name.Length > 1;
            var places = (byDoing ? Places(name, byDoing: true) : exact)
                .Where(at => !taken.Any(t => (t.Length > name.Length || (byDoing && t.Length == name.Length))
                    && at >= t.Start && at + name.Length <= t.Start + t.Length))
                .ToList();
            var meant = places.Count > 0
                        && (name.Length > 1
                            || telling is [var only] && only == name[0]
                            || places.Any(at => words[at].CapitalInside));
            if (!meant) continue;

            taken.AddRange(places.Select(at => (at, name.Length)));
            found.AddRange(of);
        }

        return [.. found.Take(take)];
    }

    /// <summary>Whether the words of the name stand in the question, one after the other.</summary>
    public static bool Holds(string question, string name)
    {
        var words = Words(question).Select(w => w.Value).ToList();
        var wanted = Words(name).Select(w => w.Value).ToList();
        return wanted.Count > 0
            && Enumerable.Range(0, Math.Max(0, words.Count - wanted.Count + 1))
                .Any(at => words.Skip(at).Take(wanted.Count).SequenceEqual(wanted));
    }

    /// <summary>Whether the question is this name, with nothing else but words that only ask.</summary>
    public static bool IsOnly(string question, string name) =>
        Holds(question, name)
        && Words(question).Select(w => w.Value).Except(Words(name).Select(w => w.Value)).All(Asking.Contains);

    public static int WordsIn(string name) => Words(name).Count;

    public static IReadOnlyList<CosmereEntry> Exactly(string name, IReadOnlyList<CosmereEntry> entries)
    {
        var wanted = Words(name).Select(w => w.Value).ToList();
        return wanted.Count == 0
            ? []
            : [.. entries.Where(e => Words(e.Record.Name).Select(w => w.Value).SequenceEqual(wanted))];
    }

    /// <summary>
    /// The entries whose own text says that who they are about is one of a group the question names. Only for a group
    /// without an entry of its own: nothing else says who is in it.
    /// </summary>
    public static IReadOnlyList<CosmereEntry> MembersOf(string question, IReadOnlyList<CosmereEntry> entries)
    {
        var ownEntry = new Dictionary<string, bool>(StringComparer.Ordinal);
        bool Asked(string group)
        {
            if (!ownEntry.TryGetValue(group, out var has))
                ownEntry[group] = has = !Holds(question, group) || Exactly(group, entries).Count > 0;
            return !has;
        }

        return [.. entries.Where(e => MemberPattern().Matches(e.Record.Text)
            .Any(m => IsAbout(e, e.Record.Text[..m.Index]) && Asked(m.Groups["group"].Value)))];
    }

    // The sentence names the entry's subject, by the first or the last word of its name, before it says "one of".
    private static bool IsAbout(CosmereEntry entry, string before)
    {
        var name = WordPattern().Matches(entry.Record.Name);
        if (name.Count == 0) return false;
        var sentence = before[(before.LastIndexOfAny(['.', '!', '?']) + 1)..];
        return WordPattern().Matches(sentence).Any(w => w.Value == name[0].Value || w.Value == name[^1].Value);
    }

    private static List<Word> Words(string text)
    {
        var words = new List<Word>();
        var end = 0;
        foreach (Match match in WordPattern().Matches(text))
        {
            var startsSentence = words.Count == 0 || text.AsSpan(end, match.Index - end).IndexOfAny(".!?") >= 0;
            var plain = match.Value.Replace("'", "").Replace("’", "").ToLowerInvariant();
            words.Add(new Word(Stem(plain), !startsSentence && char.IsUpper(match.Value[0])));
            end = match.Index + match.Length;
        }
        return words;
    }

    // Only a plural "s": the question and the names are cut alike, so a word that ends in "s" still matches itself.
    private static string Stem(string word) =>
        word.Length > 3 && word[^1] == 's' && word[^2] != 's' ? word[..^1] : word;

    // Four letters or more have to stay: "ring" and "string" are no doing. Not for a one-word name, where the word with
    // "ing" is often a thing of its own.
    private static string Done(string word) => word.Length >= 7 && word.EndsWith("ing", StringComparison.Ordinal) ? word[..^3] : word;

    [GeneratedRegex(@"[\p{L}\p{N}]+(?:['’][\p{L}]+)*")]
    private static partial Regex WordPattern();

    // "one of the Tin Pair", "a ranking member of the Tin Pair": a group's name has two capital words or more.
    [GeneratedRegex(@"\b(?:one|members?)\s+of\s+the\s+(?<group>\p{Lu}[\p{L}-]*(?:\s+(?:of\s+|the\s+)*\p{Lu}[\p{L}-]*)+)")]
    private static partial Regex MemberPattern();
}