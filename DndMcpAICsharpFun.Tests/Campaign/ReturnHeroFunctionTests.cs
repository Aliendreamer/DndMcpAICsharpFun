using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

[Collection("postgres")]
public sealed class ReturnHeroFunctionTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private async Task<long> HeroInAsync(long campaign, long user)
    {
        await using var db = pg.NewContext();
        var hero = new Hero(0, campaign, "Pip", DateTime.UtcNow) { UserId = user };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        return hero.Id;
    }

    [Fact]
    public async Task A_caller_without_membership_gets_false_for_their_own_hero()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await HeroInAsync(c, StrangerId);

        using (pg.Session.RunAsUser(StrangerId))
        {
            await using var db = new TestDb(pg).CreateDbContext();
            var moved = await db.Database.SqlQuery<bool>($"SELECT app_return_hero({hero}) AS \"Value\"").SingleAsync(Ct);
            moved.Should().BeFalse();
        }

        await using var check = pg.NewContext();
        (await check.Heroes.SingleAsync(h => h.Id == hero, Ct)).CampaignId.Should().Be(c);
    }

    [Fact]
    public async Task Returning_the_hero_whose_turn_it_is_passes_the_turn_to_the_next_in_order()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await HeroInAsync(c, PlayerId);
        long combat, thug, goblin;
        await using (var seed = pg.NewContext())
        {
            var fight = new DndMcpAICsharpFun.Features.Combat.Combat
            {
                CampaignId = c, UserId = OwnerId, Name = "Ambush", Status = CombatStatus.Active, CreatedAt = DateTime.UtcNow,
            };
            seed.Combats.Add(fight);
            await seed.SaveChangesAsync(Ct);
            var first = new Combatant { CombatId = fight.Id, Name = "Goblin", InitiativeRoll = 20, AddedOrder = 0 };
            var pip = new Combatant { CombatId = fight.Id, HeroId = hero, Name = "Pip", IsPlayer = true, InitiativeRoll = 15, AddedOrder = 1 };
            var last = new Combatant { CombatId = fight.Id, Name = "Thug", InitiativeRoll = 10, AddedOrder = 2 };
            seed.Combatants.AddRange(first, pip, last);
            await seed.SaveChangesAsync(Ct);
            fight.CurrentTurnCombatantId = pip.Id;
            await seed.SaveChangesAsync(Ct);
            (combat, goblin, thug) = (fight.Id, first.Id, last.Id);
        }

        var heroes = new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate);
        using (pg.Session.RunAsUser(PlayerId))
            (await heroes.MoveOutAsync(hero, PlayerId)).Should().Be(MoveResult.Moved);

        await using var db = pg.NewContext();
        (await db.Combats.SingleAsync(x => x.Id == combat, Ct)).CurrentTurnCombatantId.Should().Be(thug);

        // The last in order wraps to the top.
        await db.Combats.Where(x => x.Id == combat).ExecuteUpdateAsync(s => s.SetProperty(x => x.CurrentTurnCombatantId, thug), Ct);
        var hero2 = await HeroInAsync(c, PlayerId);
        await db.Combatants.Where(x => x.Id == thug).ExecuteUpdateAsync(s => s.SetProperty(x => x.HeroId, hero2), Ct);
        using (pg.Session.RunAsUser(PlayerId))
            (await heroes.MoveOutAsync(hero2, PlayerId)).Should().Be(MoveResult.Moved);
        (await db.Combats.AsNoTracking().SingleAsync(x => x.Id == combat, Ct)).CurrentTurnCombatantId.Should().Be(goblin);
    }

    [Fact]
    public async Task Returning_the_only_combatant_clears_the_fights_turn_pointer()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await HeroInAsync(c, PlayerId);
        long combat;
        await using (var seed = pg.NewContext())
        {
            var fight = new DndMcpAICsharpFun.Features.Combat.Combat
            {
                CampaignId = c, UserId = OwnerId, Name = "Ambush", Status = CombatStatus.Active, CreatedAt = DateTime.UtcNow,
            };
            seed.Combats.Add(fight);
            await seed.SaveChangesAsync(Ct);
            var pip = new Combatant { CombatId = fight.Id, HeroId = hero, Name = "Pip", IsPlayer = true };
            seed.Combatants.Add(pip);
            await seed.SaveChangesAsync(Ct);
            fight.CurrentTurnCombatantId = pip.Id;
            await seed.SaveChangesAsync(Ct);
            combat = fight.Id;
        }

        var heroes = new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate);
        using (pg.Session.RunAsUser(PlayerId))
            (await heroes.MoveOutAsync(hero, PlayerId)).Should().Be(MoveResult.Moved);

        await using var db = pg.NewContext();
        (await db.Combatants.AnyAsync(x => x.CombatId == combat, Ct)).Should().BeFalse();
        (await db.Combats.SingleAsync(x => x.Id == combat, Ct)).CurrentTurnCombatantId.Should().BeNull();
    }
}