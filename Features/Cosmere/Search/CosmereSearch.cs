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

    public async Task<IReadOnlyList<CosmereHit>> SearchAsync(
        string question, string? kind, string? world, CancellationToken ct)
    {
        var all = (await catalog.AllAsync(ct)).Where(e => CosmereText.IsSearchable(e.Record)).ToList();
        var asked = all
            .Where(e => (kind is null || e.Record.Kind == kind) && (world is null || e.World == world))
            .ToList();
        var byName = CosmereNames.Find(question, asked, Named);
        var candidates = byName
            .Concat(await ByMeaningAsync(question, kind, world, asked, ct))
            .DistinctBy(Identity)
            .ToList();

        var ranked = await reranking.RerankByPieceAsync(question, candidates, e => e.Text, candidates.Count, ct);
        var chosen = ranked.Take(Given).Select(r => new Found(r.Candidate, r.Best)).ToList();

        // The entry the question names with the most words is never ranked away.
        if (byName.Count > 0 && CosmereNames.WordsIn(byName[0].Record.Name) > 1
            && chosen.All(c => Identity(c.Entry) != Identity(byName[0])))
        {
            var kept = ranked.First(r => Identity(r.Candidate) == Identity(byName[0]));
            if (chosen.Count == Given) chosen.RemoveAt(Given - 1);
            chosen.Add(new Found(kept.Candidate, kept.Best));
        }

        if (world is null) AddTheOtherWorld(chosen, all);

        var copies = all.ToLookup(Identity);
        return [.. chosen.Select(c => new CosmereHit(
            c.Entry,
            [.. copies[Identity(c.Entry)].Select(e => e.Book).Where(b => b != c.Entry.Book).Distinct()],
            EntityTextPieces.Window(c.Entry.Text, c.Best, ShownChars)))];
    }

    /// <summary>Two entries with the same identity are one rule printed twice: kind, name, fields and text.</summary>
    internal static string Identity(CosmereEntry entry) => string.Join('\n',
    [
        entry.Record.Kind,
        entry.Record.Name.ToUpperInvariant(),
        .. entry.Record.Fields.EnumerateObject().Select(f => $"{f.Name}: {CosmereText.FieldText(f.Value)}"),
        entry.Record.Text,
    ]);

    // A rule of the same name that the other world prints differently stands beside, so neither passes for both.
    private static void AddTheOtherWorld(List<Found> chosen, IReadOnlyList<CosmereEntry> all)
    {
        foreach (var first in chosen.Take(ComparedWithTheOtherWorld).ToList())
        {
            if (first.Entry.World is not { } own) continue;
            var other = all.FirstOrDefault(e => e.World is not null && e.World != own
                && e.Record.Kind == first.Entry.Record.Kind
                && string.Equals(e.Record.Name, first.Entry.Record.Name, StringComparison.OrdinalIgnoreCase)
                && Identity(e) != Identity(first.Entry));
            if (other is null || chosen.Any(c => Identity(c.Entry) == Identity(other))) continue;
            chosen.Insert(chosen.IndexOf(first) + 1, new Found(other, new TextPiece(0, "")));
        }
    }

    private async Task<IReadOnlyList<CosmereEntry>> ByMeaningAsync(
        string question, string? kind, string? world, IReadOnlyList<CosmereEntry> asked, CancellationToken ct)
    {
        try
        {
            var vector = (await embeddings.EmbedAsync([question], ct))[0];
            var ids = await vectors.SearchAsync(vector, kind, world, Meant, ct);
            var byId = asked.DistinctBy(e => e.Record.Id).ToDictionary(e => e.Record.Id, StringComparer.Ordinal);
            // The vectors may be behind the books: an id the catalog doesn't know is dropped.
            return [.. ids.Where(byId.ContainsKey).Select(id => byId[id])];
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            LogByNamesOnly(logger, ex.GetType().Name);
            return [];
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The Cosmere search by meaning failed ({Error}); names only")]
    private static partial void LogByNamesOnly(ILogger logger, string error);
}