using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Cosmere.Search;

namespace DndMcpAICsharpFun.Features.Cosmere;

/// <summary>A book a campaign may be played with; <paramref name="World"/> is null for one of more than one world.</summary>
public sealed record CosmereCampaignBook(string Slug, string Title, string? World);

/// <summary>
/// Makes Cosmere campaigns and changes their settings. A book is named here only to who may see it, so a save says what
/// was ticked and unticked: an adventure the caller can't see stays as an admin left it.
/// </summary>
public sealed class CosmereCampaigns(CampaignRepository campaigns, ICosmereCatalog catalog)
{
    private const string NoBook = "One of these books can't be chosen.";

    /// <summary>The books the current user may choose from, by title.</summary>
    public async Task<IReadOnlyList<CosmereCampaignBook>> BooksAsync(CancellationToken ct) =>
        [.. (await catalog.AllAsync(ct))
            .DistinctBy(e => e.Slug)
            .Select(e => new CosmereCampaignBook(e.Slug, e.Book, e.World))
            .OrderBy(b => b.Title, StringComparer.OrdinalIgnoreCase)];

    /// <exception cref="ArgumentException">The world, the era or a book can't be chosen; the message is for the page.</exception>
    public async Task<long> CreateAsync(
        long userId, string name, string description, CosmereWorld world, int? era, IReadOnlyCollection<string> books,
        CancellationToken ct)
    {
        Check(world, era);
        await CheckAsync(books, ct);
        return await campaigns.CreateCosmereAsync(userId, name, description, new CosmereRules(world, era, [.. books.Distinct()]));
    }

    /// <summary>Changes the settings of the caller's own live campaign.</summary>
    /// <exception cref="ArgumentException">As for <see cref="CreateAsync"/>.</exception>
    public async Task<OwnerEditResult> SetAsync(
        long campaignId, long userId, CosmereWorld world, int? era, IReadOnlyCollection<string> ticked,
        IReadOnlyCollection<string> unticked, CancellationToken ct)
    {
        Check(world, era);
        await CheckAsync([.. ticked, .. unticked], ct);
        return await campaigns.TrySetCosmereAsync(campaignId, userId, world, era, ticked, unticked, ct);
    }

    private static void Check(CosmereWorld world, int? era)
    {
        if (Problem(world, era) is { } problem) throw new ArgumentException(problem);
    }

    /// <summary>What is wrong with a world and its era, for the page; null when they fit.</summary>
    public static string? Problem(CosmereWorld world, int? era)
    {
        if (!Enum.IsDefined(world) || world == CosmereWorld.Several) return "Choose one world.";
        var eras = world.Eras();
        if (eras.Count == 0) return era is null ? null : $"{world.Title()} has no eras.";
        return era is { } one && eras.Contains(one) ? null : $"Choose the era: {string.Join(" or ", eras)}.";
    }

    private async Task CheckAsync(IReadOnlyCollection<string> books, CancellationToken ct)
    {
        if (books.Count == 0) return;
        var known = (await BooksAsync(ct)).Select(b => b.Slug).ToHashSet(StringComparer.Ordinal);
        if (!books.All(known.Contains)) throw new ArgumentException(NoBook);
    }
}