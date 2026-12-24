using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Tests.Persistence;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

[Collection("postgres")]
public sealed class HistoryRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private static readonly DateOnly Day = new(2026, 3, 1);
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly HistoryRepository _repo = new(new TestDb(pg), TimeProvider.System);

    public async ValueTask InitializeAsync()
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
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private async Task<long> AddAsAsync(long user, long campaign, string title = "Session", DateOnly? day = null)
    {
        using var _ = pg.Session.RunAsUser(user);
        return (await _repo.AddAsync(user, campaign, title, day ?? Day, "body")).Should().NotBeNull().And.Subject!.Value;
    }

    private async Task<HistoryPage> PageAsAsync(long user, long campaign, HistoryCursor? before = null, bool admin = false)
    {
        using var _ = pg.Session.RunAsUser(user, isAdmin: admin);
        return await _repo.ListPageAsync(campaign, before);
    }

    [Fact]
    public async Task Owner_adds_and_lists()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var id = await AddAsAsync(OwnerId, c, "  The inn  ");

        var page = await PageAsAsync(PlayerId, c);

        page.HasOlder.Should().BeFalse();
        var e = page.Entries.Should().ContainSingle().Subject;
        e.Id.Should().Be(id);
        e.Title.Should().Be("The inn");
        e.Body.Should().Be("body");
        e.SessionDate.Should().Be(Day);
        e.CreatedByUserId.Should().Be(OwnerId);
    }

    [Fact]
    public async Task CoDm_edits_and_delete_removes()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var id = await AddAsAsync(OwnerId, c);

        using (pg.Session.RunAsUser(CoDmId))
            (await SaveAsync(id, c, "New", Day.AddDays(1), "text")).Should().Be(HistorySave.Saved);
        var e = (await PageAsAsync(OwnerId, c)).Entries.Single();
        e.Title.Should().Be("New");
        e.SessionDate.Should().Be(Day.AddDays(1));
        e.Body.Should().Be("text");

        using (pg.Session.RunAsUser(CoDmId))
            (await _repo.DeleteAsync(id, c)).Should().BeTrue();
        (await PageAsAsync(OwnerId, c)).Entries.Should().BeEmpty();
    }

    [Fact]
    public async Task Paging_gives_20_then_the_rest()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        for (var i = 0; i < 25; i++) await AddAsAsync(OwnerId, c, $"S{i}", Day.AddDays(i));

        var first = await PageAsAsync(ViewerId, c);
        first.Entries.Should().HaveCount(20);
        first.HasOlder.Should().BeTrue();
        first.Entries[0].Title.Should().Be("S24");

        var last = first.Entries[^1];
        var second = await PageAsAsync(ViewerId, c, new HistoryCursor(last.SessionDate, last.Id));
        second.Entries.Should().HaveCount(5);
        second.HasOlder.Should().BeFalse();
        second.Entries[^1].Title.Should().Be("S0");
    }

    [Fact]
    public async Task Same_date_lists_newest_id_first()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await AddAsAsync(OwnerId, c, "first");
        await AddAsAsync(OwnerId, c, "second");

        (await PageAsAsync(OwnerId, c)).Entries.Select(e => e.Title).Should().Equal("second", "first");
    }

    [Fact]
    public async Task Player_and_viewer_writes_are_refused()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var id = await AddAsAsync(OwnerId, c);

        foreach (var who in new[] { PlayerId, ViewerId, StrangerId })
        {
            using var _ = pg.Session.RunAsUser(who);
            (await _repo.AddAsync(who, c, "x", Day, "x")).Should().BeNull();
            (await SaveAsync(id, c, "x", Day, "x")).Should().Be(HistorySave.Refused);
            (await _repo.DeleteAsync(id, c)).Should().BeFalse();
        }

        (await PageAsAsync(OwnerId, c)).Entries.Single().Title.Should().Be("Session");
    }

    [Fact]
    public async Task Public_watcher_reads_a_public_campaign_and_a_stranger_reads_a_private_one_not()
    {
        var pub = await SeedCampaignAsync(pg, isPublic: true, archived: false);
        var priv = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await AddAsAsync(OwnerId, pub);
        await AddAsAsync(OwnerId, priv);

        (await PageAsAsync(StrangerId, pub)).Entries.Should().ContainSingle();
        (await PageAsAsync(StrangerId, priv)).Entries.Should().BeEmpty();
        (await PageAsAsync(AdminId, priv, admin: true)).Entries.Should().ContainSingle();
    }

    [Fact]
    public async Task Archived_campaign_refuses_writes_but_reads()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: true);
        await using (var db = pg.NewContext())
        {
            db.CampaignHistoryEntries.Add(new CampaignHistoryEntry
            {
                CampaignId = c, Title = "Old", SessionDate = Day, Body = "b", CreatedByUserId = OwnerId,
                CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow,
            });
            await db.SaveChangesAsync(Ct);
        }

        var id = (await PageAsAsync(PlayerId, c)).Entries.Single().Id;
        using (pg.Session.RunAsUser(OwnerId))
        {
            (await _repo.AddAsync(OwnerId, c, "x", Day, "x")).Should().BeNull();
            (await SaveAsync(id, c, "x", Day, "x")).Should().Be(HistorySave.Refused);
            (await _repo.DeleteAsync(id, c)).Should().BeFalse();
        }

        (await PageAsAsync(OwnerId, c)).Entries.Single().Title.Should().Be("Old");
    }

    [Fact]
    public async Task Invalid_text_is_refused_without_touching_the_database()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var _ = pg.Session.RunAsUser(OwnerId);

        (await _repo.AddAsync(OwnerId, c, "", Day, "b")).Should().BeNull();
        var id = await AddAsAsync(OwnerId, c);
        (await SaveAsync(id, c, new string('x', 121), Day, "b")).Should().Be(HistorySave.Refused);
    }

    [Fact]
    public async Task A_save_over_a_newer_version_writes_nothing()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var id = await AddAsAsync(OwnerId, c);
        var opened = (await PageAsAsync(OwnerId, c)).Entries.Single().UpdatedAt;
        using (pg.Session.RunAsUser(CoDmId))
            (await _repo.UpdateAsync(id, c, opened, "Theirs", Day, "theirs")).Should().Be(HistorySave.Saved);

        using var owner = pg.Session.RunAsUser(OwnerId);
        (await _repo.UpdateAsync(id, c, opened, "Mine", Day, "mine")).Should().Be(HistorySave.Stale);
        (await _repo.GetAsync(id, c))!.Body.Should().Be("theirs");
        (await SaveAsync(id, c, "Mine", Day, "mine")).Should().Be(HistorySave.Saved, "over the version read now");
    }

    /// <summary>A save by whoever opens the entry right now (an entry they cannot see has no version to open).</summary>
    private async Task<HistorySave> SaveAsync(long id, long campaign, string title, DateOnly day, string body) =>
        await _repo.UpdateAsync(
            id, campaign, (await _repo.GetAsync(id, campaign))?.UpdatedAt ?? default, title, day, body);

    [Fact]
    public async Task Deleting_the_campaign_removes_its_entries_and_refuses_new_ones()
    {
        using var _ = pg.Session.RunAsUser(OwnerId);
        var campaigns = new CampaignRepository(new TestDb(pg), TimeProvider.System, pg.Gate);
        var c = await campaigns.CreateAsync(OwnerId, "C", "");
        await _repo.AddAsync(OwnerId, c, "t", Day, "b");

        (await campaigns.DeleteAsync(c, OwnerId)).Should().BeTrue();

        await using var db = pg.NewContext();
        db.CampaignHistoryEntries.Should().BeEmpty();
        (await _repo.AddAsync(OwnerId, c, "t", Day, "b")).Should().BeNull();
    }
}
