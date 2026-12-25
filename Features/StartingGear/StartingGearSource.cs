using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.StartingGear;

/// <summary>Every starting package and magic item guide of the books on file.</summary>
public sealed class StartingGearBook(IReadOnlyList<StartingEquipmentRow> packages, IReadOnlyList<MagicItemGuideRow> guide)
{
    /// <summary>What the books give. A background is the one of <paramref name="backgroundSource"/>, or without a source, and
    /// always for a class, the core book's before another's.</summary>
    public StartingPackages Of(DndVersion edition, string className, string background, string? backgroundSource) => new(
        Find(edition, EntityType.Class, className, null), Find(edition, EntityType.Background, background, backgroundSource));

    /// <summary>The rows for a hero of this level: one, or one for each kind of campaign; empty when the books suggest nothing.</summary>
    public IReadOnlyList<MagicItemGuideRow> GuideFor(DndVersion edition, int level) =>
    [
        .. guide.Where(g => g.Edition == edition.ToString() && g.FromLevel <= level && level <= g.ToLevel).OrderBy(g => g.Campaign),
    ];

    /// <summary>The books of the edition have a guide at all.</summary>
    public bool HasGuide(DndVersion edition) => guide.Any(g => g.Edition == edition.ToString());

    private CanonicalStartingEquipment? Find(DndVersion edition, EntityType type, string name, string? source)
    {
        var row = packages
            .Where(p => p.EntityType == type && p.Edition == edition.ToString()
                && string.Equals(p.Name, name.Trim(), StringComparison.OrdinalIgnoreCase)
                && (source is null || string.Equals(p.SourceBook, source, StringComparison.OrdinalIgnoreCase)))
            .OrderBy(p => p.SourceBook != StartingEquipmentRules.CoreBook(edition)).ThenBy(p => p.SourceBook, StringComparer.Ordinal)
            .FirstOrDefault();
        return row is null ? null : JsonSerializer.Deserialize<CanonicalStartingEquipment>(row.PackageJson);
    }
}

public interface IStartingGearSource
{
    Task<StartingGearBook> GetAsync(CancellationToken ct);
}

/// <summary>The projected packages. Kept in the "levelup" cache, which a book change and a projection empty.</summary>
public sealed class StartingGearSource(IDbContextFactory<AppDbContext> dbf, IFusionCache cache) : IStartingGearSource
{
    public async Task<StartingGearBook> GetAsync(CancellationToken ct) =>
        await cache.GetOrSetAsync<StartingGearBook>("startinggear", async (ctx, token) =>
        {
            await using var db = await dbf.CreateDbContextAsync(token);
            var packages = await db.StartingEquipment.AsNoTracking().ToListAsync(token);
            var guide = await db.MagicItemGuide.AsNoTracking().ToListAsync(token);
            // No rows may only mean the rule tables are not rebuilt yet.
            if (packages.Count == 0 || guide.Count == 0) ctx.Options.Duration = FeatureUseSource.EmptyDuration;
            return new StartingGearBook(packages, guide);
        }, token: ct) ?? new StartingGearBook([], []);
}