using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Tests.Persistence;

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
        [new SlotRow(5, 2)], new Dictionary<string, GpDays>(), [],
        new Dictionary<string, GpDays> { ["Uncommon"] = new(200, 10) }, [new BastionEvent(1, 100, "Calm", "Quiet.")]);

    private static readonly IReadOnlyList<FacilityData> Facilities =
    [
        new("Workshop", "special", 5, [], ["Roomy"], 1, ["Craft"],
            [new OrderOption("Craft", "Craft Magic Item", null, null, null, "", "Magic Item Crafting")], "", "XDMG", 1),
    ];

    private readonly FakeTimeProvider _clock = new(DateTimeOffset.Parse("2026-12-13T10:00:00Z"));

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private BastionRepository Repo() => new(new TestDb(pg), _clock);

    private BastionService Svc() => new(
        Repo(), new HeroRepository(new TestDb(pg), _clock),
        new CampaignRepository(new TestDb(pg), _clock), new FakeData(Facilities, Rules), _clock);

    private static readonly FacilityOrder Craft = new(
        "Workshop", "Craft", "Craft Magic Item", Rarity: "Uncommon", ProduceName: "Potion", ProduceQuantity: 1);

    /// <summary>A saved Bastion with a Workshop, optionally in a ticked campaign.</summary>
    private async Task<BastionContext> SetUpAsync(bool ticked)
    {
        var svc = Svc();
        var b = (await svc.CreateAsync(1, "Keep"))!;
        var ctx = (await svc.LoadAsync(b.Id, 1, Ct))!;
        svc.AddSpecial(ctx, null, "Workshop", null).Should().BeNull();
        (await svc.SaveAsync(ctx, 1)).Should().BeNull();
        if (ticked)
        {
            var campaigns = new CampaignRepository(new TestDb(pg), _clock);
            var campaign = await campaigns.CreateAsync(1, "Camp", "", null, DndVersion.Edition2024);
            (await svc.SetCampaignAsync(ctx, campaign, 1)).Should().BeNull();
            await campaigns.SetUsesBastionsAsync(campaign, 1, true);
        }
        return (await svc.LoadAsync(b.Id, 1, Ct))!;
    }

    [Fact]
    public async Task Turn_IsRefused_WithoutACampaign_AndNothingIsSaved()
    {
        var ctx = await SetUpAsync(ticked: false);

        var error = await Svc().TakeTurnAsync(ctx, new BastionTurnRequest([Craft], false, null), 1);

        error.Should().Contain("campaign");
        (await Repo().ListTurnsAsync(ctx.Saved.Id, 1)).Should().BeEmpty();
        (await Repo().GetAsync(ctx.Saved.Id, 1))!.Day.Should().Be(0);
    }

    [Fact]
    public async Task Turn_IsRefused_WhenTheCampaignIsNotTicked()
    {
        var ctx = await SetUpAsync(ticked: true);
        var campaigns = new CampaignRepository(new TestDb(pg), _clock);
        await campaigns.SetUsesBastionsAsync(ctx.Saved.CampaignId!.Value, 1, false);
        var svc = Svc();
        ctx = (await svc.LoadAsync(ctx.Saved.Id, 1, Ct))!;

        (await svc.TakeTurnAsync(ctx, new BastionTurnRequest([Craft], false, null), 1)).Should().NotBeNull();
        (await Repo().ListTurnsAsync(ctx.Saved.Id, 1)).Should().BeEmpty();
    }

    [Fact]
    public async Task Turn_SavesRowAndBastion_AndLaterTurnReleasesPendingWork()
    {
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
        var ctx = await SetUpAsync(ticked: true);
        var svc = Svc();

        (await svc.TakeTurnAsync(ctx, new BastionTurnRequest([Craft with { TypedGp = -5 }], false, null), 1)).Should().Contain("negative");
        (await svc.TakeTurnAsync(ctx, new BastionTurnRequest([Craft with { GoldIn = -1 }], false, null), 1)).Should().Contain("negative");
        (await svc.TakeTurnAsync(ctx, new BastionTurnRequest([Craft with { ProduceQuantity = 0 }], false, null), 1)).Should().Contain("Quantity");
        (await Repo().ListTurnsAsync(ctx.Saved.Id, 1)).Should().BeEmpty();
    }

    [Fact]
    public async Task Turn_IsRefused_WhenTheWorkingCopyHasUnsavedEdits()
    {
        var ctx = await SetUpAsync(ticked: true);
        ctx.Draft.Name = "Renamed";

        (await Svc().TakeTurnAsync(ctx, new BastionTurnRequest([], false, null), 1)).Should().Contain("Save your changes");
        (await Repo().ListTurnsAsync(ctx.Saved.Id, 1)).Should().BeEmpty();
    }
}
