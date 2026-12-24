using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

[Collection("postgres")]
public sealed class CampaignLogRoleTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly CampaignLogRepository _repo = new(new TestDb(pg), TimeProvider.System, pg.Gate);

    private static readonly EncounterLogPayload Encounter = new(
        "Deadly", 500, 750, new[] { 3, 3 }, new[] { new EncounterMonsterLog("mm.monster.goblin", "Goblin", 0.25, 50) }, true, null);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private async Task<long> SeedWithEntriesAsync()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var _ = pg.Session.RunAsUser(OwnerId);
        (await _repo.AddEncounterAsync(OwnerId, c, Encounter, "Open roll", hidden: false)).Should().BeGreaterThan(0);
        (await _repo.AddEncounterAsync(OwnerId, c, Encounter, "Secret", hidden: true)).Should().BeGreaterThan(0);
        return c;
    }

    [Fact]
    public async Task CoDm_reveals_and_deletes()
    {
        var c = await SeedWithEntriesAsync();
        long hiddenId;
        await using (var db = pg.NewContext())
            hiddenId = (await db.CampaignLogEntries.SingleAsync(x => x.Hidden, Ct)).Id;

        using (pg.Session.RunAsUser(PlayerId))
        {
            await _repo.RevealAsync(hiddenId, c, PlayerId);
            await _repo.DeleteAsync(hiddenId, c, PlayerId);
        }
        await using (var db = pg.NewContext())
            (await db.CampaignLogEntries.SingleAsync(x => x.Id == hiddenId, Ct)).Hidden.Should().BeTrue("a Player changes nothing");

        using (pg.Session.RunAsUser(CoDmId))
        {
            await _repo.RevealAsync(hiddenId, c, CoDmId);
            (await _repo.GetByCampaignAsync(c, CoDmId)).Single(x => x.Id == hiddenId).Hidden.Should().BeFalse();
            await _repo.DeleteAsync(hiddenId, c, CoDmId);
            (await _repo.GetByCampaignAsync(c, CoDmId)).Should().NotContain(x => x.Id == hiddenId);
        }
    }

    [Fact]
    public async Task A_page_is_counted_in_entries_the_reader_may_see()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using (pg.Session.RunAsUser(OwnerId))
        {
            foreach (var (label, hidden) in new[] { ("old", false), ("middle", false), ("secret", true), ("new", false), ("newest secret", true) })
                await _repo.AddEncounterAsync(OwnerId, c, Encounter, label, hidden);
        }

        using var _ = pg.Session.RunAsUser(PlayerId);
        (await _repo.GetByCampaignAsync(c, PlayerId, take: 3)).Select(e => e.Label).Should().Equal("new", "middle", "old");
    }

    [Fact]
    public async Task An_entry_the_database_refuses_after_the_role_check_adds_nothing_and_tells_nobody()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var live = new RecordingAnnouncer();
        var entries = new GatedDbFactory(new TestDb(pg))
        {
            // Runs after the role check, just before the context that inserts.
            Before = async () =>
            {
                await using var db = pg.NewContext();
                await db.Campaigns.Where(x => x.Id == c)
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.ArchivedAt, DateTime.UtcNow), Ct);
            },
        };
        var repo = new CampaignLogRepository(entries, TimeProvider.System, pg.Gate, live);
        using var _ = pg.Session.RunAsUser(OwnerId);

        (await repo.AddEncounterAsync(OwnerId, c, Encounter, "Late", hidden: false)).Should().Be(0);

        entries.Calls.Should().Be(1);
        live.Campaigns.Should().BeEmpty();
    }
}