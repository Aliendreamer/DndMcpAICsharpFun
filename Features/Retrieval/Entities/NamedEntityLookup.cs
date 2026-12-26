using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.Entities.CanonicalText;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.VectorStore.Entities;

namespace DndMcpAICsharpFun.Features.Retrieval.Entities;

/// <summary>
/// A named-entity match: the entity's rank, and the feature phrase it heads in its text (null for a name match or a
/// mention). <paramref name="Mention"/>: the entry only prints the phrase inside a run of capitalised words, neither
/// as its name nor as a heading ("What Quirk Does It Have?" for "what does it cost").
/// </summary>
public sealed record NamedMatch(string Id, int Rank, string? Heading, bool Mention = false);

/// <summary>
/// Finds the entities a question names: by the entity's own name ("Gloom Stalker") or by a feature inside its text
/// ("Flurry of Blows" in the monk). Vector search misses these when the rest of the question reads like something
/// else; the found entities join the search's candidates. The books decide what is a name (a name, or a phrase
/// printed capitalised); the question and the names compare in one normal form (lower case, single spaces), so
/// "flurry of blows" and "Flurry of Blows" find the same. Built from the store on first use, rebuilt when stale.
/// </summary>
public sealed partial class NamedEntityLookup : IBookVersions
{
    private readonly Func<CancellationToken, Task<IReadOnlyList<EntitySearchHit>>> _scrollAll;
    private readonly ILogger<NamedEntityLookup> _logger;
    private readonly TimeProvider _time;

    // The store is scoped; this cache lives for the app, so each rebuild reads it from a scope of its own.
    public NamedEntityLookup(IServiceScopeFactory scopes, ILogger<NamedEntityLookup> logger, TimeProvider time)
        : this(async ct =>
        {
            using var scope = scopes.CreateScope();
            return await scope.ServiceProvider.GetRequiredService<IEntityVectorStore>().ScrollAllAsync(ct);
        }, logger, time)
    { }

    internal NamedEntityLookup(IEntityVectorStore store, ILogger<NamedEntityLookup> logger, TimeProvider time)
        : this(store.ScrollAllAsync, logger, time) { }

    private NamedEntityLookup(
        Func<CancellationToken, Task<IReadOnlyList<EntitySearchHit>>> scrollAll, ILogger<NamedEntityLookup> logger, TimeProvider time)
    {
        _scrollAll = scrollAll;
        _logger = logger;
        _time = time;
    }

    private static readonly TimeSpan MaxAge = TimeSpan.FromMinutes(30);
    // A phrase in more entities than this names nothing in particular.
    private const int MaxTextMatches = 6;
    private const int MaxPhraseWords = 5;
    // How many holders of one phrase the index keeps, so the entries that head a common phrase are not lost to the cap.
    private const int MaxIndexedHolders = 40;

    private readonly SemaphoreSlim _gate = new(1, 1);
    private Snapshot? _snapshot;

    private sealed record Entry(string Id, string Raw, string SourceBook, string Name);
    private sealed record Snapshot(
        ILookup<string, Entry> ByName, ILookup<string, Entry> ByWordName,
        IReadOnlyDictionary<string, List<Entry>> ByPhrase, IReadOnlyDictionary<string, List<Entry>> ByHeadingWord,
        IReadOnlyList<(Entry Entry, string Text)> Holders, IReadOnlyDictionary<string, Entry> ById,
        ILookup<string, Entry> ByAnyName, IReadOnlyDictionary<DndVersion, NamedRules> Rules, DateTimeOffset BuiltAt);

    // FindAsync ranks a name match 1000 plus the name's length; mentions rank below.
    private const int NameRank = 1000;

    // The kind is the id's second segment; a race and its subrace are one family (a subrace in one book is a race in another).
    private static string KindFamily(string id)
    {
        var kind = id.Split('.') is [_, var k, ..] ? k : "";
        return kind is "race" or "subrace" ? "race" : kind;
    }

    // Two texts of one name are different versions below this similarity.
    private const double SameTextF1 = 0.9;

