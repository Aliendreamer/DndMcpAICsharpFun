using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>What heroes hand each other in the campaign's log and the session journal, and who reads it.</summary>
[Collection("postgres")]
public sealed class HandOverLogTests(PostgresFixture pg) : IAsyncLifetime
{
    private const string Ring = "Ring of Mind Shielding";
    private const long TomId = StrangerId, ThirdId = 7, Watcher = 8;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private long _campaign, _session, _mira, _tom;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _campaign = await SeedCampaignAsync(pg, isPublic: true, archived: false);
        await using var db = pg.NewContext();
        db.Users.Add(new User(ThirdId, $"user{ThirdId}")
        {
            KeycloakSubject = $"sub-{ThirdId}",
            Email = $"user{ThirdId}@example.com",
            CreatedAt = DateTimeOffset.UtcNow,
        });
        var now = DateTime.UtcNow;
        var session = new CampaignSession { CampaignId = _campaign, StartedAt = now, CreatedAt = now, UpdatedAt = now };
        db.CampaignSessions.Add(session);
        await db.SaveChangesAsync(Ct);
        _session = session.Id;
        await pg.MemberAsync(_campaign, TomId, CampaignRole.Player);
        await pg.MemberAsync(_campaign, ThirdId, CampaignRole.Player);
        _mira = await HeroAsync(PlayerId, "Mira", "Rope", new EquipmentLine(Ring, Secret: true));
        _tom = await HeroAsync(TomId, "Tom");
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private async Task<long> HeroAsync(long user, string name, params EquipmentLine[] equipment)
    {
        await using var db = pg.NewContext();
        var hero = new Hero(0, _campaign, name, DateTime.UtcNow) { UserId = user };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        var sheet = new CharacterSheet { Equipment = [.. equipment] };
        db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 0, "Created", 3, DateTime.UtcNow, sheet));
        await db.SaveChangesAsync(Ct);
        await db.HeroStates.Where(s => s.HeroId == hero.Id)
            .ExecuteUpdateAsync(u => u.SetProperty(s => s.Coins.Gold, 20), Ct);
        return hero.Id;
    }

    private IDisposable As(long userId) => pg.Session.RunAsUser(userId, isAdmin: userId == AdminId);

    private HeroRepository Heroes() => new(new TestDb(pg), TimeProvider.System, pg.Gate);

    private CampaignLogRepository Logs() => new(new TestDb(pg), TimeProvider.System, pg.Gate);

    private async Task GiveAsync(string item)
    {
        long seen;
        EquipmentLine line;
        await using (var db = pg.NewContext())
        {
            var version = await db.HeroSnapshots.AsNoTracking().Where(s => s.HeroId == _mira)
                .OrderByDescending(s => s.CreatedAt).FirstAsync(Ct);
            (seen, line) = (version.Id, version.Sheet.Equipment.Single(l => l.Name == item));
        }

        using var _ = As(PlayerId);
        (await new HeroHandOverRepository(new TestDb(pg)).GiveItemAsync(_mira, _tom, seen, line, 1, Ct))
            .Should().Be(HandOverResult.Given);
    }

    private async Task<(string Log, string Journal)> ReadsAsync(long userId)
    {
        using var _ = As(userId);
        var log = await Logs().GetByCampaignAsync(_campaign, userId);
        var journal = await new SessionJournal(new TestDb(pg), pg.Gate).ReadAsync(userId, _campaign, _session, Ct);
        return (
            string.Join(';', log.Select(e => CampaignLogTexts.Read(e)?.Line)),
            string.Join(';', journal!.Where(i => i.Kind == JournalKind.HandOver).Select(i => $"{i.Title} · {i.Detail}")));
    }

    /// <summary>What the reader gets from that hero: the items of the page and the party, and the versions' names.</summary>
    private async Task<string> ItemsAsync(long userId, long heroId)
    {
        using var _ = As(userId);
        var page = (await Heroes().GetVisibleAsync(heroId, userId))?.Hero.LatestSnapshot!.Sheet.EquipmentNames ?? [];
        var party = (await Heroes().GetPartyAsync(_campaign, userId)).Where(h => h.Id == heroId)
            .SelectMany(h => h.LatestSnapshot!.Sheet.EquipmentNames);
        var versions = await Heroes().GetVisibleSnapshotsAsync(heroId, userId);
        return string.Join(';', page.Concat(party)
            .Concat(versions.Select(v => v.SessionLabel)));
    }

    [Fact]
    public async Task An_open_gift_and_coins_are_in_every_members_log_and_journal_and_outlive_the_giver()
    {
        await GiveAsync("Rope");
        using (As(PlayerId))
            await new HeroHandOverRepository(new TestDb(pg)).GiveCoinsAsync(_mira, _tom, Coin.Gold, 10, Ct);

        async Task ExpectAsync()
        {
            foreach (var user in new[] { OwnerId, CoDmId, PlayerId, TomId, ThirdId, ViewerId })
            {
                var (log, journal) = await ReadsAsync(user);
                log.Should().Contain("Handed over · Mira gave Tom Rope", $"user {user}")
                    .And.Contain("Handed over · Mira gave Tom 10 gp");
                journal.Should().Contain("Mira gave Tom Rope", $"user {user}").And.Contain("Mira gave Tom 10 gp");
            }
        }

        using var scope = new AssertionScope();
        await ExpectAsync();
        await using var db = pg.NewContext();
        await db.Heroes.Where(h => h.Id == _mira).ExecuteUpdateAsync(u => u.SetProperty(h => h.Name, "Zed"), Ct);
        await ExpectAsync();
        await db.Heroes.Where(h => h.Id == _mira).ExecuteDeleteAsync(Ct);
        await ExpectAsync();
    }

    [Fact]
    public async Task A_secret_gift_is_read_by_its_new_owner_and_the_DMs_until_it_is_revealed()
    {
        await GiveAsync(Ring);

        using var scope = new AssertionScope();
        foreach (var user in new[] { TomId, OwnerId, CoDmId, AdminId })
        {
            var (log, journal) = await ReadsAsync(user);
            log.Should().Contain($"Mira gave Tom {Ring}", $"user {user}");
            journal.Should().Contain(Ring, $"user {user}");
            (await ItemsAsync(user, _tom)).Should().Contain(Ring, $"user {user}");
        }

        // The giver's player is kept from the new owner's sheet; the others never saw it on either.
        foreach (var user in new[] { PlayerId, ThirdId, ViewerId, Watcher })
        {
            var (log, journal) = await ReadsAsync(user);
            log.Should().BeEmpty($"user {user}");
            journal.Should().BeEmpty($"user {user}");
            (await ItemsAsync(user, _tom)).Should().NotContain(Ring, $"user {user}");
            if (user != PlayerId)
                (await ItemsAsync(user, _mira)).Should().NotContain(Ring, $"user {user}");
        }

        long entry;
        await using (var db = pg.NewContext())
            entry = (await db.CampaignLogEntries.AsNoTracking().SingleAsync(Ct)).Id;
        using (As(OwnerId))
            (await Logs().RevealAsync(entry, _campaign, OwnerId)).Should().Be(GiftResult.Given);

        foreach (var user in new[] { PlayerId, ThirdId, ViewerId })
        {
            var (log, journal) = await ReadsAsync(user);
            log.Should().Contain(Ring, $"user {user}");
            journal.Should().Contain(Ring, $"user {user}");
            (await ItemsAsync(user, _tom)).Should().Contain(Ring, $"user {user}");
        }
    }
}