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

    public async Task<IReadOnlySet<string>> SlugsAsync(CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return (await db.PopularBuilds.AsNoTracking().Select(b => b.Slug).ToListAsync(ct)).ToHashSet(StringComparer.Ordinal);
    }
}