    /// <summary>
    /// The first named thing of the question (as the named-entity backstop reads it: rule and lore sections
    /// dropped, the strongest name tier only) that two or more books print with texts that differ, one version
    /// per book, first by rank; empty when there is none.
    /// </summary>
    public async Task<IReadOnlyList<EntityVersion>> VersionsAsync(string question, CancellationToken ct)
    {
        var found = await FindAsync(question, null, ct, oneWordHeadings: false);
        // Only name matches (rank 1000 and up) count; a mention inside another entity's text names nothing.
        var kept = found.Where(f => f.NameLength >= NameRank && f.Id.Split('.') is not [_, "rule" or "lore", ..]).ToList();
        if (kept.Count == 0) return [];
        var top = kept[0].NameLength;
        var snap = await GetAsync(ct);
        var entries = kept.Where(f => f.NameLength == top)
            .Select(f => snap.ById.GetValueOrDefault(f.Id)).OfType<Entry>()
            .Where(e => BookMentions.Resolve(e.SourceBook) is not null).ToList();
        // One thing is one name of one kind: the Druid class and the Druid monster are not versions of each other.
        foreach (var group in entries.GroupBy(e => (Normal(e.Name), KindFamily(e.Id))))
        {
            var perBook = group.GroupBy(e => BookMentions.Resolve(e.SourceBook)!.Key, StringComparer.OrdinalIgnoreCase)
                .Select(g => g.First()).ToList();
            if (perBook.Count < 2) continue;
            var differ = perBook.Any(a => perBook.Any(b => !ReferenceEquals(a, b) && TextMatch.TokenF1(a.Raw, b.Raw) < SameTextF1));
            if (differ) return [.. perBook.Select(e => new EntityVersion(e.Id, e.Name, e.SourceBook))];
        }
        return [];
    }

    Task<IReadOnlyList<EntityVersion>> IBookVersions.FindAsync(string question, CancellationToken ct) =>
        VersionsAsync(question, ct);

    /// <summary>A whole entity text no longer than this may stand in for a prose excerpt cut from it.</summary>
    public const int MaxHolderChars = 4000;
    // The excerpt's opening that must appear in the entity; shorter openings match too much.
    private const int ProbeChars = 120;
    private const int MinProbeChars = 40;

    /// <summary>
    /// The text of the shortest entity of one of the books (up to <see cref="MaxHolderChars"/>) that holds the
    /// opening of a prose excerpt, or null. Prose blocks lose tables (Travel Pace) that the entity text keeps.
    /// </summary>
    public async Task<string?> HolderTextAsync(string excerpt, IReadOnlyCollection<string> sourceBooks, CancellationToken ct)
    {
        var probe = Normal(excerpt);
        if (probe.Length < MinProbeChars) return null;
        if (probe.Length > ProbeChars)
        {
            var cut = probe.LastIndexOf(' ', ProbeChars);
            probe = probe[..(cut >= MinProbeChars ? cut : ProbeChars)];
        }
        var snap = await GetAsync(ct);
        return snap.Holders
            .Where(h => sourceBooks.Contains(h.Entry.SourceBook, StringComparer.OrdinalIgnoreCase)
                && h.Text.Contains(probe, StringComparison.Ordinal))
            .Select(h => h.Entry.Raw)
            .OrderBy(t => t.Length)
            .FirstOrDefault();
    }

    /// <summary>Every entry whose name is <paramref name="name"/> (in normal form), with its book: the same thing in each edition.</summary>
    public async Task<IReadOnlyList<(string Id, string SourceBook)>> ByNameAsync(string name, CancellationToken ct) =>
        [.. (await GetAsync(ct)).ByAnyName[Normal(name)].Select(e => (e.Id, e.SourceBook))];

    /// <summary>
    /// The ids the query names, with the length of the naming phrase; a whole-name match first. Without
    /// <paramref name="mentions"/>, entries that only mention a phrase of the query are left out.
    /// </summary>
    public async Task<IReadOnlyList<(string Id, int NameLength)>> FindAsync(
        string query, string? sourceBook, CancellationToken ct, bool oneWordHeadings = true, bool mentions = true) =>
        [.. (await FindMatchesAsync(query, sourceBook, ct, oneWordHeadings)).Where(m => mentions || !m.Mention)
            .Select(m => (m.Id, m.Rank))];

