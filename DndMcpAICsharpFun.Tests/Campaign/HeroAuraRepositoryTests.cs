using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>Aura states behind row-level security: who may change which hero, and what members read back.</summary>
[Collection("postgres")]
public sealed class HeroAuraRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly RecordingAnnouncer _live = new();

    private HeroAuraRepository Repo() => new(new TestDb(pg), _live);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private async Task<long> HeroAsync(long campaignId, long userId)
    {
        await using var db = pg.NewContext();
        var hero = new Hero(0, campaignId, "Hero", TimeProvider.System.GetUtcNow().UtcDateTime) { UserId = userId };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        return hero.Id;
    }

    private async Task<(long Campaign, long OwnHero, long OtherHero)> WorldAsync(bool archived = false)
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: archived);
        return (c, await HeroAsync(c, PlayerId), await HeroAsync(c, OwnerId));
    }

    private async Task<int> RowCountAsync()
    {
        await using var db = pg.NewContext();
        return await db.HeroAuraStates.CountAsync(Ct);
    }

    [Theory]
    [InlineData(OwnerId)]
    [InlineData(CoDmId)]
    public async Task Dm_roles_set_any_hero(long user)
    {
        var (c, own, other) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(user);

        (await Repo().SetAsync(c, own, true, null, Ct)).Should().BeTrue();
        (await Repo().SetAsync(c, other, false, false, Ct)).Should().BeTrue();

        var states = await Repo().ForCampaignAsync(c, Ct);
        states[own].Should().Be(new AuraState(true, true));
        states[other].Should().Be(new AuraState(false, false));
    }

    [Fact]
    public async Task Player_sets_own_hero()
    {
        var (c, own, _) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);

        (await Repo().SetAsync(c, own, true, null, Ct)).Should().BeTrue();
        (await Repo().SetAsync(c, own, null, false, Ct)).Should().BeTrue();

        (await Repo().ForCampaignAsync(c, Ct))[own].Should().Be(new AuraState(true, false));
    }

    [Fact]
    public async Task Player_cannot_set_other_hero()
    {
        var (c, _, other) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);

        (await Repo().SetAsync(c, other, true, null, Ct)).Should().BeFalse();

        (await RowCountAsync()).Should().Be(0);
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Viewer_cannot_set()
    {
        var (c, own, _) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(ViewerId);

        (await Repo().SetAsync(c, own, true, null, Ct)).Should().BeFalse();

        (await RowCountAsync()).Should().Be(0);
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Stranger_cannot_set()
    {
        var (c, own, _) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(StrangerId);

        (await Repo().SetAsync(c, own, true, null, Ct)).Should().BeFalse();

        (await RowCountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task Hero_of_another_campaign_cannot_be_set_through_this_one()
    {
        var (c, _, _) = await WorldAsync();
        var elsewhere = await pg.CampaignAsync(OwnerId, "Elsewhere");
        var foreign = await HeroAsync(elsewhere, OwnerId);
        using var _ = pg.Session.RunAsUser(OwnerId);

        (await Repo().SetAsync(c, foreign, true, null, Ct)).Should().BeFalse();

        (await RowCountAsync()).Should().Be(0);
    }

    [Theory]
    [InlineData(OwnerId)]
    [InlineData(PlayerId)]
    public async Task Archived_campaign_refuses(long user)
    {
        var (c, own, _) = await WorldAsync(archived: true);
        using var _ = pg.Session.RunAsUser(user);

        (await Repo().SetAsync(c, own, true, null, Ct)).Should().BeFalse();

        (await RowCountAsync()).Should().Be(0);
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Read_only_session_refuses_the_change()
    {
        var (c, own, _) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(OwnerId, readOnly: true);

        (await Repo().SetAsync(c, own, true, null, Ct)).Should().BeFalse();

        (await RowCountAsync()).Should().Be(0);
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Members_read_states()
    {
        var (c, own, _) = await WorldAsync();
        using (pg.Session.RunAsUser(OwnerId))
            await Repo().SetAsync(c, own, true, false, Ct);

        foreach (var user in new[] { OwnerId, CoDmId, PlayerId, ViewerId })
        {
            using var _ = pg.Session.RunAsUser(user);
            (await Repo().ForCampaignAsync(c, Ct)).Should().ContainKey(own).WhoseValue.Should().Be(new AuraState(true, false));
        }

        using (pg.Session.RunAsUser(StrangerId))
            (await Repo().ForCampaignAsync(c, Ct)).Should().BeEmpty();
    }

    [Fact]
    public async Task Missing_row_reads_as_absent()
    {
        var (c, own, _) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(OwnerId);

        (await Repo().ForCampaignAsync(c, Ct)).Should().NotContainKey(own);
    }

    [Fact]
    public async Task A_new_row_takes_the_defaults_for_the_value_left_null()
    {
        var (c, own, _) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(OwnerId);

        await Repo().SetAsync(c, own, true, null, Ct);

        (await Repo().ForCampaignAsync(c, Ct))[own].Should().Be(new AuraState(true, AuraState.Default.AuraOn));
    }

    [Fact]
    public async Task Old_campaign_row_is_ignored_after_the_hero_moves()
    {
        var (c, own, _) = await WorldAsync();
        using (pg.Session.RunAsUser(OwnerId))
            await Repo().SetAsync(c, own, true, false, Ct);
        var next = await pg.CampaignAsync(OwnerId, "Next");
        await using (var db = pg.NewContext())
            await db.Heroes.Where(h => h.Id == own).ExecuteUpdateAsync(s => s.SetProperty(h => h.CampaignId, next), Ct);

        using var _ = pg.Session.RunAsUser(OwnerId);
        (await Repo().ForCampaignAsync(c, Ct)).Should().BeEmpty();
        (await Repo().ForCampaignAsync(next, Ct)).Should().BeEmpty();

        // The hero's new campaign can set it afresh; the old values do not carry over.
        (await Repo().SetAsync(next, own, true, null, Ct)).Should().BeTrue();
        (await Repo().ForCampaignAsync(next, Ct))[own].Should().Be(new AuraState(true, AuraState.Default.AuraOn));
    }

    [Fact]
    public async Task A_hero_that_moves_away_and_back_does_not_get_its_old_row_again()
    {
        var (c, own, _) = await WorldAsync();
        using (pg.Session.RunAsUser(OwnerId))
            await Repo().SetAsync(c, own, true, false, Ct);
        var next = await pg.CampaignAsync(OwnerId, "Next");
        await using (var db = pg.NewContext())
        {
            await db.Heroes.Where(h => h.Id == own).ExecuteUpdateAsync(s => s.SetProperty(h => h.CampaignId, next), Ct);
            await db.Heroes.Where(h => h.Id == own).ExecuteUpdateAsync(s => s.SetProperty(h => h.CampaignId, c), Ct);
        }

        using var _ = pg.Session.RunAsUser(OwnerId);
        (await Repo().ForCampaignAsync(c, Ct)).Should().NotContainKey(own);
        (await RowCountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task Saving_a_hero_without_a_campaign_change_keeps_its_row()
    {
        var (c, own, _) = await WorldAsync();
        using (pg.Session.RunAsUser(OwnerId))
            await Repo().SetAsync(c, own, true, false, Ct);
        await using (var db = pg.NewContext())
            await db.Heroes.Where(h => h.Id == own).ExecuteUpdateAsync(s => s.SetProperty(h => h.Name, "Renamed"), Ct);

        (await RowCountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task Public_campaign_viewer_who_is_not_a_member_cannot_set()
    {
        var c = await pg.CampaignAsync(OwnerId, "Open", isPublic: true);
        var hero = await HeroAsync(c, PlayerId);
        using var _ = pg.Session.RunAsUser(StrangerId);

        (await Repo().SetAsync(c, hero, true, null, Ct)).Should().BeFalse();

        (await RowCountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task Hero_campaign_lookup_hides_the_campaign_from_outsiders()
    {
        var (c, own, _) = await WorldAsync();

        async Task<long?> Lookup(long user)
        {
            using var _ = pg.Session.RunAsUser(user);
            await using var db = new TestDb(pg).CreateDbContext();
            return await db.Database.SqlQuery<long?>($"SELECT app_aura_hero_campaign({own}) AS \"Value\"").SingleAsync(Ct);
        }

        (await Lookup(StrangerId)).Should().BeNull();
        (await Lookup(ViewerId)).Should().Be(c);
        (await Lookup(PlayerId)).Should().Be(c);
    }

    [Fact]
    public async Task Rls_refuses_re_pointing_an_existing_row()
    {
        var (c, own, _) = await WorldAsync();
        var elsewhere = await pg.CampaignAsync(OwnerId, "Elsewhere");
        var foreign = await HeroAsync(elsewhere, OwnerId);
        using var _ = pg.Session.RunAsUser(OwnerId);
        await Repo().SetAsync(c, own, true, null, Ct);

        async Task Refused(Func<DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext, Task<int>> update)
        {
            await using var db = new TestDb(pg).CreateDbContext();
            try { await update(db); } catch (Npgsql.PostgresException) { }
        }

        await Refused(db => db.Database.ExecuteSqlAsync($"UPDATE \"HeroAuraStates\" SET \"CampaignId\" = {elsewhere}", Ct));
        await Refused(db => db.Database.ExecuteSqlAsync($"UPDATE \"HeroAuraStates\" SET \"HeroId\" = {foreign}", Ct));

        await using var check = pg.NewContext();
        var row = await check.HeroAuraStates.SingleAsync(Ct);
        (row.HeroId, row.CampaignId).Should().Be((own, c));
    }

    [Fact]
    public async Task Deleting_the_hero_removes_its_row()
    {
        var (c, own, _) = await WorldAsync();
        using (pg.Session.RunAsUser(OwnerId))
            await Repo().SetAsync(c, own, true, null, Ct);

        await using var db = pg.NewContext();
        await db.Heroes.Where(h => h.Id == own).ExecuteDeleteAsync(Ct);

        (await RowCountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task Deleting_the_campaign_removes_its_rows()
    {
        var (c, own, _) = await WorldAsync();
        using (pg.Session.RunAsUser(OwnerId))
            await Repo().SetAsync(c, own, true, null, Ct);

        await using var db = pg.NewContext();
        await db.Campaigns.Where(x => x.Id == c).ExecuteDeleteAsync(Ct);

        (await RowCountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task Dm_of_the_new_campaign_sets_state_after_the_hero_moves()
    {
        var (c, own, _) = await WorldAsync();
        using (pg.Session.RunAsUser(OwnerId))
            await Repo().SetAsync(c, own, true, false, Ct);
        var next = await pg.CampaignAsync(OwnerId, "Next");
        await pg.MemberAsync(next, CoDmId, CampaignRole.CoDm);
        await using (var db = pg.NewContext())
            await db.Heroes.Where(h => h.Id == own).ExecuteUpdateAsync(s => s.SetProperty(h => h.CampaignId, next), Ct);

        using var _ = pg.Session.RunAsUser(CoDmId);
        (await Repo().SetAsync(next, own, true, null, Ct)).Should().BeTrue();

        await using var check = pg.NewContext();
        var row = await check.HeroAuraStates.SingleAsync(Ct);
        row.CampaignId.Should().Be(next);
        (row.InAura, row.AuraOn).Should().Be((true, true));
    }

    [Fact]
    public async Task Announces_party_after_commit()
    {
        var (c, own, _) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);

        await Repo().SetAsync(c, own, true, null, Ct);

        _live.Campaigns.Should().Equal((c, CampaignPart.Party, (long?)own));
    }
}
