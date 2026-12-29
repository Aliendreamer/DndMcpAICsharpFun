using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere.Search;

namespace DndMcpAICsharpFun.Features.Cosmere.Fights;

/// <param name="Text">The stat block in the book's words.</param>
/// <param name="Page">The printed page.</param>
public sealed record FoundAdversary(Adversary Adversary, string Book, string Slug, int Page, string Text);

/// <summary>The adversaries of a world's books that the current user may see: an adventure's are an admin's only.</summary>
/// <param name="ToPick">By name, each once where an adventure prints one of the main books again.</param>
/// <param name="ById">All of them, for a fight that was prepared earlier.</param>
public sealed record AdversaryBook(IReadOnlyList<FoundAdversary> ToPick, IReadOnlyDictionary<string, FoundAdversary> ById)
{
    /// <param name="era">Those of another era are left out.</param>
    public static async Task<AdversaryBook> ReadAsync(ICosmereCatalog catalog, CosmereWorld world, int? era, CancellationToken ct)
    {
        var name = world.ToString();
        var all = (await catalog.AllAsync(ct)).Where(e => e.Record.Kind == Adversary.Kind).ToList();
        var byId = new Dictionary<string, FoundAdversary>(StringComparer.Ordinal);
        foreach (var entry in all)
        {
            if (Adversary.Of(entry.Record) is { } adversary)
                byId[adversary.Id] = new(adversary, entry.Book, entry.Slug, entry.PrintedPage, entry.Text);
        }

        var toPick = CosmereCatalog.Searchable(all)
            .Where(e => (e.World is null || e.World == name) && (e.Era is null || era is null || e.Era == era))
            .Select(e => byId.GetValueOrDefault(e.Record.Id)).OfType<FoundAdversary>()
            .OrderBy(f => f.Adversary.Name, StringComparer.OrdinalIgnoreCase).ThenBy(f => f.Book, StringComparer.Ordinal)
            .ToList();
        return new(toPick, byId);
    }
}