    /// <summary>
    /// Like <see cref="FindAsync"/>, with the phrase that the entry heads as a feature (<see cref="NamedMatch.Heading"/>);
    /// null for a name match or a mere mention.
    /// </summary>
    public async Task<IReadOnlyList<NamedMatch>> FindMatchesAsync(
        string query, string? sourceBook, CancellationToken ct, bool oneWordHeadings = true)
    {
        var phrases = Phrases(query);
        var words = CapitalisedWords(query);
        if (phrases.Count == 0 && words.Count == 0) return [];
        var snap = await GetAsync(ct);
        var bookNames = sourceBook is null ? null : BookCatalog.StoredNames(sourceBook);
        bool InBook(Entry e) => bookNames is null || bookNames.Contains(e.SourceBook, StringComparer.OrdinalIgnoreCase);
        // The book is the model's guess: a name or feature it does not hold ("Samurai" or "Devour Intellect" with
        // PHB) is found in the book that does.
        IEnumerable<Entry> Named(IEnumerable<Entry> all) { var inBook = all.Where(InBook).ToList(); return inBook.Count > 0 ? inBook : all; }

        var found = new Dictionary<string, (int Rank, string? Heading, bool Mention)>(StringComparer.Ordinal);
        void Keep(string id, int rank, string? heading = null, bool mention = false)
        {
            if (!found.TryGetValue(id, out var old) || rank > old.Rank) found[id] = (rank, heading, mention);
        }
        foreach (var phrase in phrases)
        {
            foreach (var e in Named(snap.ByName[phrase])) Keep(e.Id, NameRank + phrase.Length);
            // A fragment ("flurry of", "of protection") is no feature name: it would match another feature.
            if (!FeatureSections.IsFeaturePhrase(phrase)) continue;
            // A rules term ("hit points": the Hit Points rule) is no feature, though every class heads a section with
            // it ("drops to 0 hit points" added the Sorcerer's Hit Points section to a Disintegrate answer).
            if (snap.ByName[phrase].Any(e => IsRuleTerm(e.Id))) continue;
            if (!snap.ByPhrase.TryGetValue(phrase, out var holders)) continue;
            // A common feature ("flurry of blows": both monks and the subclasses that mention it) is held by more
            // entries than name it; the ones that head it are still the answer when they are few.
            var headed = holders.Count > MaxTextMatches ? holders.Where(h => FeatureSections.Heads(h.Raw, phrase)).ToList() : holders;
            if (headed.Count > MaxTextMatches) continue;
            // The entry that heads the feature outranks those that only mention it ("your Flurry of Blows").
            foreach (var e in Named(headed))
            {
                var heads = FeatureSections.Heads(e.Raw, phrase);
                Keep(e.Id, phrase.Length + (heads ? 1 : 0), heads ? phrase : null, mention: !heads);
            }
        }
        // One word names too much in lower case ("fire", "level"); written capitalised it names a thing:
        // "Samurai" the subclass, "Indomitable" the feature that heads a paragraph of the fighter.
        foreach (var word in words)
        {
            var byName = snap.ByWordName[word].ToList();
            if (byName.Count <= MaxTextMatches) foreach (var e in Named(byName)) Keep(e.Id, NameRank + word.Length);
            if (oneWordHeadings && snap.ByHeadingWord.TryGetValue(word, out var heads) && heads.Count <= MaxTextMatches)
                foreach (var e in Named(heads)) Keep(e.Id, word.Length + 1);
        }
        return [.. found.OrderByDescending(kv => kv.Value.Rank)
            .Select(kv => new NamedMatch(kv.Key, kv.Value.Rank, kv.Value.Heading, kv.Value.Mention))];
    }

    /// <summary>The id of the most specific rule of the edition's Player's Handbook that the question names
    /// ("concentrating": Concentration), or null. A word that belongs to the name of a thing or feature the question
    /// names does not count.</summary>
    public async Task<string?> RuleIdAsync(string question, DndVersion edition, CancellationToken ct)
    {
        var snap = await GetAsync(ct);
        var names = Phrases(question).Where(p =>
            snap.ByName[p].Any(e => !IsRuleTerm(e.Id) && !IsLore(e.Id))
            || (FeatureSections.IsFeaturePhrase(p) && !snap.ByName[p].Any()
                && snap.ByPhrase.TryGetValue(p, out var holders) && holders.Any(h => FeatureSections.Heads(h.Raw, p))));
        return snap.Rules[edition].Find(question, names);
    }

