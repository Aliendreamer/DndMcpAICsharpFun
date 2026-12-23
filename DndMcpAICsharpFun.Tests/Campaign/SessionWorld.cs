using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.Extensions.Time.Testing;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

using CombatEntity = DndMcpAICsharpFun.Features.Combat.Combat;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>The session repository and the sources of a session's journal, on one clock the test moves.</summary>
internal sealed class SessionWorld(PostgresFixture pg)
{
    public FakeTimeProvider Clock { get; } = new(new DateTimeOffset(2026, 5, 1, 18, 0, 0, TimeSpan.Zero));
    public RecordingAnnouncer Live { get; } = new();

    public DateTime Now => Clock.GetUtcNow().UtcDateTime;

    public SessionRepository Sessions => new(new TestDb(pg), Clock, pg.Gate, Live);
    public HistoryRepository History => new(new TestDb(pg), Clock);
    public NoteRepository Notes => new(new TestDb(pg), Clock);
    public CampaignLogRepository Log => new(new TestDb(pg), Clock, pg.Gate, session: pg.Session);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async Task SeedUsersAsync()
    {
        await pg.ResetAsync();
        await using var db = pg.NewContext();
        foreach (var id in new[] { OwnerId, CoDmId, PlayerId, ViewerId, StrangerId, AdminId })
            db.Users.Add(new User(id, $"user{id}")
            {
                KeycloakSubject = $"sub-{id}", Email = $"user{id}@example.com", CreatedAt = DateTimeOffset.UtcNow,
            });
        await db.SaveChangesAsync(Ct);
    }

    public Task<long> CampaignAsync(bool isPublic = false, bool archived = false) => SeedCampaignAsync(pg, isPublic, archived);

    public async Task<T> AsAsync<T>(long user, Func<Task<T>> act, bool admin = false)
    {
        using var _ = pg.Session.RunAsUser(user, isAdmin: admin);
        return await act();
    }

    public async Task<SessionView> RunAsync(long campaign, long user = OwnerId) =>
        (await AsAsync(user, () => Sessions.RunAsync(user, campaign, Ct)))
        ?? throw new InvalidOperationException("the session did not start");

    public Task<long> HistoryAsync(long campaign, string title = "Entry", long user = OwnerId) =>
        AsAsync(user, async () => (await History.AddAsync(user, campaign, title, DateOnly.FromDateTime(Now), "body"))!.Value);

    public Task<long> NoteAsync(long campaign, long user = PlayerId, string title = "Note") =>
        AsAsync(user, async () => (await Notes.CreateAsync(user, campaign, title, "text"))!.Value);

    /// <summary>A table roll, written in system mode as the table actor does.</summary>
    public Task<long> RollAsync(long campaign, long user = PlayerId, string label = "Aria", int face = 12, bool hidden = false)
    {
        DicePool.TryCreate(new Dictionary<int, int> { [20] = 1 }, RollMode.Normal, 0, out var pool, out _);
        var result = new PoolResult(pool, [new(20, face, true)], 0, face);
        return hidden
            ? AsAsync(OwnerId, async () =>
            {
                await using var db = new TestDb(pg).CreateDbContext();
                var entry = new CampaignLogEntry
                {
                    CampaignId = campaign, UserId = OwnerId, Kind = CampaignLogKind.Roll, Label = label, Hidden = true,
                    CreatedAt = Now,
                    PayloadJson = System.Text.Json.JsonSerializer.Serialize(
                        CampaignLogRepository.PayloadWithResult(Payload, result, rerolled: false)),
                };
                db.CampaignLogEntries.Add(entry);
                await db.SaveChangesAsync(Ct);
                return entry.Id;
            })
            : Log.AddTableRollAsync(campaign, user, result, Payload, label);
    }

    private static RollLogPayload Payload => new("", "", 0, [], [], "Normal");

    public async Task<long> EncounterAsync(long campaign, string name = "Ambush")
    {
        await using var db = pg.NewContext();
        var row = new CampaignEncounter
        {
            CampaignId = campaign, Name = name, AddedAt = Now, Rated = Difficulty.Hard,
            Monsters = [new EncounterMonster("mm.goblin", "Goblin", 3, 0.25, 50)],
        };
        db.CampaignEncounters.Add(row);
        await db.SaveChangesAsync(Ct);
        return row.Id;
    }

    public async Task<long> FightAsync(long campaign, DateTime began, DateTime? ended = null)
    {
        await using var db = pg.NewContext();
        var row = new CombatEntity
        {
            CampaignId = campaign, UserId = OwnerId, Name = "Fight", Edition = DndVersion.Edition2014,
            Status = ended is null ? CombatStatus.Active : CombatStatus.Ended, CreatedAt = began, EndedAt = ended,
        };
        db.Combats.Add(row);
        await db.SaveChangesAsync(Ct);
        return row.Id;
    }
}
