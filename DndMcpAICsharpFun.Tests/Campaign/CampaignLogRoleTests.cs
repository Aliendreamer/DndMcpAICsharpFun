using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

[Collection("postgres")]
public sealed class CampaignLogRoleTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly CampaignLogRepository _repo = new(new TestDb(pg), TimeProvider.System, pg.Gate);

    private static readonly RollResult Roll = new(DiceExpression.Parse("1d20"), new[] { 11 }, new[] { 11 }, 0, 11, "1d20 = 11");

    private static readonly EncounterLogPayload Encounter = new(
        "Deadly", 500, 750, new[] { 3, 3 }, new[] { new EncounterMonsterLog("mm.monster.goblin", "Goblin", 0.25, 50) }, true, null);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private async Task<long> SeedWithEntriesAsync()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var _ = pg.Session.RunAsUser(OwnerId);
        (await _repo.AddRollAsync(OwnerId, c, Roll, "Open roll")).Should().BeGreaterThan(0);
        (await _repo.AddEncounterAsync(OwnerId, c, Encounter, "Secret", hidden: true)).Should().BeGreaterThan(0);
        return c;
    }

    [Fact]
    public async Task Player_reads_unhidden_log_only()
    {
        var c = await SeedWithEntriesAsync();

        using (pg.Session.RunAsUser(PlayerId))
            (await _repo.GetByCampaignAsync(c, PlayerId)).Should().ContainSingle().Which.Label.Should().Be("Open roll");
        using (pg.Session.RunAsUser(ViewerId))
            (await _repo.GetByCampaignAsync(c, ViewerId)).Should().ContainSingle().Which.Hidden.Should().BeFalse();
        using (pg.Session.RunAsUser(CoDmId))
            (await _repo.GetByCampaignAsync(c, CoDmId)).Should().HaveCount(2);
        using (pg.Session.RunAsUser(OwnerId))
            (await _repo.GetByCampaignAsync(c, OwnerId)).Should().HaveCount(2);
        using (pg.Session.RunAsUser(StrangerId))
            (await _repo.GetByCampaignAsync(c, StrangerId)).Should().BeEmpty();
    }

    [Fact]
    public async Task Player_adds_own_roll_not_hidden()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var _ = pg.Session.RunAsUser(PlayerId);

        (await _repo.AddRollAsync(PlayerId, c, Roll, "Mine")).Should().BeGreaterThan(0);
        (await _repo.AddRollAsync(PlayerId, c, Roll, "Secret roll", hidden: true)).Should().Be(0);
        (await _repo.AddEncounterAsync(PlayerId, c, Encounter, "Nope", hidden: false)).Should().Be(0);

        await using var db = pg.NewContext();
        var rows = await db.CampaignLogEntries.AsNoTracking().ToListAsync(Ct);
        rows.Should().ContainSingle().Which.UserId.Should().Be(PlayerId);
    }

    [Fact]
    public async Task Viewer_cannot_add_log_entry()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var _ = pg.Session.RunAsUser(ViewerId);

        (await _repo.AddRollAsync(ViewerId, c, Roll, "Hm")).Should().Be(0);

        await using var db = pg.NewContext();
        (await db.CampaignLogEntries.AnyAsync(Ct)).Should().BeFalse();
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
    public async Task Archived_campaign_takes_no_log_entry()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: true);
        using var _ = pg.Session.RunAsUser(OwnerId);

        (await _repo.AddRollAsync(OwnerId, c, Roll, "Late")).Should().Be(0);
    }
}