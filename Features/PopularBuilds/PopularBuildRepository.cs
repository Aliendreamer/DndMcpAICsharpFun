using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.PopularBuilds;

/// <summary>Persistence for <see cref="PopularBuild"/>; short-lived contexts per call (Blazor-safe).</summary>
public sealed class PopularBuildRepository(IDbContextFactory<AppDbContext> dbf)
{
    public async Task<IReadOnlyList<PopularBuild>> ListAsync(CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.PopularBuilds.AsNoTracking().OrderBy(b => b.Name).ThenBy(b => b.Id).ToListAsync(ct);
    }

    public async Task<PopularBuild?> GetAsync(int id, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.PopularBuilds.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id, ct);
    }

    public async Task<IReadOnlyDictionary<int, PopularBuild>> GetManyAsync(IEnumerable<int> ids, CancellationToken ct = default)
    {
        var wanted = ids.Distinct().ToList();
        if (wanted.Count == 0) return new Dictionary<int, PopularBuild>();
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.PopularBuilds.AsNoTracking().Where(b => wanted.Contains(b.Id)).ToDictionaryAsync(b => b.Id, ct);
    }

    public async Task<PopularBuild?> GetBySlugAsync(string slug, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.PopularBuilds.AsNoTracking().FirstOrDefaultAsync(b => b.Slug == slug, ct);
    }

    /// <summary>How many heroes follow the build.</summary>
    public async Task<int> CountFollowersAsync(int buildId, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.Heroes.CountAsync(h => h.BuildId == buildId, ct);
    }

    public async Task<bool> SlugExistsAsync(string slug, int? exceptId, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.PopularBuilds.AnyAsync(b => b.Slug == slug && (exceptId == null || b.Id != exceptId), ct);
    }

    public async Task<int> AddAsync(PopularBuild build, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        db.PopularBuilds.Add(build);
        await db.SaveChangesAsync(ct);
        return build.Id;
    }

    public async Task UpdateAsync(PopularBuild build, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        db.PopularBuilds.Update(build);
        await db.SaveChangesAsync(ct);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.PopularBuilds.Where(b => b.Id == id).ExecuteDeleteAsync(ct) > 0;
    }

    /// <summary>Short names the seeder has already handled (added, or found already present).</summary>
    public async Task<IReadOnlySet<string>> SeededSlugsAsync(CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return (await db.SeededBuildSlugs.AsNoTracking().Select(s => s.Slug).ToListAsync(ct)).ToHashSet(StringComparer.Ordinal);
    }

    /// <summary>Adds a seeded build and records its short name in one save.</summary>
    public async Task AddSeededAsync(PopularBuild build, DateTimeOffset now, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        db.PopularBuilds.Add(build);
        db.SeededBuildSlugs.Add(new SeededBuildSlug { Slug = build.Slug, SeededAt = now });
        await db.SaveChangesAsync(ct);
    }

    /// <summary>Records a short name as seeded without adding a build (it already exists by hand).</summary>
    public async Task MarkSeededAsync(string slug, DateTimeOffset now, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        db.SeededBuildSlugs.Add(new SeededBuildSlug { Slug = slug, SeededAt = now });
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlySet<string>> SlugsAsync(CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return (await db.PopularBuilds.AsNoTracking().Select(b => b.Slug).ToListAsync(ct)).ToHashSet(StringComparer.Ordinal);
    }
}