namespace DndMcpAICsharpFun.Features.Cosmere.Search;

/// <summary>The meaning of the Cosmere entries, in a store of its own. It holds ids, never a text or a name.</summary>
public interface ICosmereVectors
{
    /// <summary>Record id to the hash of the text that was put in.</summary>
    Task<IReadOnlyDictionary<string, string>> HashesAsync(string slug, CancellationToken ct);

    Task UpsertAsync(
        string slug, IReadOnlyList<(CosmereEntry Entry, IReadOnlyList<float[]> Vectors)> points, CancellationToken ct);

    /// <param name="recordIds">Null removes the whole book.</param>
    Task DeleteAsync(string slug, IReadOnlyCollection<string>? recordIds, CancellationToken ct);

    /// <param name="slugs">
    /// The books to search in: those the asker may see, so that a hidden book takes none of the places. Never empty.
    /// </param>
    /// <param name="adventures">True for the entries of adventures alone, false for all the others.</param>
    /// <returns>Record ids, the closest first.</returns>
    Task<IReadOnlyList<string>> SearchAsync(
        float[] query, IReadOnlyCollection<string> slugs, string? kind, string? world, bool adventures, int take,
        CancellationToken ct);
}