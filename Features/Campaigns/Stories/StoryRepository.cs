using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Campaigns.Stories;

/// <summary>What a story is planned against. <paramref name="Open"/> is the session that takes what happens now.</summary>
public sealed record StorySource(IReadOnlyList<StoryHero> Heroes, SessionView? Open);

/// <summary><c>Changed</c>: what the plan was made against is not so any more.</summary>
public enum StorySave { Saved, SameText, Changed, NotAllowed }

/// <summary><paramref name="SessionId"/> is the session the story went into, when saved.</summary>
public sealed record StorySaved(StorySave Result, long? SessionId);

/// <summary>
/// Saves a planned story in one transaction, as the caller, so row-level security decides: everything or nothing. Only
/// the Owner and Co-DMs of a live campaign. The story's text is never stored or logged, only its hash.
/// </summary>
public sealed class StoryRepository(
    IDbContextFactory<AppDbContext> dbf, TimeProvider time, CampaignAccess access, SessionRepository sessions,
    ILiveAnnouncer? live = null)
{
    private readonly CampaignWriter _write = new(dbf, live);

    /// <summary>The heroes of every standing and the open session; null when the caller may not paste a story here.</summary>
    public async Task<StorySource?> ReadAsync(long userId, long campaignId, CancellationToken ct)
    {
        if (!await CanWriteAsync(userId, campaignId, ct)) return null;
        var open = await sessions.TakingAsync(campaignId, ct);
        await using var db = await dbf.CreateDbContextAsync(ct);
        var playing = (await db.Database
                .SqlQuery<long>($"SELECT user_id AS \"Value\" FROM app_session_people({campaignId})")
                .ToListAsync(ct))
            .ToHashSet();
        var heroes = await db.Heroes.AsNoTracking()
            .Where(h => h.CampaignId == campaignId)
            .OrderBy(h => h.Id)
            .Select(h => new { h.Id, h.UserId, h.Name })
            .ToListAsync(ct);
        return new StorySource(
            heroes.Select(h => new StoryHero(h.Id, h.UserId, h.Name, playing.Contains(h.UserId))).ToList(), open);
    }

    /// <summary>
    /// Saves <paramref name="plan"/>, which must be one that can be saved. <paramref name="openSessionId"/> is the open
    /// session the plan was made against, used when the plan goes into it. A text whose <paramref name="hash"/> was saved
    /// before is refused unless <paramref name="again"/>.
    /// </summary>
    public async Task<StorySaved> SaveAsync(
        long userId, long campaignId, StoryPlan plan, string hash, long? openSessionId, bool again, CancellationToken ct)
    {
        if (!plan.CanSave || plan.Date is not { } date || plan.Entries.Any(e => Refusal(e) is not null)
            || SessionRepository.Validate(plan.Title) is not null)
            throw new ArgumentException("The plan can't be saved.", nameof(plan));
        if (!await CanWriteAsync(userId, campaignId, ct)) return new StorySaved(StorySave.NotAllowed, null);
        // A session that was ended or forgotten since the preview takes nothing.
        if (plan.IntoOpenSession
            && (openSessionId is null || (await sessions.TakingAsync(campaignId, ct))?.Id != openSessionId))
            return new StorySaved(StorySave.Changed, null);

        var why = StorySave.Changed;
        var result = await _write.RunInTransactionAsync(
            async db =>
            {
                why = StorySave.Changed;
                // The session lock of SessionRepository.RunAsync.
                await db.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock(7005, {(int)campaignId})", ct);
                var now = time.GetUtcNow().UtcDateTime;
                var pasted = await db.Database.ExecuteSqlAsync($"""
                    INSERT INTO "CampaignStoryPastes" ("CampaignId", "Hash", "PastedAt")
                    VALUES ({campaignId}, {hash}, {now})
                    ON CONFLICT DO NOTHING
                    """, ct);
                if (pasted == 0 && !again)
                {
                    why = StorySave.SameText;
                    return Change.Nothing<long>();
                }

                long sessionId;
                var at = now;
                if (plan.IntoOpenSession)
                {
                    sessionId = openSessionId!.Value;
                    // Held until the commit, so it can't be ended or deleted in between.
                    var stillOpen = await db.Database
                        .SqlQuery<long>($"""
                            SELECT "Id" AS "Value" FROM "CampaignSessions"
                             WHERE "Id" = {sessionId} AND "CampaignId" = {campaignId} AND "EndedAt" IS NULL
                               FOR SHARE
                            """)
                        .ToListAsync(ct);
                    if (stillOpen.Count == 0) return Change.Nothing<long>();
                }
                else
                {
                    // Noon of the day, or now for today (and for a noon that has not come yet).
                    var noon = date.ToDateTime(new TimeOnly(12, 0), DateTimeKind.Utc);
                    if (date < plan.Today && noon <= now) at = noon;
                    var session = new CampaignSession
                    {
                        CampaignId = campaignId,
                        Title = plan.Title,
                        StartedAt = at,
                        EndedAt = at.AddMilliseconds(plan.Entries.Count),
                        FromStory = true,
                        CreatedByUserId = userId,
                        CreatedAt = now,
                        UpdatedAt = now,
                    };
                    db.CampaignSessions.Add(session);
                    await db.SaveChangesAsync(ct);
                    sessionId = session.Id;
                }

                // One millisecond apart, so the journal reads in the order of the text. Saved one by one for that order.
                for (var i = 0; i < plan.Entries.Count; i++)
                {
                    db.Add(Row(plan.Entries[i], userId, campaignId, sessionId, date, at.AddMilliseconds(i)));
                    await db.SaveChangesAsync(ct);
                }

                if (!plan.IntoOpenSession)
                {
                    var heroes = plan.HeroIds.ToArray();
                    var recorded = await db.Database
                        .SqlQuery<bool>($"SELECT app_session_record({campaignId}, {sessionId}, {heroes}) AS \"Value\"")
                        .SingleAsync(ct);
                    if (!recorded) return Change.Nothing<long>();
                }

                return Change.Done(sessionId);
            },
            _ => Signals(userId, campaignId, plan),
            ct);

        return result switch
        {
            Saved<long> saved => new StorySaved(StorySave.Saved, saved.Value),
            NothingToChange => new StorySaved(why, null),
            Conflict => new StorySaved(StorySave.Changed, null),
            Refused => new StorySaved(StorySave.NotAllowed, null),
        };
    }

    private async Task<bool> CanWriteAsync(long userId, long campaignId, CancellationToken ct) =>
        await access.ForAsync(campaignId, userId, ct) is { } info
        && CampaignPermissions.CanWriteSessions(info.Viewer, info.IsArchived);

    /// <summary>The limits of the repositories that write these rows one at a time.</summary>
    private static string? Refusal(StoryEntry entry) => entry.Tag switch
    {
        StoryTag.History => HistoryRepository.Validate(entry.Title, entry.Body),
        StoryTag.Note => NoteRepository.Validate(entry.Title, entry.Body),
        StoryTag.Roll when entry.Roll is { } roll && roll.Label.Length <= RollService.MaxPurposeLength => null,
        _ => "Not an entry.",
    };

    /// <summary>The row of one entry. It names its session, or the database would file it under the open one.</summary>
    private static object Row(
        StoryEntry entry, long userId, long campaignId, long sessionId, DateOnly date, DateTime at) => entry.Tag switch
        {
            StoryTag.History => new CampaignHistoryEntry
            {
                CampaignId = campaignId,
                Title = entry.Title.Trim(),
                SessionDate = date,
                Body = entry.Body,
                CreatedByUserId = userId,
                CreatedAt = at,
                UpdatedAt = at,
                SessionId = sessionId,
            },
            StoryTag.Note => new Note
            {
                UserId = userId,
                CampaignId = campaignId,
                Title = entry.Title,
                Content = entry.Body,
                CreatedAt = at,
                UpdatedAt = at,
                SessionId = sessionId,
            },
            // A typed-in roll: a total under the hero's name, no dice behind it.
            _ => new CampaignLogEntry
            {
                CampaignId = campaignId,
                UserId = userId,
                Kind = CampaignLogKind.Roll,
                Label = entry.Roll!.Label.Length == 0 ? null : entry.Roll.Label,
                CreatedAt = at,
                SessionId = sessionId,
                PayloadJson = JsonSerializer.Serialize(new RollLogPayload(
                    string.Empty, string.Empty, entry.Roll.Total, [], [], nameof(RollMode.Normal),
                    Roller: entry.Roll.Hero, HeroId: entry.Roll.HeroId, FromStory: true)),
            },
        };

    /// <summary>One signal per part that got something.</summary>
    private static IReadOnlyList<LiveSignal> Signals(long userId, long campaignId, StoryPlan plan)
    {
        List<LiveSignal> signals = [LiveSignal.Campaign(campaignId, CampaignPart.Sessions)];
        if (plan.Entries.Any(e => e.Tag == StoryTag.History))
            signals.Add(LiveSignal.Campaign(campaignId, CampaignPart.History));
        if (plan.Entries.Any(e => e.Tag == StoryTag.Roll))
        {
            signals.Add(LiveSignal.Campaign(campaignId, CampaignPart.Log));
            signals.Add(LiveSignal.Campaign(campaignId, CampaignPart.Rolls));
        }

        if (!plan.IntoOpenSession && plan.HeroIds.Count > 0)
            signals.Add(LiveSignal.Campaign(campaignId, CampaignPart.Attendance));
        // The sessions are told above; this adds the writer's notes.
        if (plan.Entries.Any(e => e.Tag == StoryTag.Note))
            signals.AddRange(NoteRepository.Changed(userId, campaignId));
        return signals;
    }
}