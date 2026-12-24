using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Tests.Encounters;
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

    // The fighters of a fight started from an encounter of these monsters.
    private async Task<IReadOnlyList<Combatant>> StartWithAsync(bool rollHp, params EncounterMonster[] monsters)
    {
        var userId = await _users.CreateAsync("dm", TestContext.Current.CancellationToken);
        using var _ = pg.Session.RunAsUser(userId);
        var campaignId = await _campaigns.CreateAsync(userId, "Camp", "");
        var encounter = await pg.EncounterAsync(campaignId, "Ambush", monsters);

        var (refusal, combatId) = await NewService().StartEncounterAsync(
            campaignId, userId, encounter, DndVersion.Edition2014, rollHp, hidden: false);

        refusal.Should().Be(FightRefusal.None);
        return await _combats.GetCombatantsAsync(combatId, campaignId, userId);
    }

    [Fact]
    public async Task A_started_monster_gets_its_initiative_rolled_over_the_injected_rng()
    {
        var goblin = (await StartWithAsync(false, new EncounterMonster("mm.monster.goblin", "Goblin", 1, 0.25, 50))).Single();

        goblin.IsPlayer.Should().BeFalse();
        goblin.InitiativeRoll.Should().Be(1); // MinRandomSource → d20 = 1, + modifier 0
        goblin.Name.Should().Be("Goblin");
    }

    [Fact]
    public async Task A_started_monster_adds_its_initiative_modifier()
    {
        var ogre = (await StartWithAsync(false, new EncounterMonster("mm.monster.ogre", "Ogre", 1, 2, 450, 3))).Single();

        ogre.InitiativeModifier.Should().Be(3);
        ogre.InitiativeRoll.Should().Be(4);
    }

    [Theory]
    [InlineData(false, "2d6", 7)] // not rolled: the average
    [InlineData(true, "2d6", 2)] // MinRandomSource → each d6 = 1
    [InlineData(true, null, 7)] // no formula: the average
    public async Task A_started_monsters_hit_points_are_rolled_only_when_asked_and_possible(bool roll, string? formula, int hp)
    {
        var goblin = (await StartWithAsync(roll, new EncounterMonster("mm.monster.goblin", "Goblin", 1, 0.25, 50, 0, 7, formula))).Single();

        (goblin.MaxHp, goblin.CurrentHp).Should().Be((hp, hp));
    }

    [Fact]
    public async Task Started_copies_of_a_monster_are_numbered_and_have_their_ac()
    {
        var all = await StartWithAsync(false,
            new EncounterMonster("g", "Goblin", 2, 0.25, 50, Ac: 15), new EncounterMonster("g2", "Goblin", 1, 0.25, 50, Ac: 15));

        all.Select(c => c.Name).Should().BeEquivalentTo("Goblin 1", "Goblin 2", "Goblin 3");
        all.Should().OnlyContain(c => c.Ac == 15);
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
}
