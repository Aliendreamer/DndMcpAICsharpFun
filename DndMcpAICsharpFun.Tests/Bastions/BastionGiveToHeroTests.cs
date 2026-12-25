using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.Extensions.Time.Testing;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Bastions;

[Collection("postgres")]
public sealed class BastionGiveToHeroTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private sealed class FakeData : IBastionDataSource
    {
        public Task<IReadOnlyList<FacilityData>> GetFacilitiesAsync(CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<FacilityData>>([]);
        public Task<BastionRules> GetRulesAsync(CancellationToken ct) => Task.FromResult(BastionRules.Empty);
    }

    private readonly FakeTimeProvider _clock = new(DateTimeOffset.Parse("2026-12-13T10:00:00Z"));

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private BastionRepository Repo() => new(new TestDb(pg), _clock, pg.Gate);
    private HeroRepository Heroes() => new(new TestDb(pg), _clock, pg.Gate);

    private BastionService Svc() => new(
        Repo(), Heroes(), new CampaignRepository(new TestDb(pg), _clock, pg.Gate), new FakeData(), _clock, new CryptoRandomSource());

    private Task<long> Hero(long user) =>
        Heroes().CreatePracticeAsync(
            user, "Mage", DndVersion.Edition2024,
            new CharacterSheet { Classes = [new ClassLevel { Class = "Wizard", Level = 5 }], Equipment = ["Dagger"] });

    private async Task<BastionContext> SetUpAsync(long linkedHero, params StoreItem[] stores)
    {
        var svc = Svc();
        var b = (await svc.CreateAsync(1, "Keep"))!;
        var ctx = (await svc.LoadAsync(b.Id, 1, Ct))!;
        if (linkedHero != 0) (await svc.LinkHeroAsync(ctx, linkedHero, 1)).Should().BeNull();
        await BastionSeed.PlayStateAsync(pg, b.Id, stores);
        _clock.Advance(TimeSpan.FromMinutes(1)); // a new snapshot must sort after the hero's first one
        return (await svc.LoadAsync(b.Id, 1, Ct))!;
    }

    private async Task<List<EquipmentLine>> EquipmentOf(long heroId, long user) =>
        (await Heroes().GetForUserAsync(heroId, user))!.Value.Hero.LatestSnapshot!.Sheet.Equipment;

    [Fact]
    public async Task Give_MovesOneUnit_IntoTheHerosEquipment_AndDecrementsStores()
    {
        using var _ = pg.Session.RunAsUser(1);
        var hero = await Hero(1);
        var ctx = await SetUpAsync(hero, new StoreItem("Plate Armor +1", 2));

        (await Svc().GiveToHeroAsync(ctx, "Plate Armor +1", hero, 1)).Should().BeNull();

        (await EquipmentOf(hero, 1)).Should().Equal("Dagger", "Plate Armor +1");
        (await Repo().GetAsync(ctx.Saved.Id, 1))!.Stores.Should().Equal(new StoreItem("Plate Armor +1", 2 - 1));
        ctx.Saved.Stores.Should().Equal(new StoreItem("Plate Armor +1", 1));

        (await Svc().GiveToHeroAsync(ctx, "Sword", hero, 1)).Should().Contain("Not in the Stores");
        (await EquipmentOf(hero, 1)).Should().Equal("Dagger", "Plate Armor +1");
    }

    [Fact]
    public async Task Give_OfSomethingTheHeroHas_RaisesItsQuantity()
    {
        using var _ = pg.Session.RunAsUser(1);
        var hero = await Hero(1);
        var ctx = await SetUpAsync(hero, new StoreItem("Dagger", 1));

        (await Svc().GiveToHeroAsync(ctx, "Dagger", hero, 1)).Should().BeNull();

        (await EquipmentOf(hero, 1)).Should().Equal(new EquipmentLine("Dagger", 2));
    }

    [Fact]
    public async Task Give_RefusesAnUnlinkedHero_AndAnotherUsersHero()
    {
        using var _ = pg.Session.RunAsUser(1);
        var linked = await Hero(1);
        var unlinked = await Hero(1);
        long theirs;
        using (pg.Session.RunAsUser(2))
            theirs = await Hero(2);
        var ctx = await SetUpAsync(linked, new StoreItem("Potion", 1));
        var svc = Svc();

        (await svc.GiveToHeroAsync(ctx, "Potion", unlinked, 1)).Should().NotBeNull();
        (await svc.GiveToHeroAsync(ctx, "Potion", theirs, 1)).Should().NotBeNull();

        (await Repo().GetAsync(ctx.Saved.Id, 1))!.Stores.Should().Equal(new StoreItem("Potion", 1));
        (await EquipmentOf(unlinked, 1)).Should().Equal("Dagger");
        using (pg.Session.RunAsUser(2))
            (await EquipmentOf(theirs, 2)).Should().Equal("Dagger");
    }

    [Fact]
    public async Task TwoGivesOfTheLastUnit_FromTwoTabs_OneSucceeds_TheOtherIsStale()
    {
        using var _ = pg.Session.RunAsUser(1);
        var hero = await Hero(1);
        var ctx = await SetUpAsync(hero, new StoreItem("Potion", 1));
        var ctx2 = (await Svc().LoadAsync(ctx.Saved.Id, 1, Ct))!;

        var results = await Task.WhenAll(
            Svc().GiveToHeroAsync(ctx, "Potion", hero, 1), Svc().GiveToHeroAsync(ctx2, "Potion", hero, 1));

        results.Count(r => r is null).Should().Be(1);
        results.Single(r => r is not null).Should().Be(BastionRepository.StaleMessage);
        (await EquipmentOf(hero, 1)).Count(e => e == "Potion").Should().Be(1);
        (await Repo().GetAsync(ctx.Saved.Id, 1))!.Stores.Should().BeEmpty();
    }

    [Fact]
    public async Task Give_ChecksTheLinkInTheDatabase_NotThePagesCopy()
    {
        using var _ = pg.Session.RunAsUser(1);
        var hero = await Hero(1);
        var ctx = await SetUpAsync(hero, new StoreItem("Potion", 1));
        await Repo().UnlinkHeroAsync(ctx.Saved.Id, hero, 1); // another tab unlinks; ctx still lists the hero

        (await Svc().GiveToHeroAsync(ctx, "Potion", hero, 1)).Should().Contain("not linked");
        (await Repo().GetAsync(ctx.Saved.Id, 1))!.Stores.Should().Equal(new StoreItem("Potion", 1));
    }

    [Fact]
    public async Task Give_to_a_hero_that_was_just_changed_is_refused_and_the_next_press_works()
    {
        using var _ = pg.Session.RunAsUser(1);
        var hero = await Hero(1);
        var ctx = await SetUpAsync(hero, new StoreItem("Potion", 1));
        var svc = Svc();
        svc.SaveSnapshot = (_, _, _, _, _) => throw new HeroChangedException();

        (await svc.GiveToHeroAsync(ctx, "Potion", hero, 1)).Should().Be(HeroChangedException.Text);
        (await Repo().GetAsync(ctx.Saved.Id, 1))!.Stores.Should().Equal(new StoreItem("Potion", 1));

        // A hero in a fight gets nothing either, and the item is back in the Stores.
        svc.SaveSnapshot = (_, _, _, _, _) => throw new HeroInFightException();
        (await svc.GiveToHeroAsync(ctx, "Potion", hero, 1)).Should().Be(HeroInFightException.Text);
        (await Repo().GetAsync(ctx.Saved.Id, 1))!.Stores.Should().Equal(new StoreItem("Potion", 1));

        svc.SaveSnapshot = null;
        (await svc.GiveToHeroAsync(ctx, "Potion", hero, 1)).Should().BeNull();
        (await EquipmentOf(hero, 1)).Should().Equal("Dagger", "Potion");
    }

    [Fact]
    public async Task Give_WhenTheHeroSaveFails_PutsTheUnitBack_AndRethrowsTheOriginalException()
    {
        using var _ = pg.Session.RunAsUser(1);
        var hero = await Hero(1);
        var ctx = await SetUpAsync(hero, new StoreItem("Potion", 1));
        var svc = Svc();
        svc.SaveSnapshot = (_, _, _, _, _) => throw new InvalidOperationException("snapshot failed");

        var act = () => svc.GiveToHeroAsync(ctx, "Potion", hero, 1);

        (await act.Should().ThrowAsync<InvalidOperationException>()).WithMessage("snapshot failed");
        (await Repo().GetAsync(ctx.Saved.Id, 1))!.Stores.Should().Equal(new StoreItem("Potion", 1));
        (await EquipmentOf(hero, 1)).Should().Equal("Dagger");
    }
}