using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;

using Microsoft.Extensions.Time.Testing;

namespace DndMcpAICsharpFun.Tests.Persistence;

/// <summary>Every clock-stamped write stores the injected <see cref="TimeProvider"/>'s time, as UTC, against real Postgres.</summary>
[Collection("postgres")]
public sealed class ClockStampTests(PostgresFixture pg) : IAsyncLifetime
{
    private static readonly DateTimeOffset Stamp = new(2026, 1, 2, 3, 4, 5, TimeSpan.Zero);

    private readonly FakeTimeProvider _time = new(Stamp);
    private readonly TestDb _db = new(pg);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static void IsStamp(DateTime actual)
    {
        actual.Should().Be(Stamp.UtcDateTime);
        actual.Kind.Should().Be(DateTimeKind.Utc);
    }

    private async Task<(long user, long campaign)> SeedCampaignAsync()
    {
        var user = await new UserRepository(_db, TimeProvider.System).CreateAsync("dm", TestContext.Current.CancellationToken);
        using var _ = pg.Session.RunAsUser(user);
        var campaign = await new CampaignRepository(_db, TimeProvider.System, pg.Gate).CreateAsync(user, "Camp", "");
        return (user, campaign);
    }

    [Fact]
    public async Task Campaign_Create_StampedFromClock()
    {
        var user = await new UserRepository(_db, TimeProvider.System).CreateAsync("dm", TestContext.Current.CancellationToken);
        using var _ = pg.Session.RunAsUser(user);
        var repo = new CampaignRepository(_db, _time, pg.Gate);

        var id = await repo.CreateAsync(user, "Camp", "");

        IsStamp((await repo.GetByIdAsync(id, user))!.CreatedAt);
    }

    [Fact]
    public async Task Hero_Create_StampedFromClock()
    {
        var (user, campaign) = await SeedCampaignAsync();
        using var _ = pg.Session.RunAsUser(user);
        var repo = new HeroRepository(_db, _time, pg.Gate);

        var id = await repo.CreateAsync(campaign, "Sera");

        IsStamp((await repo.GetByIdAsync(id))!.CreatedAt);
        var snapshots = await repo.GetSnapshotsAsync(user, id);
        snapshots.Should().ContainSingle();
        IsStamp(snapshots[0].CreatedAt);
    }

    [Fact]
    public async Task HeroSnapshot_Save_StampedFromClock()
    {
        var (user, campaign) = await SeedCampaignAsync();
        using var _ = pg.Session.RunAsUser(user);
        var repo = new HeroRepository(_db, _time, pg.Gate);
        var id = await repo.CreateAsync(campaign, "Sera");

        await repo.SaveSnapshotAsync(user, id, 1, "Session 1", new CharacterSheet());

        var snapshots = await repo.GetSnapshotsAsync(user, id);
        snapshots.Should().HaveCount(2);
        snapshots.Should().OnlyContain(s => s.CreatedAt == Stamp.UtcDateTime && s.CreatedAt.Kind == DateTimeKind.Utc);
    }

    [Fact]
    public async Task CampaignLogEntry_AddRoll_StampedFromClock()
    {
        var (user, campaign) = await SeedCampaignAsync();
        using var _ = pg.Session.RunAsUser(user);
        var repo = new CampaignLogRepository(_db, _time, pg.Gate);
        var roll = new RollResult(DiceExpression.Parse("2d6+3"), new[] { 4, 5 }, new[] { 4, 5 }, 3, 12, "2d6+3 = 12");

        await repo.AddRollAsync(user, campaign, roll, "Deception");

        var entries = await repo.GetByCampaignAsync(campaign, user);
        entries.Should().ContainSingle();
        IsStamp(entries[0].CreatedAt);
    }

    [Fact]
    public async Task Note_Create_StampedFromClock()
    {
        using var _ = pg.Session.RunAsUser(1);
        var c = await pg.CampaignAsync(1);
        var repo = new NoteRepository(_db, _time);

        await repo.CreateAsync(1, c, "Session 1", "text", NoteVisibility.Dms);

        var note = (await repo.GetByCampaignAsync(c, 1)).Single();
        IsStamp(note.CreatedAt);
        IsStamp(note.UpdatedAt);
    }

    [Fact]
    public async Task Note_Update_StampedFromClock()
    {
        using var _ = pg.Session.RunAsUser(1);
        var c = await pg.CampaignAsync(1);
        var id = await new NoteRepository(_db, TimeProvider.System).CreateAsync(1, c, "A", "b", NoteVisibility.Dms);
        var repo = new NoteRepository(_db, _time);

        await repo.UpdateAsync(id!.Value, c, 1, "A2", "b2", NoteVisibility.Dms);

        var note = (await repo.GetByCampaignAsync(c, 1)).Single();
        IsStamp(note.UpdatedAt);
        note.CreatedAt.Should().NotBe(Stamp.UtcDateTime);
    }

    [Fact]
    public async Task Combat_Start_StampedFromClock()
    {
        var (user, campaign) = await SeedCampaignAsync();
        using var _ = pg.Session.RunAsUser(user);
        var repo = new CombatRepository(_db, _time, pg.Gate);

        var id = await repo.StartAsync(user, campaign, "Goblins", DndVersion.Edition2014);

        IsStamp((await repo.GetByIdAsync(id!.Value, campaign, user))!.CreatedAt);
    }

    [Fact]
    public async Task Combat_End_StampedFromClock()
    {
        var (user, campaign) = await SeedCampaignAsync();
        using var _ = pg.Session.RunAsUser(user);
        var repo = new CombatRepository(_db, _time, pg.Gate);
        var id = await repo.StartAsync(user, campaign, "Goblins", DndVersion.Edition2014);

        await repo.EndAsync(id!.Value, campaign, user);

        IsStamp((await repo.GetByIdAsync(id.Value, campaign, user))!.EndedAt!.Value);
    }

    [Fact]
    public async Task IngestionRecord_Create_StampedFromClock()
    {
        var tracker = new IngestionTracker(_db, _time);

        var created = await tracker.CreateAsync(NewRecord(), TestContext.Current.CancellationToken);

        IsStamp((await tracker.GetByIdAsync(created.Id, TestContext.Current.CancellationToken))!.CreatedAt);
    }

    [Fact]
    public async Task IngestionRecord_MarkJsonIngested_StampedFromClock() =>
        await IngestedAt_StampedAsync((t, id) => t.MarkJsonIngestedAsync(id, 3, TestContext.Current.CancellationToken));

    [Fact]
    public async Task IngestionRecord_MarkEntitiesIngested_StampedFromClock() =>
        await IngestedAt_StampedAsync((t, id) => t.MarkEntitiesIngestedAsync(id, 3, TestContext.Current.CancellationToken));

    private async Task IngestedAt_StampedAsync(Func<IIngestionTracker, int, Task> mark)
    {
        var tracker = new IngestionTracker(_db, _time);
        var created = await tracker.CreateAsync(NewRecord(), TestContext.Current.CancellationToken);

        await mark(tracker, created.Id);

        IsStamp((await tracker.GetByIdAsync(created.Id, TestContext.Current.CancellationToken))!.IngestedAt!.Value);
    }

    private static IngestionRecord NewRecord() => new()
    {
        FilePath = "/books/x.pdf",
        FileName = "x.pdf",
        FileHash = Guid.NewGuid().ToString("N"),
        Version = "Edition2014",
        DisplayName = "Stamp Book " + Guid.NewGuid().ToString("N"),
    };
}