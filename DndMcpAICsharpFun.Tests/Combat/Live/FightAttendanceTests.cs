using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Encounters;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Combat.Live;

/// <summary>Which heroes a fight takes: those in the session, also one who comes while it runs.</summary>
[Collection("postgres")]
public sealed class FightAttendanceTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private long _campaign;
    private long _encounter;

    public async ValueTask InitializeAsync()
    {
        await new SessionWorld(pg).SeedUsersAsync(); // who joins has to exist
        _campaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        _encounter = await pg.EncounterAsync(_campaign);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    /// <summary>A session that is open and has nobody in it, as one run before anyone answered.</summary>
    private async Task<long> OpenSessionAsync()
    {
        await using var db = pg.NewContext();
        var at = DateTime.UtcNow.AddHours(-1);
        var session = new CampaignSession { CampaignId = _campaign, StartedAt = at, CreatedAt = at, UpdatedAt = at };
        db.CampaignSessions.Add(session);
        await db.SaveChangesAsync(Ct);
        return session.Id;
    }

    // Each hero's own player joins with it.
    private async Task JoinAsync(FightHarness fight, long session, params long[] heroes)
    {
        foreach (var hero in heroes)
        {
            long owner;
            await using (var db = pg.NewContext())
                owner = await db.Heroes.Where(h => h.Id == hero).Select(h => h.UserId).SingleAsync(Ct);
            using var _ = fight.AsUser(owner);
            (await fight.Attendance.JoinAsync(fight.CampaignId, session, [hero], Ct)).Should().Be(AttendanceResult.Saved);
        }
    }

    private async Task StartAsync(FightHarness fight)
    {
        using var _ = fight.AsUser(OwnerId);
        (await fight.Service.StartEncounterAsync(
                _campaign, OwnerId, _encounter, DndVersion.Edition2014, hidden: false))
            .Should().Be(FightRefusal.None);
    }

    private static async Task<List<long>> HeroesInFightAsync(FightHarness fight) =>
        (await fight.FightAsync()).Fighters.Where(f => f.HeroId is not null).Select(f => f.HeroId!.Value).Order().ToList();

    [Fact]
    public async Task A_fight_and_plus_party_take_only_the_heroes_in_the_session()
    {
        var session = await OpenSessionAsync();
        await using var fight = await FightHarness.StartAsync(pg, _campaign);
        var heroes = new List<long>();
        for (var i = 1; i <= 4; i++) heroes.Add(await fight.HeroAsync($"Hero {i}", 38, 12));
        await JoinAsync(fight, session, [.. heroes.Take(3)]);

        await StartAsync(fight);
        using (fight.AsUser(OwnerId)) await fight.Service.AddPartyAsync(_campaign, OwnerId);

        (await HeroesInFightAsync(fight)).Should().Equal(heroes.Take(3));
    }

    [Fact]
    public async Task Who_comes_during_a_fight_joins_it_once_and_a_removed_hero_stays_away()
    {
        var session = await OpenSessionAsync();
        await using var fight = await FightHarness.StartAsync(pg, _campaign);
        var mine = await fight.HeroAsync("Aria", 38, 12);
        var theirs = await fight.HeroAsync("Borin", 20, 20, CoDmId);
        var owners = await fight.HeroAsync("Cass", 30, 30, OwnerId);

        // Nobody joined yet: the monsters only.
        await StartAsync(fight);
        (await HeroesInFightAsync(fight)).Should().BeEmpty();

        await JoinAsync(fight, session, mine);
        var late = (await fight.FightAsync()).Fighters.Single(f => f.HeroId == mine);
        (late.CurrentHp, late.MaxHp, late.InitiativeRoll).Should().Be((12, 38, (int?)null));

        using (fight.AsUser(PlayerId))
            await fight.Attendance.NotTodayAsync(_campaign, session, Ct);
        await JoinAsync(fight, session, mine);
        (await HeroesInFightAsync(fight)).Should().Equal(mine);

        (await fight.DoAsync(FightHarness.Dm, new RemoveFighter(late.Id))).Refusal.Should().Be(FightRefusal.None);
        using (fight.AsUser(OwnerId))
            (await fight.Attendance.SetHeroAsync(_campaign, session, theirs, true, Ct)).Should().Be(AttendanceResult.Saved);
        (await HeroesInFightAsync(fight)).Should().Equal([theirs], "the DM removed the first one");

        // Running the session puts the DM and their heroes in, also into the fight.
        using (fight.AsUser(OwnerId))
            (await fight.Sessions.RunAsync(OwnerId, _campaign, Ct)).Should().NotBeNull();
        (await HeroesInFightAsync(fight)).Should().Equal(theirs, owners);
    }

    [Fact]
    public async Task A_hero_who_joins_while_the_fight_starts_is_in_it_once()
    {
        var session = await OpenSessionAsync();
        await using var fight = await FightHarness.StartAsync(pg, _campaign);
        var hero = await fight.HeroAsync("Aria", 38, 12);

        // The party has been read; the fight is not stored yet.
        fight.Probe.SlowNext(sql => sql.Contains("INSERT INTO \"Combats\""));
        var start = StartAsync(fight);
        await fight.Probe.Entered.Task.WaitAsync(TimeSpan.FromSeconds(20), Ct);
        var join = JoinAsync(fight, session, hero);
        await Task.WhenAll(start, join);

        (await HeroesInFightAsync(fight)).Should().Equal(hero);
    }

    [Fact]
    public async Task After_a_restart_a_late_hero_still_joins_and_without_a_fight_nothing_is_added()
    {
        var session = await OpenSessionAsync();
        long first, second, combat;
        await using (var before = await FightHarness.StartAsync(pg, _campaign, FightHarness.Quick))
        {
            first = await before.HeroAsync("Aria", 38, 12);
            second = await before.HeroAsync("Borin", 20, 20, CoDmId);

            // No fight yet: the join stands and no fight appears.
            await JoinAsync(before, session, first);
            (await before.GetAsync()).Refusal.Should().Be(FightRefusal.NoFight);

            await StartAsync(before);
            combat = (await before.FightAsync()).CombatId;
            await before.StopAsync();
        }

        await using var after = await FightHarness.StartAsync(pg, _campaign, FightHarness.Quick);
        using (after.AsUser(OwnerId))
            await after.Attendance.SetHeroAsync(_campaign, session, second, true, Ct);

        (await HeroesInFightAsync(after)).Should().Equal(first, second);
        (await after.RowsAsync(combat)).Count(c => c.HeroId == second).Should().Be(1);
        after.Logs.Items.Should().NotContain(l => l.Message.Contains("was not told"));
    }
}