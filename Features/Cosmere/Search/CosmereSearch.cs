using DndMcpAICsharpFun.Features.Embedding;
using DndMcpAICsharpFun.Features.Entities.CanonicalText;
using DndMcpAICsharpFun.Features.Retrieval;

namespace DndMcpAICsharpFun.Features.Cosmere.Search;

/// <param name="AlsoIn">The titles of the other books that print the same entry.</param>
/// <param name="Shown">The entry's text, or the part of a long one that fits the question.</param>
public sealed record CosmereHit(CosmereEntry Entry, IReadOnlyList<string> AlsoIn, string Shown);

/// <summary>Finds entries by the names in a question and by its meaning. The text always comes from the catalog.</summary>
public sealed partial class CosmereSearch(
    ICosmereCatalog catalog,
    ICosmereVectors vectors,
    [FromKeyedServices(EmbeddingServiceKeys.Query)] IEmbeddingService embeddings,
    RerankingService reranking,
    ILogger<CosmereSearch> logger)
{
    private const int Named = 12;
    private const int Meant = 40;
    private const int Given = 6;
    private const int AdventuresGiven = 2;
    private const int PartsRanked = 12;
    private const int PartsGiven = 2;
    private const int MembersGiven = 4;
    private const int ComparedWithTheOtherWorld = 3;
    private const int ShownChars = 2500;
    // Half of all stat blocks are longer than a shown part, and a part can miss the value that is asked for. The same
    // holds for a ready-made hero's sheet and a chapter's summary.
    private const int WholeChars = 5000;
    private const int AskedChars = 400;
    private const string Hero = "hero";
    private static readonly string[] WholeKinds = ["stat-block", Hero, "summary"];
    private const string Table = "table";

    private sealed record Found(CosmereEntry Entry, TextPiece Best);

    /// <summary>
    /// The kind and the world are the model's guess: half of the places are for entries that fit it, and the others go to
    /// the best of all, so that a wrong guess hides nothing. An adventure's entries are looked for apart from the main
    /// books', so an admin gets what a player gets, and theirs besides.
    /// </summary>
    /// <param name="question">The model's search words.</param>
    /// <param name="asked">What the player asked, or nothing.</param>
    public async Task<IReadOnlyList<CosmereHit>> SearchAsync(
        string question, string? kind, string? world, string asked, CancellationToken ct)
    {
        bool Fits(CosmereEntry e) =>
            (kind is null || e.Record.Kind == kind) && (world is null || e.World is null || e.World == world);

        var visible = CosmereCatalog.Searchable(await catalog.AllAsync(ct));
        var titles = visible.Where(e => e.IsAdventure).Select(e => e.Book).Distinct()
            .Where(t => CosmereNames.Holds(question, t) || CosmereNames.Holds(asked, t)).ToHashSet();
        // Of entries with one name, a main book's stands first, unless the question names the adventure.
        int Standing(CosmereEntry e) => !e.IsAdventure ? 1 : titles.Contains(e.Book) ? 0 : 2;
        var all = visible.OrderBy(Standing).ToList();

        // The words of a title name the book, not a section of another one that is called the same.
        var said = titles.Where(t => CosmereNames.Holds(question, t)).ToList();
        if (said.Any(t => CosmereNames.IsOnly(question, t))) said.Clear();
        // Nor does the section that opens the book and is called like it, when something of the book is asked for.
        bool IsTheTitle(CosmereEntry e) =>
            said.Any(t => CosmereNames.Holds(t, e.Record.Name)
                || (t == e.Book && e.Record.Place.Count == 0 && CosmereNames.Holds(e.Record.Name, t)
                    && !CosmereNames.IsOnly(question, e.Record.Name)));
        List<CosmereEntry> NamedIn(string words, Func<CosmereEntry, bool> counts) =>
        [
            .. CosmereNames.Find(words, [.. all.OrderBy(Standing).ThenByDescending(Fits)], all.Count)
                .Where(e => counts(e) && !IsTheTitle(e))
                .Take(Named)
                .Select(e => InWorld(e, world, all)),
        ];

        // One word can be a name or just a word: that both the model and the player say it makes it the name.
        var saidByBoth = NamedIn(
            asked, e => CosmereNames.WordsIn(e.Record.Name) == 1 && CosmereNames.Holds(question, e.Record.Name));
        var byName = NamedIn(question, _ => true).Concat(saidByBoth).DistinctBy(e => e.Record.Id).ToList();
        var longest = byName.FirstOrDefault(e => CosmereNames.WordsIn(e.Record.Name) > 1);
        var first = longest ?? saidByBoth.FirstOrDefault() ?? byName.FirstOrDefault();
        question = WithWhatWasAsked(question, asked);
        var members = CosmereNames.MembersOf(question, all).Except(byName).ToList();
        var adventureMeant = titles.Count > 0 || first is { IsAdventure: true }
            || (members.Count > 0 && members.All(m => m.IsAdventure));

        var parts = longest is null ? [] : PartsOf(longest, all);
        var candidates = byName
            .Concat(parts)
            .Concat(members)
            .Concat((await ByMeaningAsync(question, kind, world, all, adventureMeant, ct)).Select(e => InWorld(e, world, all)))
            .DistinctBy(Identity)
            .ToList();

        var ranked = await RankAsync(question, candidates, ct);
        // The entry that is named is never ranked away, and stands first: what does not fit an answer is left out from
        // the end. Of several with one short name, the one that fits the question best.
        var shortNames = saidByBoth.Count == 0
            ? []
            : CosmereNames.Exactly(saidByBoth[0].Record.Name, saidByBoth).Select(Identity).ToHashSet(StringComparer.Ordinal);
        var pinned = longest ?? ranked.FirstOrDefault(r => shortNames.Contains(Identity(r.Entry)))?.Entry;
        var memberIds = members.Select(Identity).ToHashSet(StringComparer.Ordinal);
        var open = ranked.Where(r =>
            (adventureMeant || !r.Entry.IsAdventure) && !memberIds.Contains(Identity(r.Entry))).ToList();
        var taken = open.Where(r => Fits(r.Entry)).Take(Given / 2).Concat(open)
            .Distinct(ReferenceEqualityComparer.Instance).Take(Given)
            .ToHashSet(ReferenceEqualityComparer.Instance);
        var chosen = open.Where(taken.Contains).ToList();

        if (pinned is not null)
        {
            var named = ranked.First(r => Identity(r.Entry) == Identity(pinned));
            chosen.RemoveAll(c => Identity(c.Entry) == Identity(named.Entry));
            if (chosen.Count == Given) chosen.RemoveAt(Given - 1);
            chosen.Insert(0, named);
        }

        if (world is null) AddTheOtherWorlds(chosen, all);

        // What comes along takes no one's place: the whole of the opponent, hero or summary that is named, the section
        // around the table that is, the parts of the section that is, the members of the group that is (one entry for each), and the best
        // of the adventures when none was asked for.
        var whole = first is null
            ? null
            : CosmereNames.Exactly(first.Record.Name, byName).Where(e => WholeKinds.Contains(e.Record.Kind))
                .MinBy(e => Array.IndexOf(WholeKinds, e.Record.Kind));
        // A hero's name is a person and no word that only happens to be a name, whatever longer name is said beside it.
        whole ??= byName.FirstOrDefault(e => e.Record.Kind == Hero);
        var partIds = parts.Select(Identity).ToHashSet(StringComparer.Ordinal);
        AddBehindTheFirst(chosen,
        [
            .. ranked.Where(r => whole is not null && Identity(r.Entry) == Identity(whole)),
            .. SectionAround(pinned, all).Select(e =>
                ranked.FirstOrDefault(r => Identity(r.Entry) == Identity(e)) ?? new Found(e, new TextPiece(0, ""))),
            .. ranked.Where(r => partIds.Contains(Identity(r.Entry))).Take(PartsGiven),
            .. ranked.Where(r => memberIds.Contains(Identity(r.Entry)))
                .DistinctBy(r => r.Entry.Record.Name, StringComparer.OrdinalIgnoreCase).Take(MembersGiven),
        ]);
        if (!adventureMeant)
        {
            chosen.AddRange(ranked
                .Where(r => r.Entry.IsAdventure && !memberIds.Contains(Identity(r.Entry))).Take(AdventuresGiven));
        }

        var copies = all.ToLookup(Identity);
        return [.. chosen.Select(c => new CosmereHit(
            c.Entry,
            [.. copies[Identity(c.Entry)].Select(e => e.Book).Where(b => b != c.Entry.Book).Distinct()],
            EntityTextPieces.Window(
                c.Entry.Text, c.Best,
                whole is not null && Identity(c.Entry) == Identity(whole) ? WholeChars : ShownChars)))];
    }

    // The model shortens a question to a name or two and drops what is wanted of it; its words say what "it" is in a
    // follow-up. So both are searched, and of a pasted page only the start: the reranker reads the entry behind it.
    private static string WithWhatWasAsked(string words, string asked)
    {
        var start = asked.Length > AskedChars ? asked[..AskedChars] : asked;
        return string.IsNullOrWhiteSpace(asked) || words.Equals(asked, StringComparison.OrdinalIgnoreCase)
            ? words
            : $"{words}. {start}";
    }

    // A table's rows seldom say how to use it: the section it stands in does.
    private static IEnumerable<CosmereEntry> SectionAround(CosmereEntry? table, IReadOnlyList<CosmereEntry> all) =>
        table is not { Record.Kind: Table }
            ? []
            : all.Where(e => e.Slug == table.Slug
                && table.Record.Place.SequenceEqual([.. e.Record.Place, e.Record.Name])).Take(1);

    // The sections and tables right under this one, as the book has them.
    private static List<CosmereEntry> PartsOf(CosmereEntry section, IReadOnlyList<CosmereEntry> all)
    {
        string[] place = [.. section.Record.Place, section.Record.Name];
        return [.. all.Where(e => e.Slug == section.Slug && e.Record.Place.SequenceEqual(place)).Take(PartsRanked)];
    }

    private static void AddBehindTheFirst(List<Found> chosen, IReadOnlyList<Found> along)
    {
        var first = chosen.FirstOrDefault();
        List<Found> added = [.. along.Where(a => first is null || Identity(a.Entry) != Identity(first.Entry))];
        var ids = added.Select(a => Identity(a.Entry)).ToHashSet(StringComparer.Ordinal);
        chosen.RemoveAll(c => ids.Contains(Identity(c.Entry)));
        chosen.InsertRange(Math.Min(1, chosen.Count), added);
    }

    // By meaning of the words, off the caller's thread: the model runs where it is asked, and the caller can be a
    // page. A failing one leaves the candidates in the order they were found.
    private async Task<IReadOnlyList<Found>> RankAsync(
        string question, IReadOnlyList<CosmereEntry> candidates, CancellationToken ct)
    {
        try
        {
            var ranked = await Task.Run(
                () => reranking.RerankByPieceAsync(question, candidates, e => e.Text, candidates.Count, ct), ct);
            return [.. ranked.Select(r => new Found(r.Candidate, r.Best))];
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            LogNotRanked(logger, ex.GetType().Name);
            return [.. candidates.Select(c => new Found(c, EntityTextPieces.Split(c.Text)[0]))];
        }
    }

    /// <summary>
    /// Two entries with the same identity are one rule printed twice: kind, name, text and fields. Where a book says
    /// to look and what stands beside are its own, and a price is a price under either name.
    /// </summary>
    internal static string Identity(CosmereEntry entry) => string.Join('\n',
    [
        entry.Record.Kind,
        entry.Record.Name.ToUpperInvariant(),
        .. entry.Record.Fields.EnumerateObject()
            .Where(f => f.Name is not ("pages" or "see" or "asides"))
            .Select(f => $"{(f.Name == "purchasePrice" ? "price" : f.Name)}: {CosmereText.FieldText(f.Value)}")
            .Order(StringComparer.Ordinal),
        entry.Record.Text,
    ]);

    private static bool SameName(CosmereEntry one, CosmereEntry other) =>
        one.Record.Kind == other.Record.Kind
        && string.Equals(one.Record.Name, other.Record.Name, StringComparison.OrdinalIgnoreCase);

    // Where several worlds have an entry of this name, the one of the asked world.
    private static CosmereEntry InWorld(CosmereEntry entry, string? world, IReadOnlyList<CosmereEntry> all) =>
        world is null || entry.World is null || entry.World == world
            ? entry
            : all.FirstOrDefault(e => e.World == world && SameName(e, entry)) ?? entry;

    // A rule of the same name that another world prints differently stands beside, so none passes for all.
    private static void AddTheOtherWorlds(List<Found> chosen, IReadOnlyList<CosmereEntry> all)
    {
        foreach (var first in chosen.Take(ComparedWithTheOtherWorld).ToList())
        {
            // An adventure's texts share only their headings with another book.
            if (first.Entry.World is not { } own || first.Entry.IsAdventure) continue;
            var others = all.Where(e => e.World is not null && e.World != own && !e.IsAdventure
                && SameName(e, first.Entry)
                && Identity(e) != Identity(first.Entry)).DistinctBy(e => e.World).ToList();
            foreach (var other in others)
            {
                if (chosen.Any(c => Identity(c.Entry) == Identity(other))) continue;
                chosen.Insert(chosen.IndexOf(first) + 1, new Found(other, new TextPiece(0, "")));
            }
        }
    }

    private async Task<IReadOnlyList<CosmereEntry>> ByMeaningAsync(
        string question, string? kind, string? world, IReadOnlyList<CosmereEntry> all, bool adventureMeant,
        CancellationToken ct)
    {
        // Only the books of what the asker may see: a hidden book would take places, and with none there is nothing to ask.
        string[] slugs = [.. all.Select(e => e.Slug).Distinct()];
        if (slugs.Length == 0) return [];
        try
        {
            var vector = (await embeddings.EmbedAsync([question], ct))[0];
            // As many candidates with a guess as without one: ranking them is the slow step.
            IReadOnlyList<string> ids = kind is null && world is null
                ? await vectors.SearchAsync(vector, slugs, null, null, false, Meant, ct)
                :
                [
                    .. await vectors.SearchAsync(vector, slugs, kind, world, false, Meant / 2, ct),
                    .. await vectors.SearchAsync(vector, slugs, null, null, false, Meant / 2, ct),
                ];
            if (all.Any(e => e.IsAdventure))
            {
                var ofAdventures = await vectors.SearchAsync(
                    vector, slugs, null, null, true, adventureMeant ? Meant / 2 : Meant / 4, ct);
                ids = adventureMeant ? [.. ofAdventures, .. ids] : [.. ids, .. ofAdventures];
            }
            var byId = all.DistinctBy(e => e.Record.Id).ToDictionary(e => e.Record.Id, StringComparer.Ordinal);
            // The vectors may be behind the books: an id the catalog doesn't know is dropped.
            return [.. ids.Where(byId.ContainsKey).Select(id => byId[id])];
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            LogByNamesOnly(logger, ex.GetType().Name);
            return [];
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The Cosmere results could not be ranked ({Error})")]
    private static partial void LogNotRanked(ILogger logger, string error);

    [LoggerMessage(Level = LogLevel.Warning, Message = "The Cosmere search by meaning failed ({Error}); names only")]
    private static partial void LogByNamesOnly(ILogger logger, string error);
}