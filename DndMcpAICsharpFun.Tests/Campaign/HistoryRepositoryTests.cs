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
            (await _repo.UpdateAsync(id, c, "New", Day.AddDays(1), "text")).Should().BeTrue();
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
            (await _repo.UpdateAsync(id, c, "x", Day, "x")).Should().BeFalse();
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
            (await _repo.UpdateAsync(id, c, "x", Day, "x")).Should().BeFalse();
            (await _repo.DeleteAsync(id, c)).Should().BeFalse();
        }

        (await PageAsAsync(OwnerId, c)).Entries.Single().Title.Should().Be("Old");
    }

    [Fact]
    public async Task Deleting_the_campaign_removes_its_entries()
    {
        using var _ = pg.Session.RunAsUser(OwnerId);
        var campaigns = new CampaignRepository(new TestDb(pg), TimeProvider.System, pg.Gate);
        var c = await campaigns.CreateAsync(OwnerId, "C", "");
        await _repo.AddAsync(OwnerId, c, "t", Day, "b");

        (await campaigns.DeleteAsync(c, OwnerId)).Should().BeTrue();

        await using var db = pg.NewContext();
        db.CampaignHistoryEntries.Should().BeEmpty();
    }

    [Fact]
    public async Task Writing_to_a_campaign_that_was_deleted_is_refused()
    {
        using var _ = pg.Session.RunAsUser(OwnerId);
        var campaigns = new CampaignRepository(new TestDb(pg), TimeProvider.System, pg.Gate);
        var c = await campaigns.CreateAsync(OwnerId, "C", "");
        (await campaigns.DeleteAsync(c, OwnerId)).Should().BeTrue();

        (await _repo.AddAsync(OwnerId, c, "t", Day, "b")).Should().BeNull();
    }

    [Fact]
    public async Task Invalid_text_is_refused_without_touching_the_database()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var _ = pg.Session.RunAsUser(OwnerId);

        (await _repo.AddAsync(OwnerId, c, "", Day, "b")).Should().BeNull();
        var id = await AddAsAsync(OwnerId, c);
        (await _repo.UpdateAsync(id, c, new string('x', 121), Day, "b")).Should().BeFalse();
    }

    [Fact]
    public void Validate_gives_a_sentence_or_null()
    {
        HistoryRepository.Validate("", "b").Should().Be("Give the entry a title.");
        HistoryRepository.Validate("   ", "b").Should().Be("Give the entry a title.");
        HistoryRepository.Validate(new string('x', 121), "b").Should().Be("Keep the title to 120 characters.");
        HistoryRepository.Validate(new string('x', 120), "b").Should().BeNull();
        HistoryRepository.Validate("t", new string('x', 20001)).Should().Be("Keep the text to 20,000 characters.");
        HistoryRepository.Validate("t", new string('x', 20000)).Should().BeNull();
    }
}
