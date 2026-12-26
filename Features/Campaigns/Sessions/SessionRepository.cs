using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.Days;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Campaigns.Sessions;

/// <summary>A session as the pages show it. <paramref name="Number"/> is its place in the order of the start times.
/// <paramref name="FirstDay"/> and <paramref name="LastDay"/> are the campaign's days of it (the last day of an open
/// session is the campaign's); null for a session without days.</summary>
public sealed record SessionView(
    long Id, int Number, string Title, DateTime StartedAt, DateTime? EndedAt, bool FromStory,
    int? FirstDay = null, int? LastDay = null);

/// <summary>What ending a session came to. <see cref="Stale"/>: the day is no longer the one the question showed.</summary>
public enum EndResult { Ended, Stale, OutOfRange, NotEnded }

/// <summary>One page of sessions, newest first; <paramref name="HasOlder"/> says another page follows.</summary>
public sealed record SessionPage(IReadOnlyList<SessionView> Sessions, bool HasOlder);

/// <summary>Where the next page starts: after this start and id in the newest-first order.</summary>
public sealed record SessionCursor(DateTime StartedAt, long Id);

/// <summary>
/// The campaign's sessions and what is linked to them. The Owner and Co-DMs of a live campaign write sessions, everyone
/// who can see the campaign reads them, and a note is linked by its writer only. Row-level security decides; a refusal
/// returns null/false and announces nothing.
/// </summary>
public sealed class SessionRepository(
    IDbContextFactory<AppDbContext> dbf, TimeProvider time, CampaignAccess access, ILiveAnnouncer? live = null,
    IFightLateHeroes? late = null)
{
    private readonly CampaignWriter _write = new(dbf, live);
    private readonly LateHeroes _late = new(dbf, late);

    public const int PageSize = 20;
    public const int TitleMax = 120;
    public const string TitleTooLong = "Keep the title to 120 characters.";

    /// <summary>A session in which nothing happened for this long was forgotten: the next run ends it.</summary>
    public static readonly TimeSpan QuietTime = TimeSpan.FromHours(12);

    /// <summary>The sentence telling what to fix, or null when the title is acceptable. It may be empty.</summary>
    public static string? Validate(string title) => (title?.Trim().Length ?? 0) > TitleMax ? TitleTooLong : null;

    /// <summary>Up to <see cref="PageSize"/> sessions older than <paramref name="before"/> (the newest when null).</summary>
    public async Task<SessionPage> ListPageAsync(long campaignId, SessionCursor? before, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var query = db.CampaignSessions.AsNoTracking().Where(s => s.CampaignId == campaignId);
        if (before is not null)
        {
            var at = before.StartedAt;
            var id = before.Id;
            query = query.Where(s => s.StartedAt < at || (s.StartedAt == at && s.Id < id));
        }

        var rows = await Views(db, query.OrderByDescending(s => s.StartedAt).ThenByDescending(s => s.Id).Take(PageSize + 1))
            .ToListAsync(ct);
        // The numbering sub-query may not keep the order of the rows.
        var ordered = rows.OrderByDescending(s => s.Number).ToList();
        return new SessionPage(ordered.Take(PageSize).ToList(), ordered.Count > PageSize);
    }

    /// <summary>The campaign's open session, if any and the caller may see it.</summary>
    public async Task<SessionView?> OpenAsync(long campaignId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await Views(db, db.CampaignSessions.AsNoTracking().Where(s => s.CampaignId == campaignId && s.EndedAt == null))
            .FirstOrDefaultAsync(ct);
    }

    /// <summary>One session of the campaign, or null when it is gone or the caller may not see it.</summary>
    public async Task<SessionView?> GetAsync(long campaignId, long sessionId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await Views(db, db.CampaignSessions.AsNoTracking().Where(s => s.Id == sessionId && s.CampaignId == campaignId))
            .FirstOrDefaultAsync(ct);
    }

    /// <summary>
    /// The open session while it still takes what happens: null when there is none, when it was forgotten
    /// (<see cref="QuietTime"/>), and for anyone but the Owner and Co-DMs.
    /// </summary>
    public async Task<SessionView?> TakingAsync(long campaignId, CancellationToken ct)
    {
        if (await OpenAsync(campaignId, ct) is not { } open) return null;
        await using var db = await dbf.CreateDbContextAsync(ct);
        var last = await LastActivityAsync(db, campaignId, open.Id, ct);
        return last is { } at && time.GetUtcNow().UtcDateTime - at < QuietTime ? open : null;
    }

    // Measured in the database: it counts rows the caller cannot read, such as another user's note.
    private static Task<DateTime?> LastActivityAsync(AppDbContext db, long campaignId, long sessionId, CancellationToken ct) =>
        db.Database
            .SqlQuery<DateTime?>($"SELECT app_session_last_activity({campaignId}, {sessionId}) AS \"Value\"")
            .SingleAsync(ct);

    /// <summary>
    /// Continues the open session, or starts one; a session quiet for <see cref="QuietTime"/> is first ended at its last
    /// activity. The caller and their heroes are then in it (<see cref="AttendanceRepository"/>). Null when the caller is
    /// not the Owner or a Co-DM of a live campaign.
    /// </summary>
    public async Task<SessionView?> RunAsync(long userId, long campaignId, CancellationToken ct)
    {
        if (await access.ForAsync(campaignId, userId, ct) is not { } info
            || !CampaignPermissions.CanWriteSessions(info.Viewer, info.IsArchived))
            return null;

        // A running fight takes the heroes the runner brought in.
        var result = await _late.TellAsync(campaignId, () => _write.RunInTransactionAsync(
            async db =>
            {
                // One runner per campaign at a time, so two at once get the same session.
                await db.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock(7005, {(int)campaignId})", ct);
                var now = time.GetUtcNow().UtcDateTime;
                var open = await db.CampaignSessions.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.CampaignId == campaignId && s.EndedAt == null, ct);
                if (open is not null)
                {
                    var last = await LastActivityAsync(db, campaignId, open.Id, ct) ?? open.StartedAt;
                    if (now - last < QuietTime)
                        return Change.Done(new Ran(open.Id, Started: false, await HostAsync(db, campaignId, open.Id, ct)));

                    var lastDay = await DayAtEndOfAsync(db, open, ct);
                    await db.CampaignSessions.Where(s => s.Id == open.Id && s.EndedAt == null)
                        .ExecuteUpdateAsync(s => s
                            .SetProperty(x => x.EndedAt, last)
                            .SetProperty(x => x.LastDay, lastDay)
                            .SetProperty(x => x.UpdatedAt, now), ct);
                }

                var session = new CampaignSession
                {
                    CampaignId = campaignId,
                    FirstDay = await db.Campaigns.Where(c => c.Id == campaignId).Select(c => (int?)c.Day)
                        .SingleOrDefaultAsync(ct),
                    StartedAt = now,
                    CreatedByUserId = userId,
                    CreatedAt = now,
                    UpdatedAt = now,
                };
                db.CampaignSessions.Add(session);
                await db.SaveChangesAsync(ct);
                return Change.Done(new Ran(session.Id, Started: true, await HostAsync(db, campaignId, session.Id, ct)));
            },
            // A continued session is no news by itself; the runner joining it is.
            ran =>
            [
                .. ran.Started ? Changed(campaignId) : LiveSignal.None("the open session goes on"),
                .. ran.Attendance.Select(id => LiveSignal.Campaign(id, CampaignPart.Attendance)),
            ],
            ct), ct);
        if (result is not Saved<Ran> saved) return null;

        await using var read = await dbf.CreateDbContextAsync(ct);
        return await Views(read, read.CampaignSessions.AsNoTracking().Where(s => s.Id == saved.Value.SessionId))
            .FirstOrDefaultAsync(ct);
    }

    /// <summary>
    /// Ends the open session and moves the campaign's day by <paramref name="daysPassed"/>, both or neither. With no
    /// days passed <paramref name="expectedDay"/> is not looked at.
    /// </summary>
    /// <param name="expectedDay">The day the question showed.</param>
    public async Task<EndResult> EndAsync(
        long campaignId, long sessionId, int daysPassed, int expectedDay, CancellationToken ct)
    {
        if (daysPassed < 0) return EndResult.OutOfRange;

        var now = time.GetUtcNow().UtcDateTime;
        var day = DayResult.Unchanged;
        var result = await _write.RunInTransactionAsync(
            async db =>
            {
                // The day first: its log entry is filed in the session that is still open.
                day = daysPassed == 0
                    ? DayResult.Unchanged
                    : await CampaignDayRepository.MoveAsync(db, campaignId, expectedDay, daysPassed, ct);
                if (day is not (DayResult.Moved or DayResult.Unchanged)) return Change.Nothing<DayResult>();

                var rows = await db.CampaignSessions
                    .Where(s => s.Id == sessionId && s.CampaignId == campaignId && s.EndedAt == null)
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(x => x.EndedAt, now)
                        .SetProperty(x => x.LastDay,
                            x => db.Campaigns.Where(c => c.Id == x.CampaignId).Select(c => (int?)c.Day).FirstOrDefault())
                        .SetProperty(x => x.UpdatedAt, now), ct);
                return Change.Rows(rows, day);
            },
            moved => moved == DayResult.Moved
                ? [.. Changed(campaignId), .. CampaignDayRepository.Changed(campaignId)]
                : Changed(campaignId),
            ct);
        return result is Saved<DayResult> ? EndResult.Ended
            : day == DayResult.Stale ? EndResult.Stale
            : day == DayResult.OutOfRange ? EndResult.OutOfRange
            : EndResult.NotEnded;
    }

    // A forgotten session ended when its last entry was written: the day of its last move, not one moved to since.
    private static async Task<int?> DayAtEndOfAsync(AppDbContext db, CampaignSession session, CancellationToken ct)
    {
        if (session.FirstDay is null) return null;
        var move = await db.CampaignLogEntries.AsNoTracking()
            .Where(e => e.CampaignId == session.CampaignId && e.SessionId == session.Id && e.Kind == CampaignLogKind.Day)
            .OrderByDescending(e => e.Id)
            .Select(e => e.PayloadJson)
            .FirstOrDefaultAsync(ct);
        return move is null ? session.FirstDay : JsonSerializer.Deserialize<DayLogPayload>(move)!.To;
    }

    /// <summary>
    /// Adds an evening that was not run here, ended at once. The new id, or null when the title is too long, the start is
    /// in the future, or the caller may not.
    /// </summary>
    public async Task<long?> AddPastAsync(long userId, long campaignId, string title, DateTime startedAt, CancellationToken ct)
    {
        var now = time.GetUtcNow().UtcDateTime;
        var at = startedAt.Kind == DateTimeKind.Local
            ? startedAt.ToUniversalTime()
            : DateTime.SpecifyKind(startedAt, DateTimeKind.Utc);
        if (Validate(title) is not null || at > now) return null;
        var result = await _write.RunAsync(
            async db =>
            {
                var session = new CampaignSession
                {
                    CampaignId = campaignId,
                    Title = title?.Trim() ?? "",
                    StartedAt = at,
                    EndedAt = at,
                    CreatedByUserId = userId,
                    CreatedAt = now,
                    UpdatedAt = now,
                };
                db.CampaignSessions.Add(session);
                await db.SaveChangesAsync(ct);
                return Change.Done(session.Id);
            },
            _ => Changed(campaignId),
            ct);
        return result is Saved<long> saved ? saved.Value : null;
    }

    public Task<bool> RenameAsync(long campaignId, long sessionId, string title, CancellationToken ct)
    {
        if (Validate(title) is not null) return Task.FromResult(false);
        var trimmed = title?.Trim() ?? "";
        var now = time.GetUtcNow().UtcDateTime;
        return WriteAsync(campaignId, db => db.CampaignSessions
            .Where(s => s.Id == sessionId && s.CampaignId == campaignId)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Title, trimmed).SetProperty(x => x.UpdatedAt, now), ct), ct);
    }

    /// <summary>Deletes the session and its links; everything that was in it stays.</summary>
    public Task<bool> DeleteAsync(long campaignId, long sessionId, CancellationToken ct) =>
        WriteAsync(campaignId, db => db.CampaignSessions
            .Where(s => s.Id == sessionId && s.CampaignId == campaignId)
            .ExecuteDeleteAsync(ct), ct);

    /// <summary>Puts a history entry into a session, or into none. The database refuses another campaign's session.</summary>
    public Task<bool> LinkHistoryAsync(long campaignId, long entryId, long? sessionId, CancellationToken ct) =>
        WriteAsync(campaignId, db => db.CampaignHistoryEntries
            .Where(e => e.Id == entryId && e.CampaignId == campaignId)
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.SessionId, sessionId), ct), ct);

    /// <summary>As <see cref="LinkHistoryAsync"/>, for a note of the caller's own.</summary>
    public Task<bool> LinkNoteAsync(long userId, long campaignId, long noteId, long? sessionId, CancellationToken ct) =>
        WriteAsync(campaignId, db => db.Notes
            .Where(n => n.Id == noteId && n.CampaignId == campaignId && n.UserId == userId)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.SessionId, sessionId), ct), ct);

    /// <summary>True also when the encounter is in the session already.</summary>
    public async Task<bool> LinkEncounterAsync(long campaignId, long campaignEncounterId, long sessionId, CancellationToken ct)
    {
        var now = time.GetUtcNow().UtcDateTime;
        var result = await _write.RunAsync(
            async db =>
            {
                var added = await db.Database.ExecuteSqlAsync($"""
                    INSERT INTO "CampaignSessionEncounters" ("SessionId", "CampaignEncounterId", "CampaignId", "AddedAt")
                    VALUES ({sessionId}, {campaignEncounterId}, {campaignId}, {now})
                    ON CONFLICT DO NOTHING
                    """, ct);
                return added > 0 ? Change.Done(true) : Change.Nothing<bool>();
            },
            _ => Changed(campaignId),
            ct);
        return result is Saved<bool> or NothingToChange;
    }

    /// <summary>
    /// Puts the encounter into the open session inside the caller's transaction, under the caller's own rows. No session,
    /// or a forgotten one (<see cref="QuietTime"/>), adds nothing and is no error; the key lock keeps the session from
    /// being deleted in between. True when a link was added.
    /// </summary>
    internal static async Task<bool> LinkToOpenSessionAsync(
        AppDbContext db, long campaignId, long campaignEncounterId, DateTime now) =>
        await db.Database.ExecuteSqlAsync($"""
            INSERT INTO "CampaignSessionEncounters" ("SessionId", "CampaignEncounterId", "CampaignId", "AddedAt")
            SELECT s."Id", {campaignEncounterId}, {campaignId}, {now} FROM "CampaignSessions" s
             WHERE s."CampaignId" = {campaignId} AND s."EndedAt" IS NULL
               AND {now} - app_session_last_activity(s."CampaignId", s."Id") < {QuietTime}
               FOR KEY SHARE
            ON CONFLICT DO NOTHING
            """) > 0;

    /// <summary>False when there was no such link, or the caller may not remove it.</summary>
    public Task<bool> UnlinkEncounterAsync(long campaignId, long campaignEncounterId, long sessionId, CancellationToken ct) =>
        WriteAsync(campaignId, db => db.CampaignSessionEncounters
            .Where(e => e.CampaignId == campaignId && e.SessionId == sessionId
                && e.CampaignEncounterId == campaignEncounterId)
            .ExecuteDeleteAsync(ct), ct);

    /// <summary>One update or delete statement: true when it changed a row.</summary>
    private async Task<bool> WriteAsync(long campaignId, Func<AppDbContext, Task<int>> statement, CancellationToken ct) =>
        await _write.RunAsync(
            async db => Change.Rows(await statement(db), true), _ => Changed(campaignId), ct) is Saved<bool>;

    /// <summary>The caller joins the session they run; the campaigns whose attendance changed.</summary>
    private static Task<long[]> HostAsync(AppDbContext db, long campaignId, long sessionId, CancellationToken ct) =>
        db.Database
            .SqlQuery<long[]>($"SELECT app_session_host({campaignId}, {sessionId}) AS \"Value\"")
            .SingleAsync(ct);

    /// <summary>The number is counted in the database, so a page does not read all sessions.</summary>
    internal static IQueryable<SessionView> Views(AppDbContext db, IQueryable<CampaignSession> rows) =>
        rows.Select(s => new SessionView(
            s.Id,
            db.CampaignSessions.Count(o => o.CampaignId == s.CampaignId
                && (o.StartedAt < s.StartedAt || (o.StartedAt == s.StartedAt && o.Id <= s.Id))),
            s.Title, s.StartedAt, s.EndedAt, s.FromStory, s.FirstDay,
            s.EndedAt == null ? db.Campaigns.Where(c => c.Id == s.CampaignId).Select(c => (int?)c.Day).FirstOrDefault()
                : s.LastDay));

    private static IReadOnlyList<LiveSignal> Changed(long campaignId) =>
        [LiveSignal.Campaign(campaignId, CampaignPart.Sessions)];

    private sealed record Ran(long SessionId, bool Started, long[] Attendance);
}