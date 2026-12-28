using DndMcpAICsharpFun.Features.Cosmere.Search;
using DndMcpAICsharpFun.Features.Embedding;

namespace DndMcpAICsharpFun.Tests.Cosmere.Search;

internal sealed class FakeCosmereVectors : ICosmereVectors
{
    public Dictionary<string, (string Slug, string Hash)> Points { get; } = [];

    /// <summary>The closest ids, whatever is asked; a search gives those of the books it names, as many as it takes.</summary>
    public List<string> Closest { get; } = [];

    /// <summary>The ids that were put in as an adventure's; a search gives either these or the others.</summary>
    public HashSet<string> Adventures { get; } = [];

    public List<(string? Kind, string? World, int Take)> Searches { get; } = [];

    public List<string> AskedSlugs { get; } = [];

    public bool Down { get; set; }

    public Task<IReadOnlyDictionary<string, string>> HashesAsync(string slug, CancellationToken ct) =>
        Up<IReadOnlyDictionary<string, string>>(
            Points.Where(p => p.Value.Slug == slug).ToDictionary(p => p.Key, p => p.Value.Hash));

    public Task UpsertAsync(
        string slug, IReadOnlyList<(CosmereEntry Entry, IReadOnlyList<float[]> Vectors)> points, CancellationToken ct)
    {
        foreach (var (entry, _) in points)
        {
            Points[entry.Record.Id] = (slug, entry.Hash);
            if (entry.IsAdventure) Adventures.Add(entry.Record.Id);
        }
        return Up(true);
    }

    public Task DeleteAsync(string slug, IReadOnlyCollection<string>? recordIds, CancellationToken ct)
    {
        if (Down) return Up(true);
        foreach (var id in recordIds ?? [.. Points.Where(p => p.Value.Slug == slug).Select(p => p.Key)])
            Points.Remove(id);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<string>> SearchAsync(
        float[] query, IReadOnlyCollection<string> slugs, string? kind, string? world, bool adventures, int take,
        CancellationToken ct)
    {
        Searches.Add((kind, world, take));
        AskedSlugs.AddRange(slugs);
        return Up<IReadOnlyList<string>>(
        [
            .. Closest
                .Where(id => slugs.Any(s => id.StartsWith(s + ".", StringComparison.Ordinal)))
                .Where(id => Adventures.Contains(id) == adventures)
                .Take(take),
        ]);
    }

    private Task<T> Up<T>(T answer) =>
        Down ? Task.FromException<T>(new HttpRequestException("down")) : Task.FromResult(answer);
}

/// <summary>One made-up vector per text; counts what it was asked and can fail after some calls.</summary>
internal sealed class FakeEmbeddings : IEmbeddingService
{
    public List<string> Texts { get; } = [];

    public int Calls { get; private set; }

    public int? FailsAfter { get; set; }

    public Task<IList<float[]>> EmbedAsync(IList<string> texts, CancellationToken ct = default)
    {
        if (Calls >= FailsAfter) return Task.FromException<IList<float[]>>(new HttpRequestException("secret words"));
        Calls++;
        Texts.AddRange(texts);
        return Task.FromResult<IList<float[]>>([.. texts.Select(_ => new float[] { 1, 0 })]);
    }
}