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

    /// <summary>
    /// How many heroes follow the build, across every user. Row-level security hides other users' heroes, so the
    /// count comes from a SECURITY DEFINER function that returns the number and nothing else.
    /// </summary>
    public async Task<int> CountFollowersAsync(int buildId, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.Database.SqlQuery<int>($"SELECT app_build_follower_count({buildId}) AS \"Value\"").SingleAsync(ct);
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

    /// <summary>Adds a seeded build and records its short name in one save; <paramref name="picksSeededAt"/> is set
    /// when the build went in with its picks filled.</summary>
    public async Task AddSeededAsync(
        PopularBuild build, DateTimeOffset now, CancellationToken ct = default, DateTimeOffset? picksSeededAt = null,
        DateTimeOffset? abilityOrderSeededAt = null)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        db.PopularBuilds.Add(build);
        db.SeededBuildSlugs.Add(new SeededBuildSlug
        {
            Slug = build.Slug,
            SeededAt = now,
            PicksSeededAt = picksSeededAt,
            AbilityOrderSeededAt = abilityOrderSeededAt,
        });
        await db.SaveChangesAsync(ct);
    }

    /// <summary>Records a short name as seeded without adding a build (it already exists by hand).</summary>
    public async Task MarkSeededAsync(string slug, DateTimeOffset now, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        // A hand-made build is never filled: its picks and ability order count as handled from the start.
        db.SeededBuildSlugs.Add(new SeededBuildSlug { Slug = slug, SeededAt = now, PicksSeededAt = now, AbilityOrderSeededAt = now });
        await db.SaveChangesAsync(ct);
    }

    /// <summary>When the seeder filled this short name's ability order; null when it has not (or the name is unknown).</summary>
    public async Task<DateTimeOffset?> GetAbilityOrderSeededAtAsync(string slug, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.SeededBuildSlugs.AsNoTracking().Where(s => s.Slug == slug).Select(s => s.AbilityOrderSeededAt).FirstOrDefaultAsync(ct);
    }

    /// <summary>Sets the build's ability order only when it has none, touches no other field, and stamps
    /// <c>AbilityOrderSeededAt</c> in one save. A non-empty order is never overwritten.</summary>
    public async Task BackfillAbilityOrderAsync(string slug, IReadOnlyList<string> order, DateTimeOffset now, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var build = await db.PopularBuilds.FirstOrDefaultAsync(b => b.Slug == slug, ct);
        if (build is not null && build.AbilityOrder is not { Count: > 0 })
            build.AbilityOrder = [.. order];
        var seeded = await db.SeededBuildSlugs.FirstOrDefaultAsync(s => s.Slug == slug, ct);
        if (seeded is not null) seeded.AbilityOrderSeededAt = now;
        await db.SaveChangesAsync(ct);
    }

    /// <summary>When the seeder filled this short name's per-level picks; null when it has not (or the name is unknown).</summary>
    public async Task<DateTimeOffset?> GetPicksSeededAtAsync(string slug, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.SeededBuildSlugs.AsNoTracking().Where(s => s.Slug == slug).Select(s => s.PicksSeededAt).FirstOrDefaultAsync(ct);
    }

    /// <summary>Fills the picks of the build's rows (by character level) whose list is empty or missing, touches no other
    /// field, and stamps <c>PicksSeededAt</c> — all in one save. A row with a filled list is left as it is.</summary>
    public async Task BackfillPicksAsync(
        string slug,
        IReadOnlyDictionary<int, (string Class, IReadOnlyList<string>? Subclasses, IReadOnlyList<string>? Feats)> picksByLevel,
        DateTimeOffset now, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var build = await db.PopularBuilds.FirstOrDefaultAsync(b => b.Slug == slug, ct);
        if (build is not null)
        {
            static bool Empty(IReadOnlyList<string>? list) => list is null || list.Count == 0;
            static IReadOnlyList<string>? Fill(IReadOnlyList<string>? current, IReadOnlyList<string>? offered) =>
                Empty(current) && !Empty(offered) ? offered : current;

            build.Progression = [.. build.Progression.Select(step =>
                picksByLevel.TryGetValue(step.Level, out var picks)
                    && string.Equals(picks.Class, step.Class, StringComparison.OrdinalIgnoreCase)
                    ? step with { Subclasses = Fill(step.Subclasses, picks.Subclasses), Feats = Fill(step.Feats, picks.Feats) }
                    : step)];
        }
        var seeded = await db.SeededBuildSlugs.FirstOrDefaultAsync(s => s.Slug == slug, ct);
        if (seeded is not null) seeded.PicksSeededAt = now;
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlySet<string>> SlugsAsync(CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return (await db.PopularBuilds.AsNoTracking().Select(b => b.Slug).ToListAsync(ct)).ToHashSet(StringComparer.Ordinal);
    }
}