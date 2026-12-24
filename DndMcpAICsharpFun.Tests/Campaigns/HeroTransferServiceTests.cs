using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Tests.Campaigns;

[Collection("postgres")]
public sealed class HeroTransferServiceTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly HeroRepository _heroes = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly UserRepository _users = new(new TestDb(pg), TimeProvider.System);

    private HeroTransferService Service() => new(_heroes);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static CharacterSheet Sheet()
    {
        var s = new CharacterSheet
        {
            Strength = 10, Dexterity = 14, Constitution = 12, Intelligence = 8, Wisdom = 13, Charisma = 15,
            MaxHitPoints = 20, CurrentHitPoints = 20, ArmorClass = 15,
        };
        s.SetSingleClass("Wizard", "", 3);
        return s;
    }

    [Fact]
    public async Task Export_then_import_round_trips_into_a_new_practice_hero()
    {
        var user = await _users.CreateAsync("a", TestContext.Current.CancellationToken);
        using var _ = pg.Session.RunAsUser(user);
        var heroId = await _heroes.CreatePracticeAsync(user, "Aria the Bold", DndVersion.Edition2024, Sheet());

        var export = await Service().ExportAsync(user, heroId);
        export.Should().NotBeNull();
        export!.FileName.Should().Be("aria-the-bold.hero.json");

        var result = await Service().ImportAsync(user, export.Json);
        result.Error.Should().BeNull();
        result.HeroId.Should().NotBe(heroId);
        var (hero, edition) = (await _heroes.GetForUserAsync(result.HeroId!.Value, user))!.Value;
        hero.UserId.Should().Be(user);
        hero.CampaignId.Should().BeNull();
        hero.Name.Should().Be("Aria the Bold");
        edition.Should().Be(DndVersion.Edition2024);
        hero.LatestSnapshot!.SessionLabel.Should().Be("Imported");
        System.Text.Json.JsonSerializer.Serialize(hero.LatestSnapshot.Sheet)
            .Should().Be(System.Text.Json.JsonSerializer.Serialize(Sheet()));
    }

    [Fact]
    public async Task Export_then_import_keeps_the_current_state()
    {
        var user = await _users.CreateAsync("a", TestContext.Current.CancellationToken);
        using var _ = pg.Session.RunAsUser(user);
        var heroId = await _heroes.CreatePracticeAsync(user, "Aria", DndVersion.Edition2024, Sheet());
        await using (var db = pg.NewContext())
        {
            var row = await db.HeroStates.AsTracking().SingleAsync(s => s.HeroId == heroId, TestContext.Current.CancellationToken);
            (row.CurrentHp, row.TempHp, row.UsedPactSlots, row.Exhaustion) = (7, 4, 1, 2);
            row.UsedSlots = [2, 1, 0, 0, 0, 0, 0, 0, 0];
            row.SpentHitDice = new Dictionary<int, int> { [6] = 2 };
            row.UsedFeatures = new() { ["wizard.arcane-recovery"] = new(1) };
            row.OwnCounters = [new OwnCounter("a1", "Moon Blessing", 2, new(), new(All: true), 1)];
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var export = await Service().ExportAsync(user, heroId);
        var result = await Service().ImportAsync(user, export!.Json);

        result.Error.Should().BeNull();
        var imported = await pg.HeroStateAsync(result.HeroId!.Value);
        imported.Should().BeEquivalentTo(await pg.HeroStateAsync(heroId), o => o.Excluding(s => s.HeroId)
            .Excluding(s => s.UpdatedAt).For(s => s.OwnCounters).Exclude(c => c.Id));
        imported.CurrentHp.Should().Be(7);
    }

    [Fact]
    public async Task A_file_without_a_state_starts_with_its_hit_points_and_nothing_spent()
    {
        var user = await _users.CreateAsync("a", TestContext.Current.CancellationToken);
        using var _ = pg.Session.RunAsUser(user);
        var sheet = Sheet();
        sheet.CurrentHitPoints = 6;

        var result = await Service().ImportAsync(user, HeroJson.Write("Old", DndVersion.Edition2014, sheet));

        var state = await pg.HeroStateAsync(result.HeroId!.Value);
        state.CurrentHp.Should().Be(6);
        state.TempHp.Should().Be(0);
        state.UsedSlots.Should().Equal(new int[9]);
        state.SpentHitDice.Should().BeEmpty();
        state.Exhaustion.Should().Be(0);
    }

    [Fact]
    public async Task A_file_with_a_bad_state_creates_nothing()
    {
        var user = await _users.CreateAsync("a", TestContext.Current.CancellationToken);
        using var _ = pg.Session.RunAsUser(user);
        var json = HeroJson.Write("Pip", DndVersion.Edition2014, Sheet(), new HeroState { Exhaustion = 7 });

        var result = await Service().ImportAsync(user, json);

        result.Error.Should().Be(HeroJson.StateError);
        (await _heroes.GetAllByUserAsync(user)).Should().BeEmpty();
    }

    [Fact]
    public async Task Extra_ids_in_the_file_do_not_choose_the_owner_or_campaign()
    {
        var user = await _users.CreateAsync("a", TestContext.Current.CancellationToken);
        var other = await _users.CreateAsync("b", TestContext.Current.CancellationToken);
        using var _ = pg.Session.RunAsUser(user);
        var json = HeroJson.Write("Pip", DndVersion.Edition2014, Sheet())
            .Replace("\"format\"", $"\"userId\": {other}, \"campaignId\": 1, \"id\": 1, \"format\"");

        var result = await Service().ImportAsync(user, json);

        result.Error.Should().BeNull();
        var found = await _heroes.GetForUserAsync(result.HeroId!.Value, user);
        found!.Value.Hero.UserId.Should().Be(user);
        found.Value.Hero.CampaignId.Should().BeNull();
    }

    [Fact]
    public async Task A_bad_file_gives_a_message_and_creates_nothing()
    {
        var user = await _users.CreateAsync("a", TestContext.Current.CancellationToken);
        using var _ = pg.Session.RunAsUser(user);
        var result = await Service().ImportAsync(user, "{ nope");
        result.HeroId.Should().BeNull();
        result.Error.Should().Be(HeroJson.NotJsonError);
        (await _heroes.GetAllByUserAsync(user)).Should().BeEmpty();
    }

    [Fact]
    public async Task Export_of_another_users_hero_is_null()
    {
        var a = await _users.CreateAsync("a", TestContext.Current.CancellationToken);
        var b = await _users.CreateAsync("b", TestContext.Current.CancellationToken);
        long heroId;
        using (pg.Session.RunAsUser(a))
            heroId = await _heroes.CreatePracticeAsync(a, "Mine", DndVersion.Edition2014, Sheet());
        using var _ = pg.Session.RunAsUser(b);
        (await Service().ExportAsync(b, heroId)).Should().BeNull();
    }

    [Fact]
    public async Task Export_of_a_campaign_hero_you_only_view_is_null()
    {
        var c = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        long pip;
        await using (var db = pg.NewContext())
        {
            var hero = new Hero(0, c, "Pip", DateTime.UtcNow) { UserId = CampaignAccessWorld.PlayerId };
            db.Heroes.Add(hero);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
            db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 0, "Created", 3, DateTime.UtcNow, Sheet()));
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
            pip = hero.Id;
        }
        using (pg.Session.RunAsUser(CampaignAccessWorld.OwnerId))
        {
            // The DM can see the hero, but does not own it.
            (await _heroes.GetVisibleAsync(pip, CampaignAccessWorld.OwnerId)).Should().NotBeNull();
            (await Service().ExportAsync(CampaignAccessWorld.OwnerId, pip)).Should().BeNull();
        }
        using (pg.Session.RunAsUser(CampaignAccessWorld.ViewerId))
            (await Service().ExportAsync(CampaignAccessWorld.ViewerId, pip)).Should().BeNull();
        using (pg.Session.RunAsUser(CampaignAccessWorld.PlayerId))
            (await Service().ExportAsync(CampaignAccessWorld.PlayerId, pip)).Should().NotBeNull();
    }

    [Fact]
    public async Task Export_for_a_user_who_is_not_the_session_user_is_null()
    {
        var a = await _users.CreateAsync("a", TestContext.Current.CancellationToken);
        var b = await _users.CreateAsync("b", TestContext.Current.CancellationToken);
        using var _ = pg.Session.RunAsUser(a);
        var heroId = await _heroes.CreatePracticeAsync(a, "Mine", DndVersion.Edition2014, Sheet());
        (await Service().ExportAsync(b, heroId)).Should().BeNull();
        (await Service().ExportAsync(a, heroId)).Should().NotBeNull();
    }
}
