using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.Resolution;

/// <summary>The charges of one item, as the books give them.</summary>
public sealed record ItemCharge(
    string Name, int Max, string? Regain, LastCharge? LastCharge, IReadOnlyList<string> Sentences, bool NeedsAttunement);

/// <summary>Every charged item of the books, by name and edition.</summary>
public sealed class ItemChargeBook
{
    // Books that print one name: the Dungeon Master's Guide, then by key, so the answer never depends on the rows' order.
    private static readonly string[] DungeonMastersGuides = ["DMG", "XDMG"];

    private readonly Dictionary<(string Edition, string Name), ItemCharge> _items;

    public ItemChargeBook(IEnumerable<ItemChargeRow> rows) =>
        _items = rows
            .GroupBy(r => (r.Edition, Name: r.Name.Trim().ToUpperInvariant()))
            .ToDictionary(g => g.Key, g => Read(g.OrderBy(r => !DungeonMastersGuides.Contains(r.SourceBook))
                .ThenBy(r => r.SourceBook, StringComparer.Ordinal).First()));

    /// <summary>The item in the edition; only when the edition has no such item, in the other one. Null: it has no
    /// charges the books count.</summary>
    public ItemCharge? Find(string name, DndVersion edition)
    {
        name = name.Trim().ToUpperInvariant();
        var other = edition == DndVersion.Edition2014 ? DndVersion.Edition2024 : DndVersion.Edition2014;
        return _items.GetValueOrDefault((edition.ToString(), name)) ?? _items.GetValueOrDefault((other.ToString(), name));
    }

    private static ItemCharge Read(ItemChargeRow row)
    {
        var rule = JsonSerializer.Deserialize<CanonicalItemCharge>(row.RuleJson)!;
        return new ItemCharge(row.Name, rule.Charges, rule.Regain, rule.LastCharge, rule.Sentences, row.NeedsAttunement);
    }
}

public interface IItemChargeSource
{
    Task<ItemChargeBook> GetAsync(CancellationToken ct);
}

/// <summary>The projected charges. Kept in the "levelup" cache, which a book change and a projection empty.</summary>
public sealed class ItemChargeSource(IDbContextFactory<AppDbContext> dbf, IFusionCache cache) : IItemChargeSource
{
    public async Task<ItemChargeBook> GetAsync(CancellationToken ct) =>
        await cache.GetOrSetAsync<ItemChargeBook>("itemcharges", async (ctx, token) =>
        {
            await using var db = await dbf.CreateDbContextAsync(token);
            var rows = await db.ItemCharges.AsNoTracking().ToListAsync(token);
            // No rows may only mean the rule tables are not rebuilt yet.
            if (rows.Count == 0) ctx.Options.Duration = FeatureUseSource.EmptyDuration;
            return new ItemChargeBook(rows);
        }, token: ct) ?? new ItemChargeBook([]);
}