using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.Resolution;

/// <summary>Every weight the books give, by item name and edition.</summary>
public sealed partial class WeightBook
{
    // Key: edition and name. A value of null: the edition has the item, its weight unknown.
    private readonly Dictionary<(string Edition, string Name), decimal?> _weights;

    public WeightBook(IEnumerable<ItemWeightRow> rows) =>
        _weights = rows
            .GroupBy(r => (r.Edition, Name: r.Name.Trim().ToUpperInvariant()))
            .ToDictionary(g => g.Key, g => g.Where(r => r.Pounds is not null)
                // Books that disagree: the Player's Handbook, then by key, so the answer never depends on the rows' order.
                .OrderBy(r => r.Origin).ThenBy(r => !PlayersHandbooks.Contains(r.SourceBook)).ThenBy(r => r.SourceBook, StringComparer.Ordinal)
                .FirstOrDefault()?.Pounds);

    private static readonly string[] PlayersHandbooks = ["PHB", "XPHB"];

    [GeneratedRegex(@"^(.*\S) \+\d$")]
    private static partial Regex Enchanted();

    /// <summary>The name in the edition; only when the edition has no such item, in the other one; else the plain item
    /// of "Name +N" the same way. Null: not known.</summary>
    public decimal? Of(string name, DndVersion edition)
    {
        name = name.Trim().ToUpperInvariant();
        if (Find(name, edition, out var pounds)) return pounds;
        if (Enchanted().Match(name) is { Success: true } plain) Find(plain.Groups[1].Value, edition, out pounds);
        return pounds;
    }

    private bool Find(string name, DndVersion edition, out decimal? pounds)
    {
        var other = edition == DndVersion.Edition2014 ? DndVersion.Edition2024 : DndVersion.Edition2014;
        return _weights.TryGetValue((edition.ToString(), name), out pounds)
            || _weights.TryGetValue((other.ToString(), name), out pounds);
    }
}

public interface IItemWeightSource
{
    Task<WeightBook> GetAsync(CancellationToken ct);
}

/// <summary>The projected weights. Kept in the "levelup" cache, which a book change and a projection empty.</summary>
public sealed class ItemWeightSource(IDbContextFactory<AppDbContext> dbf, IFusionCache cache) : IItemWeightSource
{
    public async Task<WeightBook> GetAsync(CancellationToken ct) =>
        await cache.GetOrSetAsync<WeightBook>("itemweights", async (ctx, token) =>
        {
            await using var db = await dbf.CreateDbContextAsync(token);
            var rows = await db.ItemWeights.AsNoTracking().ToListAsync(token);
            // No rows may only mean the rule tables are not rebuilt yet.
            if (rows.Count == 0) ctx.Options.Duration = FeatureUseSource.EmptyDuration;
            return new WeightBook(rows);
        }, token: ct) ?? new WeightBook([]);
}