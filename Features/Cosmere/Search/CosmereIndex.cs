using DndMcpAICsharpFun.Features.Embedding;
using DndMcpAICsharpFun.Features.Entities.CanonicalText;
using DndMcpAICsharpFun.Features.Ingestion;

namespace DndMcpAICsharpFun.Features.Cosmere.Search;

public sealed record CosmereFill(int Entries, int Embedded, int Removed);

/// <summary>Puts a book into the search: only the entries whose text is new or changed are worked out.</summary>
public sealed class CosmereIndex(ICosmereCatalog catalog, ICosmereVectors vectors, IEmbeddingService embeddings)
{
    private const int BatchSize = 32;

    public async Task<CosmereFill> FillAsync(string slug, IProgress<BookJobProgress>? progress, CancellationToken ct)
    {
        // Everything, whoever started it: the fill runs with no user, and every book belongs in the search.
        var all = await catalog.AllForTheFillAsync(ct);
        // A book the catalog can't read has no entries: nothing of it may be removed for that.
        if (!all.Any(e => e.Slug == slug)) throw new InvalidOperationException("No records of this book could be read.");
        var searchable = CosmereCatalog.Searchable(all).Where(e => e.Slug == slug).ToList();

        try
        {
            var known = await vectors.HashesAsync(slug, ct);
            var gone = known.Keys.Except(searchable.Select(e => e.Record.Id), StringComparer.Ordinal).ToList();
            if (gone.Count > 0) await vectors.DeleteAsync(slug, gone, ct);

            var changed = searchable.Where(e => known.GetValueOrDefault(e.Record.Id) != e.Hash).ToList();
            var done = 0;
            foreach (var batch in changed.Chunk(BatchSize))
            {
                progress?.Report(new BookJobProgress(done, changed.Count, null));
                await PutAsync(slug, batch, ct);
                done += batch.Length;
            }
            return new CosmereFill(searchable.Count, changed.Count, gone.Count);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Said by its type only, and without the cause: the message reaches a log and the Books tab, and an error
            // of the model can quote the text.
            throw new InvalidOperationException($"The search was not updated ({ex.GetType().Name}).");
        }
    }

    private async Task PutAsync(string slug, IReadOnlyList<CosmereEntry> batch, CancellationToken ct)
    {
        var pieces = batch
            .Select(e => EntityTextPieces.ForEmbedding(e.Record.Name, e.Record.Kind, e.Text, null, []))
            .ToList();
        var made = await embeddings.EmbedAsync([.. pieces.SelectMany(p => p)], ct);
        var points = new List<(CosmereEntry, IReadOnlyList<float[]>)>(batch.Count);
        var at = 0;
        for (var i = 0; i < batch.Count; i++)
        {
            points.Add((batch[i], [.. made.Skip(at).Take(pieces[i].Count)]));
            at += pieces[i].Count;
        }
        await vectors.UpsertAsync(slug, points, ct);
    }
}