using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Tests.Persistence;

using DndMcpAICsharpFun.Tests.Campaign;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Bastions;

[Collection("postgres")]
public sealed class BastionTurnServiceTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private sealed class FakeData(IReadOnlyList<FacilityData> facilities, BastionRules rules) : IBastionDataSource
    {
        public Task<IReadOnlyList<FacilityData>> GetFacilitiesAsync(CancellationToken ct) => Task.FromResult(facilities);
        public Task<BastionRules> GetRulesAsync(CancellationToken ct) => Task.FromResult(rules);
    }

    private static readonly BastionRules Rules = new(
        [new SlotRow(5, 2)], new Dictionary<FacilitySpace, GpDays>(), [],
        new Dictionary<string, GpDays> { ["Uncommon"] = new(200, 10) }, [new BastionEvent(1, 100, "Calm", "Quiet.")]);

    private static readonly IReadOnlyList<FacilityData> Facilities =
    [
        new("Workshop", FacilityType.Special, 5, [], [FacilitySpace.Roomy], 1, [BastionOrder.Craft],
            [new OrderOption(BastionOrder.Craft, "Craft Magic Item", null, null, null, "", "Magic Item Crafting")], "", "XDMG", 1),
    ];

    private readonly FakeTimeProvider _clock = new(DateTimeOffset.Parse("2026-12-13T10:00:00Z"));

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private BastionRepository Repo() => new(new TestDb(pg), _clock, pg.Gate);

    private BastionService Svc() => new(
        Repo(), new HeroRepository(new TestDb(pg), _clock, pg.Gate),
        new CampaignRepository(new TestDb(pg), _clock, pg.Gate), new FakeData(Facilities, Rules), _clock, new CryptoRandomSource());

    private static readonly FacilityOrder Craft = new(
        "Workshop", BastionOrder.Craft, "Craft Magic Item", Rarity: "Uncommon", ProduceName: "Potion", ProduceQuantity: 1);

    /// <summary>A saved Bastion with a Workshop, optionally in a ticked campaign.</summary>
    private async Task<BastionContext> SetUpAsync(bool ticked, bool linkHero = true)
    {
        var svc = Svc();
        var heroes = new HeroRepository(new TestDb(pg), _clock, pg.Gate);
        var campaigns = new CampaignRepository(new TestDb(pg), _clock, pg.Gate);
        var b = (await svc.CreateAsync(1, "Keep"))!;
        var ctx = (await svc.LoadAsync(b.Id, 1, Ct))!;
        var sheet = new CharacterSheet { Classes = [new ClassLevel { Class = "Wizard", Level = 5 }] };
        long? campaign = null;
        if (ticked)
        {
            campaign = await campaigns.CreateAsync(1, "Camp", "", null, DndVersion.Edition2024);
            await campaigns.SetUsesBastionsAsync(campaign.Value, 1, true);
            (await svc.SetCampaignAsync(ctx, campaign, 1)).Should().BeNull();
        }
        if (linkHero)
        {
            if (campaign is { } c)
            {
                Hero = await heroes.CreateAsync(c, "Sir");
                _clock.Advance(TimeSpan.FromMinutes(1)); // the sheet snapshot must sort after the first one
                await heroes.SaveSnapshotAsync(1, Hero, 1, "Sheet", sheet);
            }
            else
            {
                Hero = await heroes.CreatePracticeAsync(1, "Sir", DndVersion.Edition2024, sheet);
            }
            (await svc.LinkHeroAsync(ctx, Hero, 1)).Should().BeNull();
            svc.AddSpecial(ctx, Hero, "Workshop", null).Should().BeNull();
        }
        else
        {
            svc.AddSpecial(ctx, null, "Workshop", null).Should().BeNull();
        }
        (await svc.SaveAsync(ctx, 1)).Should().BeNull();
        if (campaign is { } camp) await campaigns.SetUsesBastionsAsync(camp, 1, true);
        return (await svc.LoadAsync(b.Id, 1, Ct))!;
    }

    /// <summary>A Player's Bastion with a linked hero in a 2024 campaign that uses Bastions; the Owner is 1, the Co-DM 2.</summary>
    private async Task<long> PlayerBastionAsync()
    {
        var c = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        await using (var db = pg.NewContext())
            await db.Campaigns.Where(x => x.Id == c).ExecuteUpdateAsync(
                s => s.SetProperty(x => x.Edition, DndVersion.Edition2024).SetProperty(x => x.UsesBastions, true), Ct);
        var player = CampaignAccessWorld.PlayerId;
        using var _ = pg.Session.RunAsUser(player);
        var heroes = new HeroRepository(new TestDb(pg), _clock, pg.Gate);
        var sheet = new CharacterSheet { Classes = [new ClassLevel { Class = "Wizard", Level = 5 }] };
        var hero = await heroes.CreatePracticeAsync(player, "Pip", DndVersion.Edition2024, sheet);
        (await heroes.MoveToCampaignAsync(hero, c, player)).Should().Be(MoveResult.Moved);
        var svc = Svc();
        var b = (await svc.CreateAsync(player, "Halfling Hold"))!;
        var ctx = (await svc.LoadAsync(b.Id, player, Ct))!;
        (await svc.SetCampaignAsync(ctx, c, player)).Should().BeNull();
        (await svc.LinkHeroAsync(ctx, hero, player)).Should().BeNull();
        svc.AddSpecial(ctx, hero, "Workshop", null).Should().BeNull();
        (await svc.SaveAsync(ctx, player)).Should().BeNull();
        return b.Id;
    }

    [Fact]
    public async Task CoDm_takes_turn_for_player_bastion()
    {
        var bastion = await PlayerBastionAsync();
        var coDm = CampaignAccessWorld.CoDmId;
        using var _ = pg.Session.RunAsUser(coDm);

        var ctx = (await Svc().LoadAsync(bastion, coDm, Ct))!;
        ctx.TurnsEnabled.Should().BeTrue("the Player's hero is linked and the campaign uses Bastions");
        var error = await Svc().TakeTurnAsync(ctx, new BastionTurnRequest([Craft], false, null), coDm);

        error.Should().BeNull();
        (await Svc().TurnsAsync(ctx, coDm)).Should().ContainSingle();
        (await Repo().GetAsync(bastion, coDm))!.UserId.Should().Be(CampaignAccessWorld.PlayerId);
    }

    [Fact]
    public async Task CoDm_cannot_edit_player_bastion_plan()
    {
        var bastion = await PlayerBastionAsync();
        var coDm = CampaignAccessWorld.CoDmId;
        using var _ = pg.Session.RunAsUser(coDm);

        var ctx = (await Svc().LoadAsync(bastion, coDm, Ct))!;
        ctx.Draft.Name = "Hijacked";

        (await Svc().SaveAsync(ctx, coDm)).Should().Be(BastionRepository.NotFoundMessage);
        (await Svc().DetachFromCampaignAsync(bastion, coDm)).Should().NotBeNull();
        (await Repo().GetAsync(bastion, coDm))!.Name.Should().Be("Halfling Hold");
    }

    /// <summary>The hero linked by <see cref="SetUpAsync"/>.</summary>
    private long Hero { get; set; }

    [Fact]
    public async Task Turn_IsRefused_WithoutACampaign_AndNothingIsSaved()
    {
        using var _ = pg.Session.RunAsUser(1);
        var ctx = await SetUpAsync(ticked: false);

        var error = await Svc().TakeTurnAsync(ctx, new BastionTurnRequest([Craft], false, null), 1);

        error.Should().Contain("campaign");
        (await Repo().ListTurnsAsync(ctx.Saved.Id, 1)).Should().BeEmpty();
        (await Repo().GetAsync(ctx.Saved.Id, 1))!.Day.Should().Be(0);
    }

    [Fact]
    public async Task Turn_IsRefused_WhenTheCampaignIsNotTicked()
    {
        using var _ = pg.Session.RunAsUser(1);
        var ctx = await SetUpAsync(ticked: true);
        var campaigns = new CampaignRepository(new TestDb(pg), _clock, pg.Gate);
        await campaigns.SetUsesBastionsAsync(ctx.Saved.CampaignId!.Value, 1, false);
        var svc = Svc();
        ctx = (await svc.LoadAsync(ctx.Saved.Id, 1, Ct))!;

        (await svc.TakeTurnAsync(ctx, new BastionTurnRequest([Craft], false, null), 1)).Should().NotBeNull();
        (await Repo().ListTurnsAsync(ctx.Saved.Id, 1)).Should().BeEmpty();
    }

    [Fact]
    public async Task Turn_SavesRowAndBastion_AndLaterTurnReleasesPendingWork()
    {
        using var _ = pg.Session.RunAsUser(1);
        var ctx = await SetUpAsync(ticked: true);
        var svc = Svc();

        (await svc.TakeTurnAsync(ctx, new BastionTurnRequest([Craft], false, null), 1)).Should().BeNull();

        var saved = (await Repo().GetAsync(ctx.Saved.Id, 1))!;
        saved.Day.Should().Be(7);
        saved.Layout.Pending.Should().ContainSingle();
        saved.Layout.Special.Single().BusyUntilDay.Should().Be(10);
        ctx.Saved.Day.Should().Be(7);
        (await Repo().ListTurnsAsync(ctx.Saved.Id, 1)).Single().Record.GoldOut.Should().Be(200);

        // The loaded context in memory is in step: the second turn works without reloading.
        (await svc.TakeTurnAsync(ctx, new BastionTurnRequest([], false, null), 1)).Should().BeNull();
        var after = (await Repo().GetAsync(ctx.Saved.Id, 1))!;
        after.Day.Should().Be(14);
        after.Stores.Should().Equal(new StoreItem("Potion", 1));
        (await Repo().ListTurnsAsync(ctx.Saved.Id, 1)).Select(t => t.Number).Should().Equal(2, 1);
    }

    [Fact]
    public async Task DuplicateTurnNumber_ComesBackAsAnError_AndSavesNothing()
    {
        using var _ = pg.Session.RunAsUser(1);
        var ctx = await SetUpAsync(ticked: true);
        var repo = Repo();
        var first = new BastionTurn { Number = 1, Day = 7, Record = new BastionTurnRecord { Number = 1 } };
        (await repo.SaveTurnAsync(ctx.Saved, first, 1, ctx.Saved.Day)).Should().BeNull();

        var changed = BastionContext.Clone(ctx.Saved);
        changed.Day = 99;
        var clash = new BastionTurn { Number = 1, Day = 99, Record = new BastionTurnRecord { Number = 1 } };
        var error = await repo.SaveTurnAsync(changed, clash, 1, ctx.Saved.Day);

        error.Should().Be(BastionRepository.StaleMessage);
        (await repo.GetAsync(ctx.Saved.Id, 1))!.Day.Should().Be(ctx.Saved.Day);
        (await repo.ListTurnsAsync(ctx.Saved.Id, 1)).Should().ContainSingle();
    }

    [Fact]
    public async Task SecondTab_WithStaleDay_IsRefused_AndTheFirstTurnsStateSurvives()
    {
        using var _ = pg.Session.RunAsUser(1);
        var tab1 = await SetUpAsync(ticked: true);
        var svc = Svc();
        var tab2 = (await svc.LoadAsync(tab1.Saved.Id, 1, Ct))!;

        (await svc.TakeTurnAsync(tab1, new BastionTurnRequest([Craft], false, null), 1)).Should().BeNull();
        var error = await svc.TakeTurnAsync(tab2, new BastionTurnRequest([], false, null), 1);

        error.Should().Be(BastionRepository.StaleMessage);
        var saved = (await Repo().GetAsync(tab1.Saved.Id, 1))!;
        saved.Day.Should().Be(7);
        saved.Layout.Pending.Should().ContainSingle();
        (await Repo().ListTurnsAsync(tab1.Saved.Id, 1)).Should().ContainSingle();
    }

    [Fact]
    public async Task Turn_IsRefused_ForNegativeGoldOrQuantityBelowOne()
    {
        using var _ = pg.Session.RunAsUser(1);
        var ctx = await SetUpAsync(ticked: true);
        var svc = Svc();

        (await svc.TakeTurnAsync(ctx, new BastionTurnRequest([Craft with { TypedGp = -5 }], false, null), 1)).Should().Contain("negative");
        (await svc.TakeTurnAsync(ctx, new BastionTurnRequest([Craft with { GoldIn = -1 }], false, null), 1)).Should().Contain("negative");
        (await svc.TakeTurnAsync(ctx, new BastionTurnRequest([Craft with { ProduceQuantity = 0 }], false, null), 1)).Should().Contain("Quantity");
        (await Repo().ListTurnsAsync(ctx.Saved.Id, 1)).Should().BeEmpty();
    }

    private static readonly BastionTurnRequest Nothing = new([], false, null);

    [Fact]
    public async Task PlannerSave_AfterATurnInAnotherTab_IsStale_AndTheTurnStateIsIntact()
    {
        using var _ = pg.Session.RunAsUser(1);
        var tab1 = await SetUpAsync(ticked: true);
        var svc = Svc();
        var tab2 = (await svc.LoadAsync(tab1.Saved.Id, 1, Ct))!;
        (await svc.TakeTurnAsync(tab1, new BastionTurnRequest([Craft], false, null), 1)).Should().BeNull();

        tab2.Draft.Name = "Renamed";
        (await svc.SaveAsync(tab2, 1)).Should().Be(BastionRepository.StaleMessage);

        var row = (await Repo().GetAsync(tab1.Saved.Id, 1))!;
        row.Name.Should().Be("Keep");
        row.Day.Should().Be(7);
        row.Layout.Pending.Should().ContainSingle();
        row.Layout.Special.Single().BusyUntilDay.Should().Be(10);
    }

    [Fact]
    public async Task Turn_AfterAGiveInAnotherTab_IsStale_AndTheStoresAreIntact()
    {
        using var _ = pg.Session.RunAsUser(1);
        var first = await SetUpAsync(ticked: true);
        await BastionSeed.PlayStateAsync(pg, first.Saved.Id, [new StoreItem("Potion", 1)]);
        var svc = Svc();
        var tab1 = (await svc.LoadAsync(first.Saved.Id, 1, Ct))!;
        var tab2 = (await svc.LoadAsync(first.Saved.Id, 1, Ct))!;
        _clock.Advance(TimeSpan.FromMinutes(1));
        (await svc.GiveToHeroAsync(tab1, "Potion", Hero, 1)).Should().BeNull();

        (await svc.TakeTurnAsync(tab2, new BastionTurnRequest([Craft], false, null), 1)).Should().Be(BastionRepository.StaleMessage);

        var row = (await Repo().GetAsync(first.Saved.Id, 1))!;
        row.Day.Should().Be(0);
        row.Stores.Should().BeEmpty("the potion went to the hero");
        (await Repo().ListTurnsAsync(first.Saved.Id, 1)).Should().BeEmpty();
    }

    [Fact]
    public async Task Unlink_FromAStaleTab_IsRefused_AndTheLinkStays()
    {
        using var _ = pg.Session.RunAsUser(1);
        var tab1 = await SetUpAsync(ticked: true);
        var svc = Svc();
        var tab2 = (await svc.LoadAsync(tab1.Saved.Id, 1, Ct))!;
        (await svc.TakeTurnAsync(tab1, new BastionTurnRequest([Craft], false, null), 1)).Should().BeNull();

        (await svc.UnlinkHeroAsync(tab2, Hero, 1)).Should().Be(BastionRepository.StaleMessage);

        (await Repo().ListHeroIdsAsync(tab1.Saved.Id, 1)).Should().Equal(Hero);
        (await Repo().GetAsync(tab1.Saved.Id, 1))!.Layout.Special.Should().ContainSingle();
    }

    [Fact]
    public async Task Turn_FromAPageLoadedBeforeTheCampaignWasUnticked_IsRefused()
    {
        using var _ = pg.Session.RunAsUser(1);
        var ctx = await SetUpAsync(ticked: true);
        ctx.TurnsEnabled.Should().BeTrue();
        await new CampaignRepository(new TestDb(pg), _clock, pg.Gate).SetUsesBastionsAsync(ctx.Saved.CampaignId!.Value, 1, false);

        (await Svc().TakeTurnAsync(ctx, Nothing, 1)).Should().NotBeNull();
        (await Repo().ListTurnsAsync(ctx.Saved.Id, 1)).Should().BeEmpty();
    }

    [Fact]
    public async Task Turns_NeedALinkedHero()
    {
        using var _ = pg.Session.RunAsUser(1);
        var ctx = await SetUpAsync(ticked: true, linkHero: false);

        ctx.TurnsEnabled.Should().BeFalse();
        ctx.TurnsHint.Should().Be("Link a hero to take turns.");
        (await Svc().TakeTurnAsync(ctx, Nothing, 1)).Should().Be("Link a hero to take turns.");
    }

    [Fact]
    public async Task CampaignMovedTo2014_StopsTurns_AndFlagsItsHeroes_WithoutDetaching()
    {
        using var _ = pg.Session.RunAsUser(1);
        var ctx = await SetUpAsync(ticked: true);
        var campaign = ctx.Saved.CampaignId!.Value;
        await new CampaignRepository(new TestDb(pg), _clock, pg.Gate).SetBooksAsync(campaign, 1, DndVersion.Edition2014, []);
        var svc = Svc();

        var reloaded = (await svc.LoadAsync(ctx.Saved.Id, 1, Ct))!;

        reloaded.TurnsEnabled.Should().BeFalse();
        reloaded.Saved.CampaignId.Should().Be(campaign);
        reloaded.Heroes.Single().Flag.Should().Contain("2014 hero");
        reloaded.Plan.Slots.Single().Total.Should().Be(0);
        reloaded.Plan.Picks.Single(p => p.Special).Unqualified.Should().BeTrue();
        (await svc.TakeTurnAsync(reloaded, Nothing, 1)).Should().NotBeNull();
        (await svc.TakeTurnAsync(ctx, Nothing, 1)).Should().NotBeNull("the old page reads fresh data too");
    }

    [Fact]
    public async Task TurnLength_IsSavedWithThePlan_AndMustBeOneToTwentyEight()
    {
        using var _ = pg.Session.RunAsUser(1);
        var ctx = await SetUpAsync(ticked: true);
        var svc = Svc();

        ctx.Draft.TurnDays = 0;
        (await svc.SaveAsync(ctx, 1)).Should().Contain("1 to 28");
        ctx.Draft.TurnDays = 29;
        (await svc.SaveAsync(ctx, 1)).Should().Contain("1 to 28");
        ctx.Draft.TurnDays = 14;
        (await svc.SaveAsync(ctx, 1)).Should().BeNull();

        var row = (await Repo().GetAsync(ctx.Saved.Id, 1))!;
        row.TurnDays.Should().Be(14);
        row.History.Last().Summary.Should().Contain("Turn length 7 to 14 days");
        (await svc.TakeTurnAsync(ctx, Nothing, 1)).Should().BeNull();
        (await Repo().GetAsync(ctx.Saved.Id, 1))!.Day.Should().Be(14);
    }

    [Fact]
    public async Task SpendFromStores_TakesGold_RecordsHistory_AndRefusesTooMuchOrStale()
    {
        using var _ = pg.Session.RunAsUser(1);
        var first = await SetUpAsync(ticked: true);
        await BastionSeed.PlayStateAsync(pg, first.Saved.Id, gold: 100);
        var svc = Svc();
        var tab1 = (await svc.LoadAsync(first.Saved.Id, 1, Ct))!;
        var tab2 = (await svc.LoadAsync(first.Saved.Id, 1, Ct))!;

        (await svc.SpendFromStoresAsync(tab1, 0, 1)).Should().NotBeNull();
        (await svc.SpendFromStoresAsync(tab1, 101, 1)).Should().Contain("only have 100");
        (await svc.SpendFromStoresAsync(tab1, 40, 1)).Should().BeNull();

        tab1.Saved.StoreGold.Should().Be(60);
        var row = (await Repo().GetAsync(first.Saved.Id, 1))!;
        row.StoreGold.Should().Be(60);
        row.History.Last().Summary.Should().Be("Spent 40 GP from the Stores");
        (await svc.SpendFromStoresAsync(tab2, 10, 1)).Should().Be(BastionRepository.StaleMessage);
        (await Repo().GetAsync(first.Saved.Id, 1))!.StoreGold.Should().Be(60);
    }

    [Fact]
    public async Task Turn_WhenTheStoresCannotPay_SaysTheHeroesPaid_AndKeepsTheStoresGold()
    {
        using var _ = pg.Session.RunAsUser(1);
        var first = await SetUpAsync(ticked: true);
        await BastionSeed.PlayStateAsync(pg, first.Saved.Id, gold: 50);
        var svc = Svc();
        var ctx = (await svc.LoadAsync(first.Saved.Id, 1, Ct))!;

        (await svc.TakeTurnAsync(ctx, new BastionTurnRequest([Craft], false, null), 1)).Should().BeNull(); // costs 200

        (await Repo().ListTurnsAsync(first.Saved.Id, 1)).Single().Record.Lines.Should()
            .ContainSingle(l => l.Contains("paid by the heroes (Stores had 50 GP)"));
        (await Repo().GetAsync(first.Saved.Id, 1))!.StoreGold.Should().Be(50);
    }

    [Fact]
    public async Task Turn_IsRefused_WhenTheWorkingCopyHasUnsavedEdits()
    {
        using var _ = pg.Session.RunAsUser(1);
        var ctx = await SetUpAsync(ticked: true);
        ctx.Draft.Name = "Renamed";

        (await Svc().TakeTurnAsync(ctx, new BastionTurnRequest([], false, null), 1)).Should().Contain("Save your changes");
        (await Repo().ListTurnsAsync(ctx.Saved.Id, 1)).Should().BeEmpty();
    }
}