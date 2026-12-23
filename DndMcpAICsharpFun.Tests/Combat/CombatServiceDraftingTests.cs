using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Tests.Persistence;

namespace DndMcpAICsharpFun.Tests.Combat;

/// <summary>A deterministic RNG that always returns the low end of the range (d20 → 1).</summary>
file sealed class MinRandomSource : IRandomSource
{
    public int Next(int minInclusive, int maxExclusive) => minInclusive;
}

[Collection("postgres")]
public sealed class CombatServiceDraftingTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly CombatRepository _combats = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly HeroRepository _heroes = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly CampaignLogRepository _log = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly CampaignRepository _campaigns = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly UserRepository _users = new(new TestDb(pg), TimeProvider.System);

    private CombatService NewService() =>
        new(_combats, _heroes, _log, new DiceRoller(new MinRandomSource()));

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact]
    public async Task Draft_party_creates_player_combatants_from_hero_sheets()
    {
        var userId = await _users.CreateAsync("dm", TestContext.Current.CancellationToken);
        using var _ = pg.Session.RunAsUser(userId);
        var campaignId = await _campaigns.CreateAsync(userId, "Camp", "");
        var heroId = await _heroes.CreateAsync(campaignId, "Aria");
        await _heroes.SaveSnapshotAsync(userId, heroId, 1, "S1",
            new CharacterSheet { MaxHitPoints = 12, ArmorClass = 15, Initiative = 3 });
        await pg.SetHeroHpAsync(heroId, 9);
        var combatId = (await _combats.StartAsync(userId, campaignId, "Fight", DndVersion.Edition2014))!.Value;

        await NewService().DraftPartyAsync(combatId, campaignId, userId);

        var combatants = await _combats.GetCombatantsAsync(combatId, campaignId, userId);
        var aria = combatants.Single();
        aria.IsPlayer.Should().BeTrue();
        aria.HeroId.Should().Be(heroId);
        aria.Name.Should().Be("Aria");
        aria.MaxHp.Should().Be(12);
        aria.CurrentHp.Should().Be(9);
        aria.Ac.Should().Be(15);
        aria.InitiativeRoll.Should().BeNull();
        aria.InitiativeModifier.Should().Be(3);
    }

    [Fact]
    public async Task A_hero_with_more_hit_points_than_its_sheet_allows_is_drafted_with_the_maximum()
    {
        var userId = await _users.CreateAsync("dm", TestContext.Current.CancellationToken);
        using var _ = pg.Session.RunAsUser(userId);
        var campaignId = await _campaigns.CreateAsync(userId, "Camp", "");
        var heroId = await _heroes.CreateAsync(campaignId, "Aria");
        await _heroes.SaveSnapshotAsync(userId, heroId, 1, "S1", new CharacterSheet { MaxHitPoints = 12 });
        await pg.SetHeroHpAsync(heroId, 30);
        var combatId = (await _combats.StartAsync(userId, campaignId, "Fight", DndVersion.Edition2014))!.Value;

        await NewService().DraftPartyAsync(combatId, campaignId, userId);

        (await _combats.GetCombatantsAsync(combatId, campaignId, userId)).Single().CurrentHp.Should().Be(12);
    }

    [Fact]
    public async Task Draft_monsters_auto_rolls_initiative_over_the_injected_rng()
    {
        var userId = await _users.CreateAsync("dm", TestContext.Current.CancellationToken);
        using var _ = pg.Session.RunAsUser(userId);
        var campaignId = await _campaigns.CreateAsync(userId, "Camp", "");
        var combatId = (await _combats.StartAsync(userId, campaignId, "Fight", DndVersion.Edition2014))!.Value;

        await NewService().DraftMonstersAsync(combatId, campaignId, userId,
            new[] { new MonsterRef("mm.monster.goblin", "Goblin", 0.25, 50) }, rollHp: false);

        var goblin = (await _combats.GetCombatantsAsync(combatId, campaignId, userId)).Single();
        goblin.IsPlayer.Should().BeFalse();
        goblin.InitiativeRoll.Should().Be(1); // MinRandomSource → d20 = 1, + modifier 0
        goblin.Name.Should().Be("Goblin");
    }


    [Fact]
    public async Task Draft_monsters_applies_the_monster_initiative_modifier()
    {
        var userId = await _users.CreateAsync("dm", TestContext.Current.CancellationToken);
        using var _ = pg.Session.RunAsUser(userId);
        var campaignId = await _campaigns.CreateAsync(userId, "Camp", "");
        var combatId = (await _combats.StartAsync(userId, campaignId, "Fight", DndVersion.Edition2014))!.Value;

        // MonsterRef with InitiativeModifier +3; MinRandomSource → d20 = 1, so init = 1 + 3 = 4.
        await NewService().DraftMonstersAsync(combatId, campaignId, userId,
            new[] { new MonsterRef("mm.monster.ogre", "Ogre", 2, 450, 3) }, rollHp: false);

        var ogre = (await _combats.GetCombatantsAsync(combatId, campaignId, userId)).Single();
        ogre.InitiativeModifier.Should().Be(3);
        ogre.InitiativeRoll.Should().Be(4);
    }

    [Fact]
    public async Task Draft_monsters_uses_average_hp_when_roll_off()
    {
        var userId = await _users.CreateAsync("dm", TestContext.Current.CancellationToken);
        using var _ = pg.Session.RunAsUser(userId);
        var campaignId = await _campaigns.CreateAsync(userId, "Camp", "");
        var combatId = (await _combats.StartAsync(userId, campaignId, "Fight", DndVersion.Edition2014))!.Value;

        await NewService().DraftMonstersAsync(combatId, campaignId, userId,
            new[] { new MonsterRef("mm.monster.goblin", "Goblin", 0.25, 50, 0, 7, "2d6") }, rollHp: false);

        var goblin = (await _combats.GetCombatantsAsync(combatId, campaignId, userId)).Single();
        goblin.MaxHp.Should().Be(7);
        goblin.CurrentHp.Should().Be(7);
    }

    [Fact]
    public async Task Draft_monsters_rolls_formula_when_roll_on()
    {
        var userId = await _users.CreateAsync("dm", TestContext.Current.CancellationToken);
        using var _ = pg.Session.RunAsUser(userId);
        var campaignId = await _campaigns.CreateAsync(userId, "Camp", "");
        var combatId = (await _combats.StartAsync(userId, campaignId, "Fight", DndVersion.Edition2014))!.Value;

        // MinRandomSource → each d6 = 1, so "2d6" rolls 2. Distinct from the average (7).
        await NewService().DraftMonstersAsync(combatId, campaignId, userId,
            new[] { new MonsterRef("mm.monster.goblin", "Goblin", 0.25, 50, 0, 7, "2d6") }, rollHp: true);

        var goblin = (await _combats.GetCombatantsAsync(combatId, campaignId, userId)).Single();
        goblin.MaxHp.Should().Be(2);
        goblin.CurrentHp.Should().Be(2);
    }

    [Fact]
    public async Task Draft_monsters_falls_back_to_average_when_formula_missing()
    {
        var userId = await _users.CreateAsync("dm", TestContext.Current.CancellationToken);
        using var _ = pg.Session.RunAsUser(userId);
        var campaignId = await _campaigns.CreateAsync(userId, "Camp", "");
        var combatId = (await _combats.StartAsync(userId, campaignId, "Fight", DndVersion.Edition2014))!.Value;

        await NewService().DraftMonstersAsync(combatId, campaignId, userId,
            new[] { new MonsterRef("x", "Ogre", 2, 450, 0, 59, null) }, rollHp: true);

        (await _combats.GetCombatantsAsync(combatId, campaignId, userId)).Single().MaxHp.Should().Be(59);
    }

    [Fact]
    public async Task Draft_party_twice_adds_each_hero_once_and_picks_up_new_heroes()
    {
        var userId = await _users.CreateAsync("dm", TestContext.Current.CancellationToken);
        using var _ = pg.Session.RunAsUser(userId);
        var campaignId = await _campaigns.CreateAsync(userId, "Camp", "");
        await _heroes.CreateAsync(campaignId, "Aria");
        var combatId = (await _combats.StartAsync(userId, campaignId, "Fight", DndVersion.Edition2014))!.Value;
        var service = NewService();

        await service.DraftPartyAsync(combatId, campaignId, userId);
        await service.DraftPartyAsync(combatId, campaignId, userId);
        (await _combats.GetCombatantsAsync(combatId, campaignId, userId)).Should().ContainSingle();

        await _heroes.CreateAsync(campaignId, "Borin");
        await service.DraftPartyAsync(combatId, campaignId, userId);
        (await _combats.GetCombatantsAsync(combatId, campaignId, userId)).Select(c => c.Name)
            .Should().BeEquivalentTo("Aria", "Borin");
    }

    [Fact]
    public async Task Draft_monsters_numbers_copies_and_sets_ac()
    {
        var userId = await _users.CreateAsync("dm", TestContext.Current.CancellationToken);
        using var _ = pg.Session.RunAsUser(userId);
        var campaignId = await _campaigns.CreateAsync(userId, "Camp", "");
        var combatId = (await _combats.StartAsync(userId, campaignId, "Fight", DndVersion.Edition2014))!.Value;
        var goblin = new MonsterRef("g", "Goblin", 0.25, 50, Ac: 15);
        var service = NewService();

        await service.DraftMonstersAsync(combatId, campaignId, userId, [goblin, goblin], rollHp: false);
        await service.DraftMonstersAsync(combatId, campaignId, userId, [goblin], rollHp: false);

        var all = await _combats.GetCombatantsAsync(combatId, campaignId, userId);
        all.Select(c => c.Name).Should().BeEquivalentTo("Goblin 1", "Goblin 2", "Goblin 3");
        all.Should().OnlyContain(c => c.Ac == 15);
    }
}