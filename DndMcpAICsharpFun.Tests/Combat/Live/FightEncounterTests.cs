using System.Text;

using Akka.Actor;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Encounters;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Combat.Live;

/// <summary>A fight and the encounter it was started from.</summary>
[Collection("postgres")]
public sealed class FightEncounterTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private Task<long> CampaignAsync() => SeedCampaignAsync(pg, isPublic: false, archived: false);

    private static async Task<FightEnded> EndAsync(FightHarness fight, bool defeated)
    {
        using var _ = fight.AsUser(OwnerId);
        return await fight.Service.EndAsync(fight.CampaignId, OwnerId, new Dictionary<long, int>(), defeated);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Ending_a_fight_of_an_encounter_stores_what_the_dm_said_and_announces_encounters(bool defeated)
    {
        var campaign = await CampaignAsync();
        var encounter = await pg.EncounterAsync(campaign);
        var id = await pg.FightOfAsync(campaign, encounter, CombatStatus.Active);
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        (await fight.FightAsync()).CampaignEncounterId.Should().Be(encounter);
        using (fight.AsUser(OwnerId))
            (await fight.Service.GetForDmAsync(campaign, OwnerId))!.Combat.CampaignEncounterId.Should().Be(encounter);

        (await EndAsync(fight, defeated)).Refusal.Should().Be(FightRefusal.None);

        var row = await fight.CombatRowAsync(id);
        row!.Status.Should().Be(CombatStatus.Ended);
        row.Defeated.Should().Be(defeated);
        row.CampaignEncounterId.Should().Be(encounter);
        fight.Announcer.Items.Should().Contain(i => i.Part == CampaignPart.Encounters);
    }

    [Fact]
    public async Task Ending_a_fight_without_an_encounter_changes_the_state_of_none()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        var id = (await fight.StartFightAsync()).State!.CombatId;
        await fight.AddFighterAsync("Angry guard", 11);

        (await EndAsync(fight, defeated: true)).Refusal.Should().Be(FightRefusal.None);

        (await fight.CombatRowAsync(id))!.Defeated.Should().BeFalse();
        fight.Announcer.Items.Should().NotContain(i => i.Part == CampaignPart.Encounters);
    }

    [Fact]
    public async Task A_fight_whose_encounter_is_removed_while_it_runs_ends_as_usual()
    {
        var campaign = await CampaignAsync();
        var encounter = await pg.EncounterAsync(campaign);
        var id = await pg.FightOfAsync(campaign, encounter, CombatStatus.Active);
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        await fight.AddFighterAsync("Goblin", 7);
        var library = new EncounterLibraryRepository(new TestDb(pg), TimeProvider.System);
        using (fight.AsUser(OwnerId))
            (await library.RemoveFromCampaignAsync(encounter, Ct)).Error.Should().BeNull();
        var goblin = (await fight.FightAsync()).Fighters.Single();
        await fight.DoAsync(FightHarness.Dm, new AdjustHp(goblin.Id, -2));

        (await EndAsync(fight, defeated: true)).Refusal.Should().Be(FightRefusal.None);

        var row = await fight.CombatRowAsync(id);
        row!.Status.Should().Be(CombatStatus.Ended);
        row.CampaignEncounterId.Should().BeNull("the running fight never writes the link back");
        row.Defeated.Should().BeFalse();
        (await fight.RowsAsync(id)).Single().CurrentHp.Should().Be(5);
    }

    // ---- starting from an encounter ----

    private static async Task<FightRefusal> StartAsync(
        FightHarness fight, long encounter, long user = OwnerId, bool rollHp = false, bool hidden = false)
    {
        using var _ = fight.AsUser(user);
        return await fight.Service.StartEncounterAsync(
            fight.CampaignId, user, encounter, DndVersion.Edition2014, rollHp, hidden);
    }

    private async Task<(int Fights, int Fighters)> StoredAsync()
    {
        await using var db = pg.NewContext();
        return (await db.Combats.CountAsync(Ct), await db.Combatants.CountAsync(Ct));
    }

    private static async Task HeroesAsync(FightHarness fight, int count)
    {
        for (var i = 1; i <= count; i++) await fight.HeroAsync($"Hero {i}", 38, 12);
    }

    [Theory]
    [InlineData(OwnerId)]
    [InlineData(CoDmId)]
    public async Task Start_fight_puts_the_monsters_and_the_party_into_one_fight_with_the_encounters_name(long user)
    {
        var campaign = await CampaignAsync();
        var encounter = await pg.EncounterAsync(campaign);
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        await HeroesAsync(fight, 3);

        (await StartAsync(fight, encounter, user)).Should().Be(FightRefusal.None);

        var state = await fight.FightAsync();
        state.Name.Should().Be("Bridge ambush");
        state.CampaignEncounterId.Should().Be(encounter);
        state.Fighters.Should().HaveCount(8);
        var monsters = state.Fighters.Where(f => !f.IsPlayer).ToList();
        monsters.Select(f => f.Name).Should().BeEquivalentTo("Goblin 1", "Goblin 2", "Goblin 3", "Goblin 4", "Ogre");
        monsters.Should().AllSatisfy(f =>
        {
            f.InitiativeRoll.Should().NotBeNull();
            f.Hidden.Should().BeFalse();
            f.CurrentHp.Should().Be(f.MaxHp);
        });
        monsters.Single(f => f.Name == "Ogre").MaxHp.Should().Be(59);
        state.Fighters.Where(f => f.IsPlayer).Should().AllSatisfy(f =>
        {
            f.InitiativeRoll.Should().BeNull();
            (f.CurrentHp, f.MaxHp).Should().Be((12, 38), "the hero starts with what it has now");
        });
        state.Fighters.Select(f => f.AddedOrder).Should().OnlyHaveUniqueItems();
        fight.Announcer.Items.Should().Contain(i => i.Part == CampaignPart.Combat);
    }

    [Fact]
    public async Task Rolled_hit_points_come_from_the_monsters_formula()
    {
        var campaign = await CampaignAsync();
        var encounter = await pg.EncounterAsync(campaign, "Lair", CampaignEncounterSeed.Goblins(10));
        await using var fight = await FightHarness.StartAsync(pg, campaign);

        (await StartAsync(fight, encounter, rollHp: true)).Should().Be(FightRefusal.None);

        (await fight.FightAsync()).Fighters.Should().AllSatisfy(f => f.MaxHp.Should().BeInRange(2, 12));
    }

    [Fact]
    public async Task Players_see_neither_the_monsters_nor_the_name_of_a_hidden_encounter()
    {
        var campaign = await CampaignAsync();
        var encounter = await pg.EncounterAsync(campaign);
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        await HeroesAsync(fight, 1);

        (await StartAsync(fight, encounter, hidden: true)).Should().Be(FightRefusal.None);

        using var _ = fight.AsUser(PlayerId);
        var view = (await fight.Service.GetForPlayerAsync(campaign, PlayerId))!;
        view.FightName.Should().NotContain("Bridge");
        view.Fighters.Select(f => f.Name).Should().Equal("Hero 1");
    }

    [Theory]
    [InlineData(PlayerId)]
    [InlineData(ViewerId)]
    [InlineData(StrangerId)]
    public async Task Nobody_but_the_dms_starts_an_encounter(long user)
    {
        var campaign = await CampaignAsync();
        var encounter = await pg.EncounterAsync(campaign);
        await using var fight = await FightHarness.StartAsync(pg, campaign);

        (await StartAsync(fight, encounter, user)).Should().Be(FightRefusal.NotAllowed);
        var direct = await fight.AskAsync<FightReply>(new StartEncounter(
            campaign, new FightCaller(user, CampaignRole.Player), encounter, false, false, DndVersion.Edition2014));

        direct.Refusal.Should().Be(FightRefusal.NotAllowed);
        (await StoredAsync()).Should().Be((0, 0));
    }

    [Fact]
    public async Task A_second_start_adds_nothing()
    {
        var campaign = await CampaignAsync();
        var encounter = await pg.EncounterAsync(campaign);
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        await HeroesAsync(fight, 3);
        await StartAsync(fight, encounter, CoDmId);

        (await StartAsync(fight, encounter)).Should().Be(FightRefusal.AlreadyRunning);

        (await StoredAsync()).Should().Be((1, 8));
        (await fight.FightAsync()).Fighters.Should().HaveCount(8);
    }

    [Fact]
    public async Task Two_dms_starting_at_once_get_one_fight()
    {
        var campaign = await CampaignAsync();
        var encounter = await pg.EncounterAsync(campaign);
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        await HeroesAsync(fight, 3);

        var both = await Task.WhenAll(StartAsync(fight, encounter), StartAsync(fight, encounter, CoDmId));

        both.Should().BeEquivalentTo([FightRefusal.None, FightRefusal.AlreadyRunning]);
        (await StoredAsync()).Should().Be((1, 8));
    }

    /// <summary>A session of the campaign that began <paramref name="ago"/> and is still open.</summary>
    private async Task<long> OpenSessionAsync(long campaign, TimeSpan ago)
    {
        await using var db = pg.NewContext();
        var at = DateTime.UtcNow - ago;
        var session = new CampaignSession { CampaignId = campaign, StartedAt = at, CreatedAt = at, UpdatedAt = at };
        db.CampaignSessions.Add(session);
        await db.SaveChangesAsync(Ct);
        return session.Id;
    }

    private async Task<List<(long Session, long Encounter)>> SessionLinksAsync()
    {
        await using var db = pg.NewContext();
        return (await db.CampaignSessionEncounters.AsNoTracking().ToListAsync(Ct))
            .ConvertAll(l => (l.SessionId, l.CampaignEncounterId));
    }

    [Theory]
    [InlineData(OwnerId)]
    [InlineData(CoDmId)]
    public async Task A_start_puts_the_encounter_into_the_open_session(long user)
    {
        var campaign = await CampaignAsync();
        var encounter = await pg.EncounterAsync(campaign);
        var session = await OpenSessionAsync(campaign, TimeSpan.FromHours(1));
        await using var fight = await FightHarness.StartAsync(pg, campaign);

        (await StartAsync(fight, encounter, user)).Should().Be(FightRefusal.None);

        (await SessionLinksAsync()).Should().Equal((session, encounter));
        fight.Announcer.Items.Should().Contain(i => i.Part == CampaignPart.Sessions);
    }

    [Fact]
    public async Task A_forgotten_session_takes_no_encounter_and_the_fight_starts()
    {
        var campaign = await CampaignAsync();
        var encounter = await pg.EncounterAsync(campaign);
        await OpenSessionAsync(campaign, TimeSpan.FromDays(2));
        await using var fight = await FightHarness.StartAsync(pg, campaign);

        (await StartAsync(fight, encounter)).Should().Be(FightRefusal.None);

        (await SessionLinksAsync()).Should().BeEmpty();
        fight.Announcer.Items.Should().NotContain(i => i.Part == CampaignPart.Sessions);
    }

    // The other start is not committed yet, so this one sees no fight and runs into the unique index.
    [Fact]
    public async Task A_start_that_loses_the_race_at_the_database_leaves_no_second_fight_or_fighters()
    {
        var campaign = await CampaignAsync();
        var encounter = await pg.EncounterAsync(campaign);
        await OpenSessionAsync(campaign, TimeSpan.FromHours(1));
        var repo = new CombatRepository(new TestDb(pg), TimeProvider.System, pg.Gate);
        await using var other = pg.NewContext();
        await using var tx = await other.Database.BeginTransactionAsync(Ct);
        other.Combats.Add(new global::DndMcpAICsharpFun.Features.Combat.Combat
        {
            CampaignId = campaign, UserId = OwnerId, Name = "Theirs", Status = CombatStatus.Active, Round = 1,
            CreatedAt = DateTime.UtcNow,
        });
        await other.SaveChangesAsync(Ct);

        var mine = Task.Run(async () =>
        {
            using var _ = pg.Session.RunAsUser(OwnerId);
            return await repo.StartWithFightersAsync(
                OwnerId, campaign, encounter, "Mine", DndVersion.Edition2014,
                [new Combatant { Name = "Ogre", MaxHp = 59, CurrentHp = 59 }]);
        }, Ct);
        await Wait.UntilAsync(async () =>
        {
            await using var db = pg.NewContext();
            return await db.Database.SqlQueryRaw<int>(
                """
                SELECT count(*)::int AS "Value" FROM pg_stat_activity
                 WHERE wait_event_type = 'Lock' AND datname = current_database() AND query LIKE '%INSERT INTO "Combats"%'
                """).SingleAsync(Ct) > 0;
        }, "the second insert to wait for the first");
        await tx.CommitAsync(Ct);

        (await mine).Should().Be((FightRefusal.AlreadyRunning, 0L));
        (await StoredAsync()).Should().Be((1, 0));
        (await SessionLinksAsync()).Should().BeEmpty();
    }

    [Fact]
    public async Task An_encounter_that_is_not_in_the_campaign_starts_nothing()
    {
        var campaign = await CampaignAsync();
        var other = await pg.CampaignAsync(OwnerId, "Other");
        var elsewhere = await pg.EncounterAsync(other);
        await using var fight = await FightHarness.StartAsync(pg, campaign);

        (await StartAsync(fight, elsewhere)).Should().Be(FightRefusal.EncounterGone);
        (await StartAsync(fight, elsewhere + 100)).Should().Be(FightRefusal.EncounterGone);

        (await StoredAsync()).Should().Be((0, 0));
    }

    [Fact]
    public async Task A_failure_in_the_middle_of_a_start_leaves_no_fight()
    {
        var campaign = await CampaignAsync();
        var encounter = await pg.EncounterAsync(campaign);
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        await HeroesAsync(fight, 2);
        fight.Probe.RefuseWhen = text => text.Contains("INSERT INTO \"Combatants\"");

        var start = () => StartAsync(fight, encounter);

        await start.Should().ThrowAsync<InvalidOperationException>();
        fight.Probe.Refused.Should().BePositive();
        (await StoredAsync()).Should().Be((0, 0));

        fight.Probe.RefuseWhen = null;
        (await StartAsync(fight, encounter)).Should().Be(FightRefusal.None);
    }

    [Fact]
    public async Task Thirty_goblins_and_the_party_are_in_the_fight_within_the_time_limit()
    {
        var campaign = await CampaignAsync();
        var encounter = await pg.EncounterAsync(campaign, "Horde", CampaignEncounterSeed.Goblins(30));
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        await HeroesAsync(fight, 5);
        var clock = System.Diagnostics.Stopwatch.StartNew();

        (await StartAsync(fight, encounter)).Should().Be(FightRefusal.None);
        var state = await fight.FightAsync();

        clock.Elapsed.Should().BeLessThan(TimeSpan.FromSeconds(4));
        state.Fighters.Should().HaveCount(35);
        TestContext.Current.TestOutputHelper?.WriteLine($"started in {clock.ElapsedMilliseconds} ms");
    }

    [Fact]
    public async Task The_next_encounter_takes_each_hero_with_the_hit_points_it_has_now()
    {
        var campaign = await CampaignAsync();
        var first = await pg.EncounterAsync(campaign, "First");
        var second = await pg.EncounterAsync(campaign, "Second");
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        await fight.HeroAsync("Aria", 38, 38);
        await StartAsync(fight, first);
        var aria = (await fight.FightAsync()).Fighters.Single(f => f.IsPlayer);
        await fight.DoAsync(FightHarness.Dm, new AdjustHp(aria.Id, -26));
        await EndAsync(fight, defeated: true);

        (await StartAsync(fight, second)).Should().Be(FightRefusal.None);

        (await fight.FightAsync()).Fighters.Single(f => f.IsPlayer).CurrentHp.Should().Be(12);
    }

    // ---- taking a hit back ----

    private static async Task<HpAdjusted> HitAsync(FightHarness fight, long fighter, int delta, long user = OwnerId)
    {
        using var _ = fight.AsUser(user);
        return await fight.Service.AdjustHpAsync(fight.CampaignId, user, fighter, delta);
    }

    private static async Task<FightRefusal> UndoAsync(FightHarness fight, HpStep step, long user = OwnerId)
    {
        using var _ = fight.AsUser(user);
        return await fight.Service.SendAsync(fight.CampaignId, user, new UndoHp(step));
    }

    [Fact]
    public async Task A_hit_says_what_it_changed_and_a_step_that_changed_nothing_says_nothing()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        await fight.StartFightAsync();
        var ogre = (await fight.AddFighterAsync("Ogre", 41)).State!.Fighters.Single().Id;

        (await HitAsync(fight, ogre, -7)).Should().Be(new HpAdjusted(FightRefusal.None, new HpStep(ogre, 41, 34, null)));
        (await HitAsync(fight, ogre, 0)).Should().Be(new HpAdjusted(FightRefusal.None, null));
        (await HitAsync(fight, ogre, -7, ViewerId)).Should().Be(new HpAdjusted(FightRefusal.NotAllowed, null));
    }

    [Fact]
    public async Task An_undone_hit_is_undone_in_the_players_view_too()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        await fight.StartFightAsync();
        var ogre = (await fight.AddFighterAsync("Ogre", 41)).State!.Fighters.Single().Id;
        await fight.DoAsync(FightHarness.Dm, new SetShowAll(true));

        async Task<int?> SeenByThePlayerAsync()
        {
            using var _ = fight.AsUser(PlayerId);
            return (await fight.Service.GetForPlayerAsync(campaign, PlayerId))!.Fighters.Single().CurrentHp;
        }

        var step = (await HitAsync(fight, ogre, -7)).Step!;
        (await SeenByThePlayerAsync()).Should().Be(34);
        fight.Announcer.Clear();

        (await UndoAsync(fight, step)).Should().Be(FightRefusal.None);

        (await SeenByThePlayerAsync()).Should().Be(41);
        fight.Announcer.Items.Should().Contain(i => i.Part == CampaignPart.Combat);
    }

    [Fact]
    public async Task Undo_after_a_co_dm_changed_the_same_fighter_changes_nothing()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        await fight.StartFightAsync();
        var ogre = (await fight.AddFighterAsync("Ogre", 41)).State!.Fighters.Single().Id;
        var mine = (await HitAsync(fight, ogre, -7)).Step!;
        await HitAsync(fight, ogre, -3, CoDmId);

        (await UndoAsync(fight, mine)).Should().Be(FightRefusal.HpChanged);

        (await fight.FightAsync()).Fighters.Single().CurrentHp.Should().Be(31);
    }

    [Fact]
    public async Task A_hit_can_be_taken_back_after_a_restart()
    {
        var campaign = await CampaignAsync();
        HpStep step;
        await using (var first = await FightHarness.StartAsync(pg, campaign))
        {
            await first.StartFightAsync();
            var ogre = (await first.AddFighterAsync("Ogre", 41)).State!.Fighters.Single().Id;
            step = (await HitAsync(first, ogre, -7)).Step!;
            await first.StopAsync();
        }
        await using var second = await FightHarness.StartAsync(pg, campaign);

        (await UndoAsync(second, step)).Should().Be(FightRefusal.None);

        (await second.FightAsync()).Fighters.Single().CurrentHp.Should().Be(41);
    }

    [Fact]
    public void A_stored_fight_without_an_encounter_field_still_loads()
    {
        using var system = ActorSystem.Create("old-journal");
        var serializer = new FightSerializer((ExtendedActorSystem)system);
        var old = """
            {"CombatId":1,"CampaignId":2,"Name":"Ambush","Edition":"Edition2014","Round":3,"CurrentTurnId":null,
             "FirstTurnPassed":false,"ShowAll":false,"Fighters":[],"RemovedIds":[]}
            """;

        var state = (FightState)serializer.FromBinary(Encoding.UTF8.GetBytes(old), FightSerializer.StateManifest);

        state.Round.Should().Be(3);
        state.CampaignEncounterId.Should().BeNull();
    }
}
