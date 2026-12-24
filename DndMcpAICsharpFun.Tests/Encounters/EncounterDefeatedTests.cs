using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

using R = DndMcpAICsharpFun.Features.Encounters.EncounterLibraryRepository;

namespace DndMcpAICsharpFun.Tests.Encounters;

/// <summary>Whether an encounter of a campaign was defeated, as the database holds and guards it.</summary>
[Collection("postgres")]
public sealed class EncounterDefeatedTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly RecordingAnnouncer _live = new();

    private R Repo() => new(new TestDb(pg), TimeProvider.System, _live);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private async Task<IReadOnlyList<CampaignEncounterView>> ListAsync(long campaign)
    {
        using var _ = pg.Session.RunAsUser(OwnerId);
        return await Repo().ListForCampaignAsync(campaign, Ct);
    }

    private async Task<List<global::DndMcpAICsharpFun.Features.Combat.Combat>> FightsAsync()
    {
        await using var db = pg.NewContext();
        return await db.Combats.AsNoTracking().OrderBy(c => c.Id).ToListAsync(Ct);
    }

    [Fact]
    public async Task An_encounter_is_defeated_only_when_an_ended_fight_of_it_says_so()
    {
        var campaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var fresh = await pg.EncounterAsync(campaign, "Fresh");
        var fled = await pg.EncounterAsync(campaign, "Fled");
        var beaten = await pg.EncounterAsync(campaign, "Beaten");
        await pg.FightOfAsync(campaign, fled);
        await pg.FightOfAsync(campaign, beaten, defeated: true);
        await pg.FightOfAsync(campaign, beaten);

        var list = await ListAsync(campaign);

        list.Where(e => e.Defeated).Select(e => e.Id).Should().Equal(beaten);
        list.Select(e => e.Id).Should().Contain([fresh, fled]);
    }

    [Fact]
    public async Task Only_the_dms_of_a_live_campaign_set_a_defeated_encounter_to_not_used()
    {
        foreach (var user in new[] { PlayerId, ViewerId, StrangerId }) await NobodyElseSetsItAsync(user);
        await ArchivedKeepsItAsync();
        foreach (var user in new[] { OwnerId, CoDmId })
        {
            _live.Campaigns.Clear();
            await TheDmSetsItAsync(user);
        }
    }

    private async Task TheDmSetsItAsync(long user)
    {
        await pg.ResetAsync();
        var campaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var encounter = await pg.EncounterAsync(campaign);
        await pg.FightOfAsync(campaign, encounter, defeated: true);
        await pg.FightOfAsync(campaign, encounter, defeated: true);

        EncounterResult result;
        using (pg.Session.RunAsUser(user))
            result = await Repo().SetNotUsedAsync(encounter, Ct);

        result.Error.Should().BeNull();
        (await FightsAsync()).Should().AllSatisfy(f => f.Defeated.Should().BeFalse());
        (await ListAsync(campaign)).Single().Defeated.Should().BeFalse();
        // Without an id: the message reaches players, who know nothing of encounters.
        _live.Campaigns.Should().ContainSingle().Which.Should().Be((campaign, CampaignPart.Encounters, (long?)null));
    }

    private async Task NobodyElseSetsItAsync(long user)
    {
        await pg.ResetAsync();
        var campaign = await SeedCampaignAsync(pg, isPublic: true, archived: false);
        var encounter = await pg.EncounterAsync(campaign);
        await pg.FightOfAsync(campaign, encounter, defeated: true);

        using (pg.Session.RunAsUser(user))
        {
            (await Repo().SetNotUsedAsync(encounter, Ct)).Error.Should().Be(R.NotFound);
            await using var db = new TestDb(pg).CreateDbContext();
            (await db.Combats.ExecuteUpdateAsync(s => s.SetProperty(c => c.Defeated, false), Ct))
                .Should().Be(0, "the database refuses too");
        }

        (await FightsAsync()).Single().Defeated.Should().BeTrue();
        _live.Campaigns.Should().BeEmpty();
    }

    private async Task ArchivedKeepsItAsync()
    {
        await pg.ResetAsync();
        var campaign = await SeedCampaignAsync(pg, isPublic: false, archived: true);
        var encounter = await pg.EncounterAsync(campaign);
        await pg.FightOfAsync(campaign, encounter, defeated: true);

        using (pg.Session.RunAsUser(OwnerId))
            (await Repo().SetNotUsedAsync(encounter, Ct)).Error.Should().Be(R.CampaignNotAllowed);

        (await FightsAsync()).Single().Defeated.Should().BeTrue();
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Removing_a_fought_encounter_keeps_the_fight_and_clears_its_link()
    {
        var campaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var encounter = await pg.EncounterAsync(campaign);
        var fight = await pg.FightOfAsync(campaign, encounter, defeated: true);

        using (pg.Session.RunAsUser(CoDmId))
            (await Repo().RemoveFromCampaignAsync(encounter, Ct)).Error.Should().BeNull();

        var kept = (await FightsAsync()).Single();
        kept.Id.Should().Be(fight);
        kept.CampaignId.Should().Be(campaign);
        kept.CampaignEncounterId.Should().BeNull();
    }

    [Fact]
    public async Task A_fight_cannot_point_at_another_campaigns_encounter()
    {
        var campaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var other = await pg.CampaignAsync(OwnerId, "Other");
        var encounter = await pg.EncounterAsync(other);

        var act = () => pg.FightOfAsync(campaign, encounter);

        await act.Should().ThrowAsync<DbUpdateException>();
    }
}
