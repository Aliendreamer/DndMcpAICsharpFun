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
    private const int ComparedWithTheOtherWorld = 3;
    private const int ShownChars = 2500;

    private sealed record Found(CosmereEntry Entry, TextPiece Best);

    /// <summary>
    /// The kind and the world are the model's guess: half of the places are for entries that fit it, and the others go to
    /// the best of all, so that a wrong guess hides nothing.
    /// </summary>
    public async Task<IReadOnlyList<CosmereHit>> SearchAsync(
        string question, string? kind, string? world, CancellationToken ct)
    {
        bool Fits(CosmereEntry e) =>
            (kind is null || e.Record.Kind == kind) && (world is null || e.World is null || e.World == world);

        var all = CosmereCatalog.Searchable(await catalog.AllAsync(ct));
        var byName = CosmereNames.Find(question, [.. all.OrderByDescending(Fits)], Named)
            .Select(e => InWorld(e, world, all))
            .ToList();
        var candidates = byName
            .Concat((await ByMeaningAsync(question, kind, world, all, ct)).Select(e => InWorld(e, world, all)))
            .DistinctBy(Identity)
            .ToList();

        var ranked = await RankAsync(question, candidates, ct);
        var taken = ranked.Where(r => Fits(r.Entry)).Take(Given / 2).Concat(ranked)
            .Distinct(ReferenceEqualityComparer.Instance).Take(Given)
            .ToHashSet(ReferenceEqualityComparer.Instance);
        var chosen = ranked.Where(taken.Contains).ToList();

        // The entry the question names with the most words is never ranked away, and stands first: what does not fit
        // an answer is left out from the end.
        if (byName.Count > 0 && CosmereNames.WordsIn(byName[0].Record.Name) > 1)
        {
            var named = ranked.First(r => Identity(r.Entry) == Identity(byName[0]));
            chosen.RemoveAll(c => Identity(c.Entry) == Identity(named.Entry));
            if (chosen.Count == Given) chosen.RemoveAt(Given - 1);
            chosen.Insert(0, named);
        }

        if (world is null) AddTheOtherWorlds(chosen, all);

        var copies = all.ToLookup(Identity);
        return [.. chosen.Select(c => new CosmereHit(
            c.Entry,
            [.. copies[Identity(c.Entry)].Select(e => e.Book).Where(b => b != c.Entry.Book).Distinct()],
            EntityTextPieces.Window(c.Entry.Text, c.Best, ShownChars)))];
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
            if (first.Entry.World is not { } own) continue;
            var others = all.Where(e => e.World is not null && e.World != own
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
        string question, string? kind, string? world, IReadOnlyList<CosmereEntry> all, CancellationToken ct)
    {
        // Only the books of what the asker may see: a hidden book would take places, and with none there is nothing to ask.
        string[] slugs = [.. all.Select(e => e.Slug).Distinct()];
        if (slugs.Length == 0) return [];
        try
        {
            var vector = (await embeddings.EmbedAsync([question], ct))[0];
            // As many candidates with a guess as without one: ranking them is the slow step.
            IReadOnlyList<string> ids = kind is null && world is null
                ? await vectors.SearchAsync(vector, slugs, null, null, Meant, ct)
                :
                [
                    .. await vectors.SearchAsync(vector, slugs, kind, world, Meant / 2, ct),
                    .. await vectors.SearchAsync(vector, slugs, null, null, Meant / 2, ct),
                ];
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