using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Campaigns.Sessions;

/// <summary>A hero of a person; <paramref name="InSession"/> when it was chosen and its owner joined.</summary>
public sealed record AttendingHero(long HeroId, string Name, bool InSession);

/// <summary>Someone who plays in the campaign; <paramref name="State"/> is null while they have not answered.</summary>
public sealed record AttendingPerson(
    long UserId, string Name, CampaignRole Role, AttendanceState? State, IReadOnlyList<AttendingHero> Heroes);

/// <summary>The session that takes people now, and the Owner, Co-DMs and Players: DMs first, then by name.</summary>
public sealed record Attendance(SessionView Session, IReadOnlyList<AttendingPerson> People);

public enum AttendanceResult { Saved, SessionGone, TakenOut, NotAllowed }

/// <summary>
/// Who joined the campaign's session and with which heroes. The members and admins read it; the database functions
/// check the caller and write it. A change is announced for every campaign it touched, also one the person left.
/// </summary>
public sealed class AttendanceRepository(
    IDbContextFactory<AppDbContext> dbf, ILiveAnnouncer? live = null, IFightLateHeroes? late = null)
{
    private readonly CampaignWriter _write = new(dbf, live);
    private readonly LateHeroes _late = new(dbf, late);

    /// <summary>Null when no session takes anyone, or the caller may not see who plays.</summary>
    public async Task<Attendance?> ReadAsync(long campaignId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        if (await TakingIdAsync(db, campaignId, ct) is not { } sessionId) return null;
        var session = await SessionRepository
            .Views(db, db.CampaignSessions.AsNoTracking().Where(s => s.Id == sessionId))
            .FirstOrDefaultAsync(ct);
        if (session is null) return null;

        var people = await db.Database.SqlQuery<PersonRow>(
            $"SELECT user_id AS \"UserId\", name AS \"Name\", role AS \"Role\" FROM app_session_people({campaignId})")
            .ToListAsync(ct);
        var states = await db.CampaignSessionPlayers.AsNoTracking()
            .Where(p => p.SessionId == sessionId)
            .ToDictionaryAsync(p => p.UserId, p => p.State, ct);
        var chosen = (await db.CampaignSessionHeroes.AsNoTracking()
            .Where(h => h.SessionId == sessionId)
            .Select(h => h.HeroId)
            .ToListAsync(ct)).ToHashSet();
        var heroes = (await db.HeroesOfAnyGame.AsNoTracking()
            .Where(h => h.CampaignId == campaignId && h.Standing == HeroStanding.Active)
            .OrderBy(h => h.Name).ThenBy(h => h.Id)
            .Select(h => new { h.Id, h.UserId, h.Name })
            .ToListAsync(ct)).ToLookup(h => h.UserId);

        var attending = people.Select(p =>
        {
            AttendanceState? state = states.TryGetValue(p.UserId, out var answered) ? answered : null;
            var own = heroes[p.UserId]
                .Select(h => new AttendingHero(h.Id, h.Name, state == AttendanceState.Joined && chosen.Contains(h.Id)))
                .ToList();
            return new AttendingPerson(p.UserId, p.Name, Enum.Parse<CampaignRole>(p.Role), state, own);
        });
        return new Attendance(session, attending
            .OrderBy(p => p.Role == CampaignRole.Player)
            .ThenBy(p => p.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(p => p.UserId)
            .ToList());
    }

    /// <summary>The caller joins with these heroes of theirs; a hero left out is not in the session.</summary>
    public Task<AttendanceResult> JoinAsync(
        long campaignId, long sessionId, IReadOnlyCollection<long> heroIds, CancellationToken ct)
    {
        var heroes = heroIds.ToArray();
        return _late.TellAsync(campaignId, () => SaveAsync($"""
            SELECT result AS "Result", changed AS "Changed"
              FROM app_session_answer({campaignId}, {sessionId}, TRUE, {heroes})
            """, ct), ct);
    }

    public Task<AttendanceResult> NotTodayAsync(long campaignId, long sessionId, CancellationToken ct) =>
        SaveAsync($"""
            SELECT result AS "Result", changed AS "Changed"
              FROM app_session_answer({campaignId}, {sessionId}, FALSE, NULL)
            """, ct);

    /// <summary>For the Owner and Co-DMs: puts a person in, or takes them out.</summary>
    public Task<AttendanceResult> SetPlayerAsync(
        long campaignId, long sessionId, long userId, bool inSession, CancellationToken ct) =>
        _late.TellAsync(campaignId, () => SaveAsync($"""
            SELECT result AS "Result", changed AS "Changed"
              FROM app_session_set_player({campaignId}, {sessionId}, {userId}, {inSession})
            """, ct), ct);

    /// <summary>For the Owner and Co-DMs: switches one hero; putting it in puts its owner in too.</summary>
    public Task<AttendanceResult> SetHeroAsync(
        long campaignId, long sessionId, long heroId, bool inSession, CancellationToken ct) =>
        _late.TellAsync(campaignId, () => SaveAsync($"""
            SELECT result AS "Result", changed AS "Changed"
              FROM app_session_set_hero({campaignId}, {sessionId}, {heroId}, {inSession})
            """, ct), ct);

    /// <summary>The heroes in the session; null when no session takes anyone, so all heroes play.</summary>
    public async Task<IReadOnlySet<long>?> HeroIdsAsync(long campaignId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await HeroIdsAsync(db, campaignId, ct);
    }

    internal static async Task<IReadOnlySet<long>?> HeroIdsAsync(AppDbContext db, long campaignId, CancellationToken ct)
    {
        if (await TakingIdAsync(db, campaignId, ct) is not { } sessionId) return null;
        var ids = await (
                from chosen in db.CampaignSessionHeroes
                where chosen.SessionId == sessionId
                join hero in db.HeroesOfAnyGame on chosen.HeroId equals hero.Id
                join player in db.CampaignSessionPlayers
                    on new { chosen.SessionId, hero.UserId } equals new { player.SessionId, player.UserId }
                where hero.CampaignId == campaignId && hero.Standing == HeroStanding.Active
                    && player.State == AttendanceState.Joined
                select chosen.HeroId)
            .ToListAsync(ct);
        return ids.ToHashSet();
    }

    private static Task<long?> TakingIdAsync(AppDbContext db, long campaignId, CancellationToken ct) =>
        db.Database.SqlQuery<long?>($"SELECT app_session_taking({campaignId}) AS \"Value\"").SingleAsync(ct);

    private async Task<AttendanceResult> SaveAsync(FormattableString call, CancellationToken ct)
    {
        var written = await _write.RunAsync(
            async db => Change.Done((await db.Database.SqlQuery<SavedRow>(call).ToListAsync(ct)).Single()),
            row => row.Changed.Select(id => LiveSignal.Campaign(id, CampaignPart.Attendance)).ToList(),
            ct);
        return written is Saved<SavedRow> saved
            ? Enum.Parse<AttendanceResult>(saved.Value.Result)
            : AttendanceResult.NotAllowed;
    }

    private sealed class PersonRow
    {
        public long UserId { get; set; }
        public string Name { get; set; } = "";
        public string Role { get; set; } = "";
    }

    private sealed class SavedRow
    {
        public string Result { get; set; } = "";
        public long[] Changed { get; set; } = [];
    }
}