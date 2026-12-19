using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Auth.ViewAs;

/// <summary>One row of the admin's recent-views list. An open view past the limit is shown as ended by the time limit.</summary>
public sealed record ViewAsListItem(
    long Id, string Admin, string Target, DateTimeOffset StartedAt, DateTimeOffset? EndedAt, ViewEndReason? Reason);

/// <summary>The records of look-only views, and the viewed user's one-line notice about them.</summary>
public sealed class ViewAsRepository(IDbContextFactory<AppDbContext> dbf, DbSessionContext session, TimeProvider clock)
{
    /// <summary>Records the start of a view. Runs as the admin: row-level security refuses anyone else.</summary>
    public async Task<long> StartAsync(long adminId, long targetId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var row = new ViewAsSession { AdminUserId = adminId, TargetUserId = targetId, StartedAt = clock.GetUtcNow() };
        db.ViewAsSessions.Add(row);
        await db.SaveChangesAsync(ct);
        return row.Id;
    }

    /// <summary>
    /// Ends a view; nothing changes when it already ended. The one write allowed inside a look-only session, because the
    /// viewing session itself is read-only.
    /// </summary>
    public async Task EndAsync(long viewId, ViewEndReason reason, CancellationToken ct)
    {
        using var system = session.EnterSystemMode(DbSessionSettings.ViewEndReason, allowWrite: true);
        await using var db = await dbf.CreateDbContextAsync(ct);
        var now = clock.GetUtcNow();
        await db.ViewAsSessions.Where(v => v.Id == viewId && v.EndedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(v => v.EndedAt, now).SetProperty(v => v.EndReason, reason), ct);
    }

    /// <summary>The latest views, newest first. Only admins see rows (row-level security).</summary>
    public async Task<IReadOnlyList<ViewAsListItem>> RecentAsync(int count, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var rows = await db.ViewAsSessions.AsNoTracking()
            .OrderByDescending(v => v.StartedAt).ThenByDescending(v => v.Id)
            .Take(count)
            .Select(v => new
            {
                v.Id,
                Admin = db.Users.Where(u => u.Id == v.AdminUserId).Select(u => u.Username).First(),
                Target = db.Users.Where(u => u.Id == v.TargetUserId).Select(u => u.Username).First(),
                v.StartedAt, v.EndedAt, v.EndReason,
            })
            .ToListAsync(ct);
        return rows.Select(r =>
        {
            var expiry = r.StartedAt + ViewAsLimits.Limit;
            var expired = r.EndedAt is null && expiry <= clock.GetUtcNow();
            return new ViewAsListItem(r.Id, r.Admin, r.Target, r.StartedAt,
                expired ? expiry : r.EndedAt, expired ? ViewEndReason.TimeLimit : r.EndReason);
        }).ToList();
    }

    /// <summary>The start date of the latest finished view of the current user that they have not dismissed, or null.</summary>
    public async Task<DateTimeOffset?> PendingNoticeAsync(CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return (await db.Database.SqlQuery<DateTimeOffset?>($"SELECT app_view_notice() AS \"Value\"").ToListAsync(ct)).Single();
    }

    /// <summary>Marks every finished view of the current user as seen.</summary>
    public async Task DismissNoticesAsync(CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        await db.Database.ExecuteSqlAsync($"SELECT app_dismiss_view_notices()", ct);
    }
}