    /// <summary>The query's words written with a capital, of four letters or more, in normal form.</summary>
    internal static IReadOnlyList<string> CapitalisedWords(string query) =>
        [.. CapitalisedWord().Matches(query).Select(m => Normal(m.Value)).Distinct(StringComparer.Ordinal)];

    [GeneratedRegex(@"(?<![\p{L}'’-])\p{Lu}[\p{L}'’-]{3,}")]
    private static partial Regex CapitalisedWord();

    /// <summary>The one-word headings a text prints: a paragraph opened by a single word and a full stop
    /// ("Indomitable. Beginning at 9th level…"), at a line start or after a sentence (lost line breaks),
    /// or a stat-block feature as stored, indented before a colon ("  Wail (1/Day): The banshee…").</summary>
    /// <summary>The id is a Rule's or a Condition's ("phb14.rule.hit-points").</summary>
    private static bool IsRuleTerm(string id) => id.Split('.') is [_, "rule" or "condition", ..];

    private static bool IsLore(string id) => id.Split('.') is [_, "lore", ..];

    internal static IEnumerable<string> HeadingWords(string text) =>
        HeadingWord().Matches(text).Select(m => Normal(m.Groups["w"].Value)).Distinct(StringComparer.Ordinal);

    [GeneratedRegex(
        @"(?:^|[.!?]\s+)(?<w>\p{Lu}[\p{L}'’-]{3,})(?: \([^)\n]*\))?\.\s+\p{Lu}" +
        @"|^[ ]{2,}(?<w>\p{Lu}[\p{L}'’-]{3,})(?: \([^)\n]*\))?: ",
        RegexOptions.Multiline)]
    private static partial Regex HeadingWord();

    /// <summary>Every run of two to five words of the question, in normal form, longest first.</summary>
    public static IReadOnlyList<string> Phrases(string query)
    {
        var words = Normal(query).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var phrases = new List<string>();
        for (var n = Math.Min(MaxPhraseWords, words.Length); n >= 2; n--)
            for (var i = 0; i + n <= words.Length; i++)
                phrases.Add(string.Join(' ', words, i, n));
        return [.. phrases.Distinct(StringComparer.Ordinal)];
    }

    /// <summary>The names a text prints: runs of capitalised words (with of/the/and between them), and every
    /// part of a run that starts and ends on a capitalised word — "Flurry of Blows Immediately" holds "Flurry of Blows".</summary>
    internal static IEnumerable<string> PrintedNames(string text)
    {
        foreach (Match run in CapitalisedRun().Matches(text))
        {
            var words = run.Value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            for (var i = 0; i < words.Length; i++)
            {
                if (!char.IsUpper(words[i][0])) continue;
                for (var j = i + 1; j < Math.Min(words.Length, i + MaxPhraseWords); j++)
                    if (char.IsUpper(words[j][0]))
                        yield return Normal(string.Join(' ', words[i..(j + 1)]));
            }
        }
    }

    [GeneratedRegex(@"\b[A-Z][\p{L}'’-]*(?:[ \n]+(?:of|the|and|[A-Z][\p{L}'’-]*))+")]
    private static partial Regex CapitalisedRun();

    [GeneratedRegex(@"[^\p{L}\p{N}]+")]
    private static partial Regex NonWord();

    // Lower case, every run of punctuation and space one space: "Ki-Empowered Strikes" and OCR line breaks compare.
    internal static string Normal(string s) => NonWord().Replace(s.ToLowerInvariant(), " ").Trim();

    private async Task<Snapshot> GetAsync(CancellationToken ct)
    {
        if (_snapshot is { } ready)
        {
            // An old one still answers: building it takes seconds, which no question should wait for.
            if (_time.GetUtcNow() - ready.BuiltAt >= MaxAge) StartRefresh();
            return ready;
        }
        return await BuildAsync(ct);
    }

