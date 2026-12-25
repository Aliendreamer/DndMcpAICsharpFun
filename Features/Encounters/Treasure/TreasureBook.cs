using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.Encounters.Treasure;

/// <summary>Every treasure table of the books on file.</summary>
public sealed class TreasureBook(IReadOnlyList<TreasureTableDbRow> rows)
{
    private readonly ILookup<string, CanonicalTreasureTable> _tables = rows
        .OrderBy(r => r.SourceBook, StringComparer.Ordinal).ThenBy(r => r.Id)
        .ToLookup(r => r.Edition, r => JsonSerializer.Deserialize<CanonicalTreasureTable>(r.TableJson)!);

    /// <summary>The books of the edition have treasure tables at all.</summary>
    public bool Has(DndVersion edition) => _tables.Contains(edition.ToString());

    public CanonicalTreasureTable? Table(DndVersion edition, string key) =>
        _tables[edition.ToString()].FirstOrDefault(t => t.Key == key);

    /// <summary>The table of the band the challenge rating is in; only individual treasure and hoards have bands.</summary>
    public CanonicalTreasureTable? For(DndVersion edition, TreasureTableKind kind, double cr) =>
        _tables[edition.ToString()].FirstOrDefault(t =>
            t.Kind == kind && t.FromCr is { } from && from <= cr && (t.ToCr is not { } to || cr < to + 1));

    /// <summary>Every name the edition's magic item tables print.</summary>
    public IEnumerable<string> PrintedItems(DndVersion edition) =>
        _tables[edition.ToString()].Where(t => t.Kind == TreasureTableKind.MagicItems)
            .SelectMany(t => t.Rows).SelectMany(r => r.Names ?? []);

    /// <summary>The magic item tables of a rarity, of one theme or of every theme.</summary>
    public IReadOnlyList<CanonicalTreasureTable> Items(DndVersion edition, string rarity, TreasureTheme? theme) =>
    [
        .. _tables[edition.ToString()].Where(t => t.Kind == TreasureTableKind.MagicItems
            && string.Equals(t.Rarity, rarity, StringComparison.OrdinalIgnoreCase)
            && (theme is null || t.Theme == theme)),
    ];
}

public interface ITreasureSource
{
    Task<TreasureBook> GetAsync(CancellationToken ct);
}

/// <summary>The projected tables. Kept in the "levelup" cache, which a book change and a projection empty.</summary>
public sealed class TreasureSource(IDbContextFactory<AppDbContext> dbf, IFusionCache cache) : ITreasureSource
{
    public async Task<TreasureBook> GetAsync(CancellationToken ct) =>
        await cache.GetOrSetAsync<TreasureBook>("treasure", async (ctx, token) =>
        {
            await using var db = await dbf.CreateDbContextAsync(token);
            var rows = await db.TreasureTables.AsNoTracking().ToListAsync(token);
            // No rows may only mean the rule tables are not rebuilt yet.
            if (rows.Count == 0) ctx.Options.Duration = FeatureUseSource.EmptyDuration;
            return new TreasureBook(rows);
        }, token: ct) ?? new TreasureBook([]);
}