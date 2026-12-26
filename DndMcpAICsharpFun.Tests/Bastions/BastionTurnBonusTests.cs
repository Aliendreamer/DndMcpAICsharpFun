using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using Xunit;

using static DndMcpAICsharpFun.Tests.Components.ComponentWorld;

namespace DndMcpAICsharpFun.Tests.Bastions;

/// <summary>The bonuses of a turn are saved with it, by who may give them.</summary>
[Collection("postgres")]
public sealed class BastionTurnBonusTests(PostgresFixture pg) : IAsyncLifetime
{
    private const long Player = CampaignAccessWorld.PlayerId;
    private const long CoDm = CampaignAccessWorld.CoDmId;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private sealed class Data : IBastionDataSource
    {
        public Task<IReadOnlyList<FacilityData>> GetFacilitiesAsync(CancellationToken ct) =>
            Task.FromResult(BastionBonusWorld.Facilities);

        public Task<BastionRules> GetRulesAsync(CancellationToken ct) => Task.FromResult(new BastionRules(
            [new SlotRow(5, 5)], new Dictionary<FacilitySpace, GpDays>(), [], new Dictionary<string, GpDays>(), []));
    }

    /// <summary>A d6 shows <paramref name="face"/>; other dice count up from 1, so two picks differ.</summary>
    private sealed class Face(int face) : IRandomSource
    {
        private int _next;

