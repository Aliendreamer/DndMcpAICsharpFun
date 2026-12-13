using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Auth.Admin;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;

using NSubstitute;
using NSubstitute.ExceptionExtensions;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.Auth;

[Collection("postgres")]
public sealed class UserPurgeServiceTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 12, 14, 9, 0, 0, TimeSpan.Zero));
    private readonly IKeycloakAdminClient _kc = Substitute.For<IKeycloakAdminClient>();
    private UserRepository _repo = null!;
    private UserPurgeService _svc = null!;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        var dbf = new TestDb(pg);
        _repo = new UserRepository(dbf, _clock);
        var status = new UserStatusCache(_repo, new FusionCache(new FusionCacheOptions()));
        _svc = new UserPurgeService(dbf, _kc, status, NullLogger<UserPurgeService>.Instance);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private async Task<long> SeedDeletedUser(string subject, DateTimeOffset purgeAfter)
    {
        var id = await _repo.CreateLinkedAsync(subject, subject, null, Ct);
        await _repo.SetStatusAsync(id, UserStatus.Deleted, _clock.GetUtcNow().AddMonths(-6), purgeAfter, Ct);
        return id;
    }

    /// <summary>Realistic rows for one user: a campaign with everything hanging off it plus campaign-less rows.</summary>
    private async Task SeedRows(long userId)
    {
        await using var db = pg.NewContext();
        var now = DateTime.UtcNow;

        var campaign = db.Campaigns.Add(new global::DndMcpAICsharpFun.Domain.Campaign(0, userId, "Camp", "d", now)).Entity;
        await db.SaveChangesAsync(Ct);

        var hero = db.Heroes.Add(new Hero(0, campaign.Id, "Hero", now) { UserId = userId }).Entity;
        var practice = db.Heroes.Add(new Hero(0, null, "Practice", now) { UserId = userId, PracticeEdition = DndVersion.Edition2024 }).Entity;
        await db.SaveChangesAsync(Ct);

        db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 1, "s1", 1, now, new CharacterSheet()));
        db.HeroSnapshots.Add(new HeroSnapshot(0, practice.Id, 1, "s1", 1, now, new CharacterSheet()));
        db.Notes.Add(new Note { UserId = userId, CampaignId = campaign.Id, Title = "t", Content = "c", CreatedAt = now, UpdatedAt = now });
        db.CampaignLogEntries.Add(new CampaignLogEntry { UserId = userId, CampaignId = campaign.Id, Kind = CampaignLogKind.Roll, PayloadJson = "{}", CreatedAt = now });
        db.ChatTurns.Add(new ChatTurn { UserId = userId, CampaignId = campaign.Id, HeroId = hero.Id, Role = "user", Content = "hi", CreatedAt = now });
        db.ChatTurns.Add(new ChatTurn { UserId = userId, Role = "user", Content = "campaign-less", CreatedAt = now });
        db.ChatNotes.Add(new ChatNotes { UserId = userId, CampaignId = campaign.Id, Notes = "n", UpdatedAt = now });
        db.ChatNotes.Add(new ChatNotes { UserId = userId, Notes = "n", UpdatedAt = now });
        var combat = db.Combats.Add(new global::DndMcpAICsharpFun.Features.Combat.Combat { UserId = userId, CampaignId = campaign.Id, Name = "Fight", Edition = DndVersion.Edition2014, Status = CombatStatus.Active, CreatedAt = now }).Entity;
        await db.SaveChangesAsync(Ct);
        db.Combatants.Add(new Combatant { CombatId = combat.Id, Name = "Goblin", MaxHp = 7, CurrentHp = 7 });

        var linked = db.Bastions.Add(new Bastion { UserId = userId, Name = "Keep", CampaignId = campaign.Id, CreatedAt = now }).Entity;
        var loose = db.Bastions.Add(new Bastion { UserId = userId, Name = "Loose", CreatedAt = now }).Entity;
        await db.SaveChangesAsync(Ct);
        db.BastionTurns.Add(new BastionTurn { BastionId = linked.Id, Number = 1, CreatedAt = now });
        db.BastionHeroes.Add(new BastionHero(loose.Id, practice.Id));

        db.McpApiKeys.Add(new McpApiKey { UserId = userId, Name = "k", KeyHash = $"hash-{userId}", Prefix = "dndmcp_", CreatedAt = _clock.GetUtcNow() });
        db.BookReadingPositions.Add(new BookReadingPosition { UserId = userId, BookKey = "phb", PdfPage = 3, UpdatedAt = now });
        await db.SaveChangesAsync(Ct);
    }

    private static async Task<int[]> Counts(AppDbContext db, long userId) =>
    [
        await db.Campaigns.CountAsync(x => x.UserId == userId),
        await db.Heroes.CountAsync(x => x.UserId == userId),
        await db.HeroSnapshots.CountAsync(s => db.Heroes.Any(h => h.Id == s.HeroId && h.UserId == userId)),
        await db.Notes.CountAsync(x => x.UserId == userId),
        await db.CampaignLogEntries.CountAsync(x => x.UserId == userId),
        await db.ChatTurns.CountAsync(x => x.UserId == userId),
        await db.ChatNotes.CountAsync(x => x.UserId == userId),
        await db.Combats.CountAsync(x => x.UserId == userId),
        await db.Combatants.CountAsync(x => db.Combats.Any(c => c.Id == x.CombatId && c.UserId == userId)),
        await db.Bastions.CountAsync(x => x.UserId == userId),
        await db.BastionTurns.CountAsync(t => db.Bastions.Any(b => b.Id == t.BastionId && b.UserId == userId)),
        await db.BastionHeroes.CountAsync(l => db.Bastions.Any(b => b.Id == l.BastionId && b.UserId == userId)),
        await db.McpApiKeys.CountAsync(x => x.UserId == userId),
        await db.BookReadingPositions.CountAsync(x => x.UserId == userId),
    ];

    [Fact]
    public async Task Purge_removes_all_owned_rows_and_keycloak_account()
    {
        var a = await SeedDeletedUser("kc-a", _clock.GetUtcNow().AddDays(-1));
        var b = await _repo.CreateLinkedAsync("kc-b", "bob", null, Ct);
        await SeedRows(a);
        await SeedRows(b);
        await using var db = pg.NewContext();
        var bBefore = await Counts(db, b);
        bBefore.Should().OnlyContain(c => c > 0, "every kind of row is seeded for B");

        var purged = await _svc.PurgeAsync(a, Ct);

        purged.Should().BeTrue();
        (await Counts(db, a)).Should().OnlyContain(c => c == 0);
        (await db.Users.AnyAsync(u => u.Id == a, Ct)).Should().BeFalse();
        (await Counts(db, b)).Should().Equal(bBefore);
        (await db.Users.AnyAsync(u => u.Id == b, Ct)).Should().BeTrue();
        await _kc.Received(1).DeleteUserAsync("kc-a", Arg.Any<CancellationToken>());
        await _kc.DidNotReceive().DeleteUserAsync("kc-b", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Purge_refuses_a_user_that_is_not_deleted()
    {
        var active = await _repo.CreateLinkedAsync("kc-x", "xena", null, Ct);

        (await _svc.PurgeAsync(active, Ct)).Should().BeFalse();

        (await _repo.GetAsync(active, Ct)).Should().NotBeNull();
        await _kc.DidNotReceiveWithAnyArgs().DeleteUserAsync(default!, Ct);
    }

    [Fact]
    public async Task Keycloak_failure_after_commit_is_logged_and_the_rows_stay_gone()
    {
        var a = await SeedDeletedUser("kc-a", _clock.GetUtcNow().AddDays(-1));
        _kc.DeleteUserAsync("kc-a", Arg.Any<CancellationToken>()).ThrowsAsync(new KeycloakAdminException("down"));

        (await _svc.PurgeAsync(a, Ct)).Should().BeTrue();

        (await _repo.GetAsync(a, Ct)).Should().BeNull();
    }

    [Fact]
    public void Purge_covers_every_entity_with_UserId()
    {
        using var db = pg.NewContext();

        var withUserId = db.Model.GetEntityTypes()
            .Where(t => t.FindProperty("UserId") is not null)
            .Select(t => t.ClrType)
            .ToList();

        withUserId.Should().NotBeEmpty();
        withUserId.Should().OnlyContain(t => UserPurgeService.CoveredEntityTypes.Contains(t),
            "a per-user table missing from the purge would leak data after the account is deleted");
    }

    [Fact]
    public async Task Worker_purges_only_due_users()
    {
        var due = await SeedDeletedUser("kc-due", _clock.GetUtcNow().AddDays(-1));
        var later = await SeedDeletedUser("kc-later", _clock.GetUtcNow().AddDays(30));
        var active = await _repo.CreateLinkedAsync("kc-active", "amy", null, Ct);
        var worker = new UserPurgeWorker(_repo, _svc, _clock, NullLogger<UserPurgeWorker>.Instance, TimeSpan.Zero);

        await worker.StartAsync(Ct);
        await WaitUntil(async () => await _repo.GetAsync(due, Ct) is null);
        await worker.StopAsync(Ct);

        (await _repo.GetAsync(later, Ct)).Should().NotBeNull();
        (await _repo.GetAsync(active, Ct)).Should().NotBeNull();
        await _kc.Received(1).DeleteUserAsync("kc-due", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Worker_runs_again_after_a_day()
    {
        var worker = new UserPurgeWorker(_repo, _svc, _clock, NullLogger<UserPurgeWorker>.Instance, TimeSpan.Zero);
        await worker.StartAsync(Ct);
        await Task.Delay(300, Ct);
        var next = await SeedDeletedUser("kc-next", _clock.GetUtcNow().AddHours(1));

        _clock.Advance(TimeSpan.FromHours(24));
        await WaitUntil(async () => await _repo.GetAsync(next, Ct) is null);
        await worker.StopAsync(Ct);

        (await _repo.GetAsync(next, Ct)).Should().BeNull();
    }

    [Fact]
    public async Task One_failure_does_not_stop_the_others()
    {
        var first = await SeedDeletedUser("kc-1", _clock.GetUtcNow().AddDays(-2));
        var second = await SeedDeletedUser("kc-2", _clock.GetUtcNow().AddDays(-1));
        _kc.DeleteUserAsync("kc-1", Arg.Any<CancellationToken>()).ThrowsAsync(new InvalidOperationException("boom"));
        var worker = new UserPurgeWorker(_repo, _svc, _clock, NullLogger<UserPurgeWorker>.Instance, TimeSpan.Zero);

        await worker.RunOnceAsync(Ct);

        (await _repo.GetAsync(first, Ct)).Should().BeNull("its rows were committed before Keycloak threw");
        (await _repo.GetAsync(second, Ct)).Should().BeNull();
        await _kc.Received(1).DeleteUserAsync("kc-2", Arg.Any<CancellationToken>());
    }

    private static async Task WaitUntil(Func<Task<bool>> condition)
    {
        var deadline = DateTime.UtcNow.AddSeconds(15);
        while (!await condition())
        {
            if (DateTime.UtcNow > deadline) throw new TimeoutException("condition not met");
            await Task.Delay(50, TestContext.Current.CancellationToken);
        }
    }
}