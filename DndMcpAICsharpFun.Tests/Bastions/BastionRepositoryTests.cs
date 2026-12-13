using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Tests.Persistence;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Bastions;

[Collection("postgres")]
public sealed class BastionRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly BastionRepository _bastions = new(new TestDb(pg), TimeProvider.System);
    private readonly HeroRepository _heroes = new(new TestDb(pg), TimeProvider.System);
    private readonly CampaignRepository _campaigns = new(new TestDb(pg), TimeProvider.System);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private Task<long> Practice(long user, DndVersion edition) =>
        _heroes.CreatePracticeAsync(user, "H", edition, new CharacterSheet());

    [Fact]
    public async Task CreateListGet_AreScopedByUser()
    {
        var b = await _bastions.CreateAsync(1, "Keep");

        b.TurnDays.Should().Be(7);
        (await _bastions.ListAsync(1)).Should().ContainSingle().Which.Name.Should().Be("Keep");
        (await _bastions.ListAsync(2)).Should().BeEmpty();
        (await _bastions.GetAsync(b.Id, 1)).Should().NotBeNull();
        (await _bastions.GetAsync(b.Id, 2)).Should().BeNull();
    }

    [Fact]
    public async Task Save_RoundTripsJsonColumns_AndRefusesOtherUser()
    {
        var b = await _bastions.CreateAsync(1, "Keep");
        b.Name = "Citadel";
        b.FunLevel = 9;
        b.FunTicks = new FocusTicks(Arcane: true, Expertise: true);
        b.Day = 14;
        b.StoreGold = 120;
        b.Stores = [new StoreItem("Healing Potion", 2)];
        b.Layout = new BastionLayout
        {
            Special = [new SpecialPick("Library", null, "Cramped") { BusyUntilDay = 21 }],
            Basic = [new BasicPick("Bedroom", "Cramped", true)],
        };

        (await _bastions.SaveAsync(b, 2)).Should().BeFalse();
        (await _bastions.SaveAsync(b, 1)).Should().BeTrue();

        var got = (await _bastions.GetAsync(b.Id, 1))!;
        got.Name.Should().Be("Citadel");
        got.FunTicks.Should().Be(new FocusTicks(Arcane: true, Expertise: true));
        got.Stores.Should().ContainSingle().Which.Should().Be(new StoreItem("Healing Potion", 2));
        got.Layout.Special.Should().ContainSingle().Which.BusyUntilDay.Should().Be(21);
        got.Layout.Basic.Should().ContainSingle().Which.Free.Should().BeTrue();
        got.StoreGold.Should().Be(120);
    }

    [Fact]
    public async Task Link_Refuses2014Hero_OtherUsersHero_AndOtherCampaignHero()
    {
        var b = await _bastions.CreateAsync(1, "Keep");
        var old = await Practice(1, DndVersion.Edition2014);
        var theirs = await Practice(2, DndVersion.Edition2024);
        var mine = await Practice(1, DndVersion.Edition2024);

        (await _bastions.LinkHeroAsync(b.Id, old, 1)).Should().Be(LinkResult.WrongEdition);
        (await _bastions.LinkHeroAsync(b.Id, theirs, 1)).Should().Be(LinkResult.NotFound);
        (await _bastions.LinkHeroAsync(b.Id, mine, 2)).Should().Be(LinkResult.NotFound);
        (await _bastions.LinkHeroAsync(b.Id, mine, 1)).Should().Be(LinkResult.Ok);
        (await _bastions.LinkHeroAsync(b.Id, mine, 1)).Should().Be(LinkResult.Ok);
        (await _bastions.ListHeroIdsAsync(b.Id, 1)).Should().Equal(mine);

        var c1 = await _campaigns.CreateAsync(1, "C1", "", edition: DndVersion.Edition2024);
        var c2 = await _campaigns.CreateAsync(1, "C2", "", edition: DndVersion.Edition2024);
        var inC1 = await _heroes.CreateAsync(c1, "In C1");
        var inC2 = await _heroes.CreateAsync(c2, "In C2");
        var campaignBastion = await _bastions.CreateAsync(1, "Campaign keep");
        (await _bastions.SetCampaignAsync(campaignBastion.Id, c1, 1)).Should().Be(LinkResult.Ok);

        (await _bastions.LinkHeroAsync(campaignBastion.Id, inC2, 1)).Should().Be(LinkResult.OtherCampaign);
        (await _bastions.LinkHeroAsync(campaignBastion.Id, mine, 1)).Should().Be(LinkResult.OtherCampaign);
        (await _bastions.LinkHeroAsync(campaignBastion.Id, inC1, 1)).Should().Be(LinkResult.Ok);
    }

    [Fact]
    public async Task SetCampaign_Refuses2014Campaign_OtherUsers_AndForeignLinkedHeroes()
    {
        var b = await _bastions.CreateAsync(1, "Keep");
        var c2014 = await _campaigns.CreateAsync(1, "Old", "", edition: DndVersion.Edition2014);
        var theirs = await _campaigns.CreateAsync(2, "Theirs", "", edition: DndVersion.Edition2024);
        var c2024 = await _campaigns.CreateAsync(1, "New", "", edition: DndVersion.Edition2024);
        var practice = await Practice(1, DndVersion.Edition2024);
        await _bastions.LinkHeroAsync(b.Id, practice, 1);

        (await _bastions.SetCampaignAsync(b.Id, c2014, 1)).Should().Be(LinkResult.WrongEdition);
        (await _bastions.SetCampaignAsync(b.Id, theirs, 1)).Should().Be(LinkResult.NotFound);
        (await _bastions.SetCampaignAsync(b.Id, c2024, 2)).Should().Be(LinkResult.NotFound);
        (await _bastions.SetCampaignAsync(b.Id, c2024, 1)).Should().Be(LinkResult.OtherCampaign);

        await _bastions.UnlinkHeroAsync(b.Id, practice, 1);
        (await _bastions.SetCampaignAsync(b.Id, c2024, 1)).Should().Be(LinkResult.Ok);
        (await _bastions.ListForCampaignAsync(c2024, 1)).Should().ContainSingle();
        (await _bastions.SetCampaignAsync(b.Id, null, 1)).Should().Be(LinkResult.Ok);
        (await _bastions.GetAsync(b.Id, 1))!.CampaignId.Should().BeNull();
    }

    [Fact]
    public async Task Unlink_RemovesOnlyThatHerosPicks_AndKeepsTurns()
    {
        var b = await _bastions.CreateAsync(1, "Keep");
        var h1 = await Practice(1, DndVersion.Edition2024);
        var h2 = await Practice(1, DndVersion.Edition2024);
        await _bastions.LinkHeroAsync(b.Id, h1, 1);
        await _bastions.LinkHeroAsync(b.Id, h2, 1);
        b.Layout = new BastionLayout
        {
            Special = [new SpecialPick("Library", h1, "Cramped"), new SpecialPick("Armory", h2, "Cramped")],
            Basic = [new BasicPick("Bedroom", "Cramped", true)],
        };
        await _bastions.SaveAsync(b, 1);
        await _bastions.AddTurnAsync(b.Id, new BastionTurn { Number = 1, Day = 7, Record = new BastionTurnRecord { GoldIn = 5 } }, 1);

        await _bastions.UnlinkHeroAsync(b.Id, h1, 1);

        var got = (await _bastions.GetAsync(b.Id, 1))!;
        got.Layout.Special.Should().ContainSingle().Which.Facility.Should().Be("Armory");
        got.Layout.Basic.Should().ContainSingle();
        (await _bastions.ListHeroIdsAsync(b.Id, 1)).Should().Equal(h2);
        (await _bastions.ListTurnsAsync(b.Id, 1)).Should().ContainSingle().Which.Record.GoldIn.Should().Be(5);
        (await _bastions.ListForHeroAsync(h2, 1)).Should().ContainSingle();
        (await _bastions.ListForHeroAsync(h1, 1)).Should().BeEmpty();
    }

    [Fact]
    public async Task Turns_AreScopedByUser_AndOrderedNewestFirst()
    {
        var b = await _bastions.CreateAsync(1, "Keep");

        (await _bastions.AddTurnAsync(b.Id, new BastionTurn { Number = 1, Day = 7 }, 2)).Should().BeNull();
        await _bastions.AddTurnAsync(b.Id, new BastionTurn { Number = 1, Day = 7 }, 1);
        await _bastions.AddTurnAsync(b.Id, new BastionTurn { Number = 2, Day = 14 }, 1);

        (await _bastions.ListTurnsAsync(b.Id, 1)).Select(t => t.Number).Should().Equal(2, 1);
        (await _bastions.ListTurnsAsync(b.Id, 2)).Should().BeEmpty();
    }

    [Fact]
    public async Task Delete_IsScopedByUser_AndRemovesTurnsAndLinks()
    {
        var b = await _bastions.CreateAsync(1, "Keep");
        var h = await Practice(1, DndVersion.Edition2024);
        await _bastions.LinkHeroAsync(b.Id, h, 1);
        await _bastions.AddTurnAsync(b.Id, new BastionTurn { Number = 1 }, 1);

        await _bastions.DeleteAsync(b.Id, 2);
        (await _bastions.GetAsync(b.Id, 1)).Should().NotBeNull();

        await _bastions.DeleteAsync(b.Id, 1);
        (await _bastions.GetAsync(b.Id, 1)).Should().BeNull();
        (await _bastions.ListTurnsAsync(b.Id, 1)).Should().BeEmpty();
        (await _heroes.GetByIdAsync(h)).Should().NotBeNull();
    }

    [Fact]
    public async Task DeletingHero_DropsLink_AndHidesItsPicks_KeepsBastion()
    {
        var b = await _bastions.CreateAsync(1, "Keep");
        var h = await Practice(1, DndVersion.Edition2024);
        await _bastions.LinkHeroAsync(b.Id, h, 1);
        b.Layout = new BastionLayout { Special = [new SpecialPick("Library", h, "Cramped")] };
        await _bastions.SaveAsync(b, 1);

        await _heroes.DeleteAsync(h, 1);

        var got = (await _bastions.GetAsync(b.Id, 1))!;
        got.Layout.Special.Should().BeEmpty();
        (await _bastions.ListHeroIdsAsync(b.Id, 1)).Should().BeEmpty();
    }

    [Fact]
    public async Task DeletingCampaign_LeavesBastionWithNullCampaign()
    {
        var c = await _campaigns.CreateAsync(1, "C", "", edition: DndVersion.Edition2024);
        var b = await _bastions.CreateAsync(1, "Keep");
        await _bastions.SetCampaignAsync(b.Id, c, 1);
        var inC = await _heroes.CreateAsync(c, "Hero");
        await _bastions.LinkHeroAsync(b.Id, inC, 1);

        await _campaigns.DeleteAsync(c, 1);

        var got = (await _bastions.GetAsync(b.Id, 1))!;
        got.CampaignId.Should().BeNull();
        (await _bastions.ListHeroIdsAsync(b.Id, 1)).Should().BeEmpty();
    }
}