    private int _refreshing;

    /// <summary>The last rebuild in the background, so a test can wait for it.</summary>
    internal Task Refresh { get; private set; } = Task.CompletedTask;

    private void StartRefresh()
    {
        if (Interlocked.CompareExchange(ref _refreshing, 1, 0) != 0) return;
        // Not part of the question that happened to start it: neither its trace nor its user.
        using (ExecutionContext.SuppressFlow())
            Refresh = Task.Run(async () =>
            {
                try
                {
                    await BuildAsync(CancellationToken.None);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "The named-entity lookup could not be rebuilt; the old one stays in use");
                }
                finally
                {
                    Volatile.Write(ref _refreshing, 0);
                }
            });
    }

    private async Task<Snapshot> BuildAsync(CancellationToken ct)
    {
        await _gate.WaitAsync(ct);
        try
        {
            if (_snapshot is { } s && _time.GetUtcNow() - s.BuiltAt < MaxAge) return s;
            var all = await _scrollAll(ct);
            var byName = new List<(string Name, Entry Entry)>();
            var byWordName = new List<(string Name, Entry Entry)>();
            var byPhrase = new Dictionary<string, List<Entry>>(StringComparer.Ordinal);
            var byHeadingWord = new Dictionary<string, List<Entry>>(StringComparer.Ordinal);
            var holders = new List<(Entry, string)>();
            var byId = new Dictionary<string, Entry>(StringComparer.Ordinal);
            static void Add(Dictionary<string, List<Entry>> index, string key, Entry e)
            {
                if (!index.TryGetValue(key, out var list)) index[key] = list = [];
                // Past the cap the key names nothing in particular; the heads of a common feature are among the first.
                if (list.Count <= MaxIndexedHolders) list.Add(e);
            }
            foreach (var h in all)
            {
                var e = new Entry(h.Envelope.Id, h.Envelope.CanonicalText, h.Envelope.SourceBook, h.Envelope.Name);
                byId[e.Id] = e;
                if (e.Raw.Length <= MaxHolderChars) holders.Add((e, Normal(e.Raw)));
                var name = Normal(h.Envelope.Name);
                if (name.Contains(' ')) byName.Add((name, e));
                // A one-word Rule or Lore title is a topic ("Fire", "Cover"), not a thing the question names.
                else if (h.Envelope.Type is not (EntityType.Rule or EntityType.Lore)) byWordName.Add((name, e));
                foreach (var phrase in PrintedNames(h.Envelope.CanonicalText).Distinct(StringComparer.Ordinal))
                    Add(byPhrase, phrase, e);
                if (h.Envelope.Type is not (EntityType.Rule or EntityType.Lore))
                    foreach (var word in HeadingWords(h.Envelope.CanonicalText)) Add(byHeadingWord, word, e);
            }
            var byAnyName = byId.Values.ToLookup(e => Normal(e.Name), StringComparer.Ordinal);
            NamedRules RulesOf(string handbook) => new(
                [.. all.Select(h => h.Envelope)
                    .Where(e => e.Type is EntityType.Rule or EntityType.Condition
                        && string.Equals(e.SourceBook, handbook, StringComparison.OrdinalIgnoreCase))
                    .Select(e => (e.Id, e.Name, e.Type, e.CanonicalText))],
                name => byAnyName[name].Any(e => !IsRuleTerm(e.Id) && !IsLore(e.Id)));
            _snapshot = new Snapshot(byName.ToLookup(x => x.Name, x => x.Entry, StringComparer.Ordinal),
                byWordName.ToLookup(x => x.Name, x => x.Entry, StringComparer.Ordinal), byPhrase, byHeadingWord,
                holders, byId, byAnyName,
                new Dictionary<DndVersion, NamedRules>
                {
                    [DndVersion.Edition2014] = RulesOf("PHB"),
                    [DndVersion.Edition2024] = RulesOf("XPHB"),
                },
                _time.GetUtcNow());
            _logger.LogInformation("Named-entity lookup built: {Count} entities, {Phrases} printed names",
                all.Count, byPhrase.Count);
            return _snapshot;
        }
        finally { _gate.Release(); }
    }
}