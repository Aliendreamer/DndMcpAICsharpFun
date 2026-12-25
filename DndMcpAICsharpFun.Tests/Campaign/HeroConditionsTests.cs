using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;

using Npgsql;

using NSubstitute;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>A hero's conditions: who sets them, what clears them, and their way into and out of a fight.</summary>
[Collection("postgres")]
public sealed class HeroConditionsTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly CombatRepository _combats = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly HeroRepository _heroes = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly CampaignLogRepository _log = new(new TestDb(pg), TimeProvider.System, pg.Gate);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private HeroStateRepository States() => new(
        new TestDb(pg), Substitute.For<IClassDataSource>(), new FixedFeatureUses(), new CryptoRandomSource(),
        TimeProvider.System);

    private CombatService Service() => new(
        _combats, _heroes, _log, new DiceRoller(new CryptoRandomSource()),
        new global::DndMcpAICsharpFun.Features.Campaigns.Sessions.AttendanceRepository(new TestDb(pg)));

    private Task<long> CampaignAsync() => SeedCampaignAsync(pg, isPublic: false, archived: false);

    private async Task<long> HeroAsync(long campaignId, long userId)
    {
        await using var db = pg.NewContext();
        var hero = new Hero(0, campaignId, "Hero " + userId, DateTime.UtcNow) { UserId = userId };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 1, "L", 2, DateTime.UtcNow,
            new CharacterSheet { MaxHitPoints = 20, CurrentHitPoints = 20 }));
        await db.SaveChangesAsync(Ct);
        return hero.Id;
    }

    private async Task<HeroStepResult> SetAsync(long userId, long heroId, Condition condition, bool on = true)
    {
        using var _ = pg.Session.RunAsUser(userId);
        return await States().StepAsync(heroId, new HeroStep.SetCondition(condition, on), Ct);
    }

    private async Task<List<Condition>> ConditionsAsync(long heroId) => (await pg.HeroStateAsync(heroId)).Conditions;

    private async Task RawAsync(long userId, long heroId, string json)
    {
        using var _ = pg.Session.RunAsUser(userId);
        await using var db = new TestDb(pg).CreateDbContext();
        await db.Database.ExecuteSqlAsync(
            $"""UPDATE "HeroStates" SET "Conditions" = {json}::jsonb, "TempHp" = "TempHp" WHERE "HeroId" = {heroId}""", Ct);
    }

    [Fact]
    public async Task The_dms_set_conditions_and_the_heros_player_cannot()
    {
        var c = await CampaignAsync();
        var hero = await HeroAsync(c, PlayerId);

        // Two DMs, each one change: neither undoes the other's, whatever their pages showed.
        await SetAsync(OwnerId, hero, Condition.Prone);
        (await SetAsync(CoDmId, hero, Condition.Poisoned)).Now!.Conditions
            .Should().Equal(Condition.Poisoned, Condition.Prone);
        (await SetAsync(CoDmId, hero, Condition.Prone, on: false)).Now!.Conditions.Should().Equal(Condition.Poisoned);
        (await SetAsync(OwnerId, hero, Condition.Exhaustion)).Refusal.Should().Be(StepRefusal.InvalidAmount);
        (await SetAsync(PlayerId, hero, Condition.Poisoned, on: false)).Now.Should().BeNull("the player may not clear it");

        var raw = () => RawAsync(PlayerId, hero, "[]");
        (await raw.Should().ThrowAsync<PostgresException>()).Which.SqlState
            .Should().Be(PostgresErrorCodes.InsufficientPrivilege);
        (await ConditionsAsync(hero)).Should().Equal(Condition.Poisoned);

        // The player's own saves still go through, also one that rewrites the same conditions.
        using (pg.Session.RunAsUser(PlayerId))
        {
            (await States().StepAsync(hero, new HeroStep.Damage(3), Ct)).Refusal.Should().Be(StepRefusal.None);
        }
        await RawAsync(PlayerId, hero, """[ "Poisoned" ]""");
        (await ConditionsAsync(hero)).Should().Equal(Condition.Poisoned);
    }

    [Fact]
    public async Task Conditions_wait_for_the_end_of_a_fight_and_a_dead_hero_takes_none()
    {
        var c = await CampaignAsync();
        var hero = await HeroAsync(c, PlayerId);
        using (pg.Session.RunAsUser(OwnerId))
        {
            var combat = (await _combats.StartAsync(OwnerId, c, "Ambush", DndVersion.Edition2014))!.Value;
            await Service().DraftPartyAsync(combat, c, OwnerId);
        }

        (await SetAsync(OwnerId, hero, Condition.Poisoned)).Refusal.Should().Be(StepRefusal.InFight);

        await using (var db = pg.NewContext())
        {
            await db.Combats.ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, CombatStatus.Ended), Ct);
            await db.Database.ExecuteSqlAsync($"""
                SELECT set_config('app.mode', 'system', false);
                UPDATE "Heroes" SET "Standing" = 'Dead' WHERE "Id" = {hero};
                """, Ct);
        }

        (await SetAsync(OwnerId, hero, Condition.Poisoned)).Refusal.Should().Be(StepRefusal.Dead);
        (await ConditionsAsync(hero)).Should().BeEmpty();
    }

    [Fact]
    public async Task A_hero_that_leaves_its_campaign_has_no_conditions()
    {
        var c = await CampaignAsync();
        var hero = await HeroAsync(c, PlayerId);
        await SetAsync(OwnerId, hero, Condition.Poisoned);

        using (pg.Session.RunAsUser(PlayerId))
            (await _heroes.MoveOutAsync(hero, PlayerId)).Should().Be(MoveResult.Moved);

        (await ConditionsAsync(hero)).Should().BeEmpty();
    }

    private async Task SqlAsync(long userId, FormattableString sql)
    {
        using var _ = pg.Session.RunAsUser(userId);
        await using var db = new TestDb(pg).CreateDbContext();
        await db.Database.ExecuteSqlAsync(sql, Ct);
    }

    [Fact]
    public async Task The_player_cannot_get_rid_of_conditions_by_sql_and_can_still_delete_the_hero()
    {
        var c = await CampaignAsync();
        var hero = await HeroAsync(c, PlayerId);
        await SetAsync(OwnerId, hero, Condition.Poisoned);
        // An own hero without a state row, to move the row to.
        long spare;
        await using (var db = pg.NewContext())
        {
            var other = new Hero(0, null, "Spare", DateTime.UtcNow) { UserId = PlayerId };
            db.Heroes.Add(other);
            await db.SaveChangesAsync(Ct);
            spare = other.Id;
        }

        var delete = () => SqlAsync(PlayerId, $"""DELETE FROM "HeroStates" WHERE "HeroId" = {hero}""");
        var move = () => SqlAsync(PlayerId, $"""UPDATE "HeroStates" SET "HeroId" = {spare} WHERE "HeroId" = {hero}""");

        (await delete.Should().ThrowAsync<PostgresException>()).Which.SqlState
            .Should().Be(PostgresErrorCodes.InsufficientPrivilege);
        (await move.Should().ThrowAsync<PostgresException>()).Which.SqlState
            .Should().Be(PostgresErrorCodes.InsufficientPrivilege);
        (await ConditionsAsync(hero)).Should().Equal(Condition.Poisoned);

        // The hero itself is the player's to delete, conditions and all.
        using (pg.Session.RunAsUser(PlayerId))
            (await _heroes.DeleteAsync(hero, PlayerId)).Should().Be(HeroDeleteResult.Done);
        await using var check = pg.NewContext();
        (await check.HeroStates.CountAsync(s => s.HeroId == hero, Ct)).Should().Be(0);
    }

    [Fact]
    public async Task A_hero_marked_dead_has_no_conditions()
    {
        var c = await CampaignAsync();
        var hero = await HeroAsync(c, PlayerId);
        await SetAsync(OwnerId, hero, Condition.Poisoned);

        using (pg.Session.RunAsUser(OwnerId))
            (await new HeroPlaceRepository(new TestDb(pg)).MarkAsync(c, hero, false, Ct))
                .Should().Be(HeroChangeResult.Changed);

        (await ConditionsAsync(hero)).Should().BeEmpty();
    }

    [Fact]
    public async Task A_stored_name_the_app_does_not_know_is_skipped()
    {
        var c = await CampaignAsync();
        var hero = await HeroAsync(c, PlayerId);

        await RawAsync(OwnerId, hero, """["Poisoned","Hexed","7",4]""");

        (await ConditionsAsync(hero)).Should().Equal(Condition.Poisoned);
    }

    [Fact]
    public async Task A_hero_takes_its_conditions_into_the_fight_and_the_kept_ones_out()
    {
        var c = await CampaignAsync();
        var picked = await HeroAsync(c, PlayerId);
        var untimed = await HeroAsync(c, CoDmId);
        await SetAsync(OwnerId, picked, Condition.Poisoned);
        await SetAsync(OwnerId, untimed, Condition.Prone);
        using var _ = pg.Session.RunAsUser(OwnerId);
        var combat = (await _combats.StartAsync(OwnerId, c, "Ambush", DndVersion.Edition2014))!.Value;
        await Service().DraftPartyAsync(combat, c, OwnerId);
        var fighters = (await _combats.GetCombatantsAsync(combat, c, OwnerId)).ToDictionary(f => f.HeroId!.Value);
        fighters[picked].Conditions.Should().Equal(new ConditionTimer(Condition.Poisoned));

        await using (var db = pg.NewContext())
        {
            var after = CombatantConditions.Serialize(
                [new(Condition.Poisoned), new(Condition.Prone), new(Condition.Blinded, 2), new(Condition.Exhaustion)]);
            await db.Combatants.ExecuteUpdateAsync(s => s.SetProperty(x => x.ConditionsJson, after), Ct);
        }

        // Only the first hero was picked for; Stunned is kept by the DM but no longer on the fighter.
        await Service().EndCombatAsync(combat, c, OwnerId, new Dictionary<long, int>(), keptConditions:
            new Dictionary<long, IReadOnlyList<Condition>>
            {
                [fighters[picked].Id] = [Condition.Poisoned, Condition.Blinded, Condition.Stunned, Condition.Exhaustion],
            });

        using var scope = new AssertionScope();
        (await ConditionsAsync(picked)).Should().Equal(Condition.Blinded, Condition.Poisoned);
        (await ConditionsAsync(untimed)).Should().Equal(
            [Condition.Poisoned, Condition.Prone], "without a choice, those without a round count stay");
    }

    [Fact]
    public async Task A_stable_hero_at_zero_stays_alive_and_any_other_dies_without_conditions()
    {
        var c = await CampaignAsync();
        var stable = await HeroAsync(c, PlayerId);
        var dying = await HeroAsync(c, CoDmId);
        await SetAsync(OwnerId, stable, Condition.Poisoned);
        await SetAsync(OwnerId, dying, Condition.Poisoned);
        using var _ = pg.Session.RunAsUser(OwnerId);
        var combat = (await _combats.StartAsync(OwnerId, c, "Ambush", DndVersion.Edition2014))!.Value;
        await Service().DraftPartyAsync(combat, c, OwnerId);
        var fighters = (await _combats.GetCombatantsAsync(combat, c, OwnerId)).ToDictionary(f => f.HeroId!.Value, f => f.Id);
        await using (var db = pg.NewContext())
        {
            var successes = new Dictionary<long, int> { [stable] = 3, [dying] = 2 };
            foreach (var (hero, count) in successes)
                await db.Combatants.Where(x => x.HeroId == hero)
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.DeathSuccesses, count), Ct);
        }

        await Service().EndCombatAsync(combat, c, OwnerId,
            new Dictionary<long, int> { [fighters[stable]] = 0, [fighters[dying]] = 0 });

        await using var check = pg.NewContext();
        var standings = await check.Heroes.ToDictionaryAsync(h => h.Id, h => h.Standing, Ct);
        using var scope = new AssertionScope();
        standings[stable].Should().Be(HeroStanding.Active);
        (await pg.HeroStateAsync(stable)).CurrentHp.Should().Be(0);
        (await ConditionsAsync(stable)).Should().Equal(Condition.Poisoned);
        standings[dying].Should().Be(HeroStanding.Dead);
        (await ConditionsAsync(dying)).Should().BeEmpty();
    }
}