        public int Next(int minInclusive, int maxExclusive) =>
            maxExclusive == 7 ? face : minInclusive + _next++ % (maxExclusive - minInclusive);
    }

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private BastionService Svc(int face = 3) => new(
        new BastionRepository(new TestDb(pg), TimeProvider.System, pg.Gate),
        new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate),
        new CampaignRepository(new TestDb(pg), TimeProvider.System, pg.Gate), new Data(), TimeProvider.System,
        new Face(face), bonuses: new BastionBonusWorld.Source());

    /// <summary>A Player's Bastion with a Gym, a Chamber and a Tower, and a second hero of the party (the Co-DM's).</summary>
    private async Task<(long Bastion, long Mine, long Theirs)> WorldAsync()
    {
        var campaign = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        await using (var db = pg.NewContext())
            await db.Campaigns.Where(x => x.Id == campaign).ExecuteUpdateAsync(
                s => s.SetProperty(x => x.Edition, DndVersion.Edition2024).SetProperty(x => x.UsesBastions, true), Ct);
        var mine = await HeroAsync(pg, campaign, Player, "Mira", PlainSheet());
        var theirs = await HeroAsync(pg, campaign, CoDm, "Borin", PlainSheet());

        using var _ = pg.Session.RunAsUser(Player);
        var svc = Svc();
        var bastion = (await svc.CreateAsync(Player, "Hold"))!;
        var ctx = (await svc.LoadAsync(bastion.Id, Player, Ct))!;
        (await svc.SetCampaignAsync(ctx, campaign, Player)).Should().BeNull();
        (await svc.LinkHeroAsync(ctx, mine, Player)).Should().BeNull();
        foreach (var facility in new[] { "Gym", "Chamber", "Tower", "Stage" })
            svc.AddSpecial(ctx, mine, facility, null).Should().BeNull();
        (await svc.SaveAsync(ctx, Player)).Should().BeNull();
        // The day moves after the Bastion joined, so turns are due for its owner.
        await using (var db = pg.NewContext())
            await db.Campaigns.Where(x => x.Id == campaign).ExecuteUpdateAsync(s => s.SetProperty(x => x.Day, 19), Ct);
        return (bastion.Id, mine, theirs);
    }

    private Task<string?> TurnAsync(long user, long bastion, int face, params BonusChoice[] choices) =>
        OrderAsync(user, bastion, face, [("Gym", "Training"), ("Tower", "Gaze")], choices);

    private async Task<string?> OrderAsync(
        long user, long bastion, int face, (string Facility, string Option)[] orders, params BonusChoice[] choices)
    {
        using var _ = pg.Session.RunAsUser(user);
        var svc = Svc(face);
        var ctx = (await svc.LoadAsync(bastion, user, Ct))!;
        var mine = ctx.Heroes.Single().Id;
        return await svc.TakeTurnAsync(ctx, new BastionTurnRequest(
            [.. orders.Select(o => new FacilityOrder(o.Facility, BastionOrder.Empower, o.Option, HeroId: mine))],
            false, null, choices), user);
    }

    private async Task<List<string>> LogAsync(long bastion)
    {
        await using var db = pg.NewContext();
        return [.. (await db.BastionTurns.Where(t => t.BastionId == bastion).ToListAsync(Ct)).SelectMany(t => t.Record.Lines)];
    }

    private static BonusChoice Skill(long facilityHero, long hero) =>
        new("Gym", facilityHero, "gym-skills", hero, ["Stealth"]);

    private static BonusChoice Calm(long facilityHero, long hero) => new("Chamber", facilityHero, "chamber-calm", hero, []);

    [Fact]
    public async Task The_turn_and_its_bonuses_are_saved_together()
    {
        var (bastion, mine, _) = await WorldAsync();
        // Last week's, on its last day: this week's takes its place.
        await using (var db = pg.NewContext())
        {
            var state = await db.HeroStates.AsTracking().SingleAsync(s => s.HeroId == mine, Ct);
            state.Boons = [new Boon("chamber-calm", 12, 19, null, 5, ["Wisdom", "Strength"])];
            await db.SaveChangesAsync(Ct);
        }

        (await TurnAsync(Player, bastion, 1, Skill(mine, mine), Calm(mine, mine))).Should().BeNull();

        using var scope = new AssertionScope();
        var boons = (await pg.HeroStateAsync(mine)).Boons;
        boons.Select(b => (b.Key, b.FromDay, b.UntilDay, Picks: string.Join("+", b.Picks))).Should().BeEquivalentTo(
            [("gym-skills", 19, (int?)26, "Stealth"), ("chamber-calm", 19, (int?)26, "Strength+Dexterity")]);
        (await LogAsync(bastion)).Should().Contain("Gym: Mira is proficient in Stealth until day 26.").And.Contain(
            "Chamber: Mira has advantage on Strength and Dexterity saving throws until day 26.");
    }

    [Fact]
    public async Task One_refused_bonus_leaves_the_turn_and_the_other_bonus_unsaved()
    {
        var (bastion, mine, theirs) = await WorldAsync();

        var error = await TurnAsync(Player, bastion, 1, Skill(mine, mine), Calm(mine, theirs));

        using var scope = new AssertionScope();
        error.Should().NotBeNull();
        (await pg.HeroStateAsync(mine)).Boons.Should().BeEmpty();
        (await LogAsync(bastion)).Should().BeEmpty();
        await using var check = pg.NewContext();
        (await check.Bastions.SingleAsync(b => b.Id == bastion, Ct)).Day.Should().Be(0);
    }

    [Fact]
    public async Task A_player_gives_only_to_their_own_hero_and_a_CoDm_to_the_party()
    {
        var (bastion, mine, theirs) = await WorldAsync();
        using var scope = new AssertionScope();

        (await TurnAsync(Player, bastion, 1, Calm(mine, theirs))).Should().NotBeNull();
        (await pg.HeroStateAsync(theirs)).Boons.Should().BeEmpty();
        (await LogAsync(bastion)).Should().BeEmpty();

        (await TurnAsync(CoDm, bastion, 1, Calm(mine, theirs))).Should().BeNull();
        (await pg.HeroStateAsync(theirs)).Boons.Select(b => b.Key).Should().Equal("chamber-calm");
    }

    [Fact]
    public async Task A_bonus_for_all_who_took_part_goes_to_each_of_them_once()
    {
        var (bastion, mine, theirs) = await WorldAsync();
        (await OrderAsync(CoDm, bastion, 1, [("Stage", "Show")])).Should().BeNull();
        BonusChoice Die(long hero) => new("Stage", mine, "stage-die", hero, []);
        using var scope = new AssertionScope();

        (await OrderAsync(CoDm, bastion, 1, [], Die(mine), Die(mine))).Should().NotBeNull("one hero, one die");
        (await OrderAsync(CoDm, bastion, 1, [], Die(mine), Die(theirs))).Should().BeNull();

        foreach (var hero in new[] { mine, theirs })
            (await pg.HeroStateAsync(hero)).Boons.Select(b => b.Key).Should().Equal("stage-die");
    }

    [Fact]
    public async Task An_even_roll_gives_nothing_and_says_so()
    {
        var (bastion, mine, _) = await WorldAsync();

        (await TurnAsync(Player, bastion, 4, new BonusChoice("Tower", mine, "tower-sight", mine, []))).Should().BeNull();

        (await pg.HeroStateAsync(mine)).Boons.Should().BeEmpty();
        (await LogAsync(bastion)).Should().Contain("Tower: rolled 4, nothing gained.");
    }
}