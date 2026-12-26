using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Tests.Combat.Live;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;

using NSubstitute;

using static DndMcpAICsharpFun.Tests.Components.ComponentWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>A Bastion's boons at the table: who may use and take one away, what a roll gets from it, and that it stays
/// behind when the hero leaves the campaign.</summary>
[Collection("postgres")]
public sealed class BoonTableTests(PostgresFixture pg) : IAsyncLifetime
{
    private const long Player = CampaignAccessWorld.PlayerId;
    private const long Owner = CampaignAccessWorld.OwnerId;
    private const long CoDm = CampaignAccessWorld.CoDmId;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private sealed class Bonuses : IBastionBonusSource
    {
        private static readonly BastionBonusBook Book = new(
        [
            new BastionBonus("Hall", "calm", "Calm", BonusWhen.Stay, null, 7, null,
                new BonusEffect(BonusEffectKind.Saves, Count: 1, From: ["Wisdom"]), false, false, "Calm"),
            new BastionBonus("Hall", "charm", "Charm", BonusWhen.LongRest, null, 7, 1,
                new BonusEffect(BonusEffectKind.Spell, Spell: "Bless"), false, false, "Charm"),
        ]);

        public Task<BastionBonusBook> GetAsync(CancellationToken ct) => Task.FromResult(Book);
    }

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private async Task<(long Campaign, long Hero)> WorldAsync(params Boon[] boons)
    {
        var campaign = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await HeroAsync(pg, campaign, Player, "Mira", PlainSheet());
        await using var db = pg.NewContext();
        var state = await db.HeroStates.AsTracking().SingleAsync(s => s.HeroId == hero, Ct);
        state.Boons = [.. boons];
        await db.SaveChangesAsync(Ct);
        return (campaign, hero);
    }

    private HeroStateRepository States() => new(
        new TestDb(pg), Substitute.For<IClassDataSource>(), new FixedFeatureUses(), new CryptoRandomSource(),
        TimeProvider.System, bonuses: new Bonuses());

    private async Task<StepRefusal> StepAsync(long user, long hero, HeroStep step)
    {
        using var _ = pg.Session.RunAsUser(user);
        return (await States().StepAsync(hero, step, Ct)).Refusal;
    }

    private static Boon Charm => new("charm", 1, 8, 1, 5, []);

    private async Task<IEnumerable<string>> KeysAsync(long hero) =>
        (await pg.HeroStateAsync(hero)).Boons.Select(b => b.Key);

    [Fact]
    public async Task The_player_uses_a_boon_and_only_the_dms_take_one_away()
    {
        var (_, hero) = await WorldAsync(Charm, new Boon("calm", 1, 8, null, 5, ["Wisdom"]));
        using var scope = new AssertionScope();

        (await StepAsync(CampaignAccessWorld.ViewerId, hero, new HeroStep.UseBoon("charm")))
            .Should().Be(StepRefusal.NotAllowed);
        (await StepAsync(Player, hero, new HeroStep.DropBoon("calm"))).Should().Be(StepRefusal.NotAllowed);
        (await KeysAsync(hero)).Should().Equal("charm", "calm");

        (await StepAsync(Player, hero, new HeroStep.UseBoon("charm"))).Should().Be(StepRefusal.None);
        (await StepAsync(CoDm, hero, new HeroStep.DropBoon("calm"))).Should().Be(StepRefusal.None);
        (await KeysAsync(hero)).Should().BeEmpty();
    }

    [Fact]
    public async Task A_hero_that_leaves_the_campaign_keeps_no_boon()
    {
        var (_, hero) = await WorldAsync(Charm);
        using (pg.Session.RunAsUser(Player))
        await using (var db = new TestDb(pg).CreateDbContext())
        {
            (await db.Database.SqlQuery<bool>($"SELECT app_return_hero({hero}) AS \"Value\"").SingleAsync(Ct))
                .Should().BeTrue();
        }

        (await KeysAsync(hero)).Should().BeEmpty();
    }

    [Fact]
    public async Task A_save_the_boon_names_is_rolled_with_advantage_and_says_so()
    {
        var (campaign, hero) = await WorldAsync(new Boon("calm", 1, 8, null, 5, ["Wisdom"]));
        await using var fight = await FightHarness.StartAsync(
            pg, campaign, random: new ScriptedRandom([4, 15]), bonuses: new Bonuses());
        using var _ = fight.AsUser(Player);

        var outcome = await fight.Rolls.RollAsync(campaign, Player, new RollRequest(
            new Dictionary<int, int> { [20] = 1 }, RollMode.Normal,
            new RollPurpose(RollPurposeKind.Save, "Wisdom"), hero));

        outcome.Refusal.Should().Be(RollRefusal.None);
        var entry = (await fight.Rolls.GetAsync(campaign, Player))!.History.Single(e => e.Id == outcome.EntryId);
        var payload = JsonSerializer.Deserialize<RollLogPayload>(entry.PayloadJson)!;
        (payload.Mode, payload.Kept!.Single()).Should().Be(("Advantage", 15));
        DiceBoxRules.Summary(entry).Should().Contain("advantage: Calm");
    }
}