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

using Microsoft.EntityFrameworkCore;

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
        new(_combats, _heroes, _log, new DiceRoller(new MinRandomSource()),
            new global::DndMcpAICsharpFun.Features.Campaigns.Sessions.AttendanceRepository(new TestDb(pg)));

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

        // A hero with more hit points than its sheet allows is drafted with the maximum.
        var borin = await pg.ExtraHeroAsync(campaignId, "Borin", new CharacterSheet { MaxHitPoints = 12 });
        await pg.SetHeroHpAsync(borin, 30);
        await NewService().DraftPartyAsync(combatId, campaignId, userId);
        (await _combats.GetCombatantsAsync(combatId, campaignId, userId)).Single(c => c.HeroId == borin).CurrentHp.Should().Be(12);
    }

    // The fighters of a fight started from an encounter of these monsters.
    private async Task<IReadOnlyList<Combatant>> StartWithAsync(params EncounterMonster[] monsters)
    {
        var userId = await _users.CreateAsync("dm", TestContext.Current.CancellationToken);
        using var _ = pg.Session.RunAsUser(userId);
        var campaignId = await _campaigns.CreateAsync(userId, "Camp", "");
        var encounter = await pg.EncounterAsync(campaignId, "Ambush", monsters);

        var (refusal, combatId) = await NewService().StartEncounterAsync(
            campaignId, userId, encounter, DndVersion.Edition2014, hidden: false);

        refusal.Should().Be(FightRefusal.None);
        return await _combats.GetCombatantsAsync(combatId, campaignId, userId);
    }

    [Fact]
    public async Task Started_monsters_are_numbered_have_their_ac_and_modifier_and_average_hit_points()
    {
        var all = await StartWithAsync(
            new EncounterMonster("mm.monster.ogre", "Ogre", 1, 2, 450, 3),
            new EncounterMonster("g", "Goblin", 2, 0.25, 50, Ac: 15), new EncounterMonster("g2", "Goblin", 1, 0.25, 50, Ac: 15),
            new EncounterMonster("k", "Kobold", 1, 0.25, 50, 0, 7, "2d6"));

        var ogre = all.Single(c => c.Name == "Ogre");
        ogre.InitiativeModifier.Should().Be(3);
        ogre.InitiativeRoll.Should().Be(4);
        var goblins = all.Where(c => c.Name.StartsWith("Goblin")).ToList();
        goblins.Select(c => c.Name).Should().BeEquivalentTo("Goblin 1", "Goblin 2", "Goblin 3");
        goblins.Should().OnlyContain(c => c.Ac == 15);
        var kobold = all.Single(c => c.Name == "Kobold");
        (kobold.MaxHp, kobold.CurrentHp).Should().Be((7, 7), "the book's average");
    }

    [Fact]
    public async Task A_started_fight_and_the_drafted_party_take_no_dead_or_former_hero()
    {
        var userId = await _users.CreateAsync("dm", TestContext.Current.CancellationToken);
        using var _ = pg.Session.RunAsUser(userId);
        var campaignId = await _campaigns.CreateAsync(userId, "Camp", "");
        await _heroes.CreateAsync(campaignId, "Aria");
        var dead = await pg.ExtraHeroAsync(campaignId, "Dain");
        var former = await pg.ExtraHeroAsync(campaignId, "Ferra");
        await using (var db = pg.NewContext())
        {
            var ct = TestContext.Current.CancellationToken;
            await db.Heroes.Where(h => h.Id == dead)
                .ExecuteUpdateAsync(s => s.SetProperty(h => h.Standing, HeroStanding.Dead), ct);
            await db.Heroes.Where(h => h.Id == former)
                .ExecuteUpdateAsync(s => s.SetProperty(h => h.Standing, HeroStanding.Former), ct);
        }

        var encounter = await pg.EncounterAsync(campaignId, "Ambush", new EncounterMonster("g", "Goblin", 1, 0.25, 50));
        var (refusal, combatId) = await NewService().StartEncounterAsync(
            campaignId, userId, encounter, DndVersion.Edition2014, hidden: false);
        refusal.Should().Be(FightRefusal.None);
        await NewService().DraftPartyAsync(combatId, campaignId, userId);

        (await _combats.GetCombatantsAsync(combatId, campaignId, userId)).Select(c => c.Name)
            .Should().BeEquivalentTo("Aria", "Goblin");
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

        await pg.ExtraHeroAsync(campaignId, "Borin");
        await service.DraftPartyAsync(combatId, campaignId, userId);
        (await _combats.GetCombatantsAsync(combatId, campaignId, userId)).Select(c => c.Name)
            .Should().BeEquivalentTo("Aria", "Borin");
    }
}
