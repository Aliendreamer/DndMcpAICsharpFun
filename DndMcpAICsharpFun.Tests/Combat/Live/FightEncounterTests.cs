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

    [Fact]
    public async Task Ending_a_fight_of_an_encounter_stores_what_the_dm_said_and_announces_encounters()
    {
        foreach (var defeated in new[] { true, false })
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

        // A fight without an encounter changes the state of none.
        var other = await CampaignAsync();
        await using var plain = await FightHarness.StartAsync(pg, other);
        var plainId = (await plain.StartFightAsync()).State!.CombatId;
        await plain.AddFighterAsync("Angry guard", 11);

        (await EndAsync(plain, defeated: true)).Refusal.Should().Be(FightRefusal.None);

        (await plain.CombatRowAsync(plainId))!.Defeated.Should().BeFalse();
        plain.Announcer.Items.Should().NotContain(i => i.Part == CampaignPart.Encounters);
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
        FightHarness fight, long encounter, long user = OwnerId, bool hidden = false)
    {
        using var _ = fight.AsUser(user);
        return await fight.Service.StartEncounterAsync(
            fight.CampaignId, user, encounter, DndVersion.Edition2014, hidden);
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

    [Fact]
    public async Task Start_fight_puts_the_monsters_and_the_party_into_one_fight_named_and_filed_in_the_open_session()
    {
        const long user = CoDmId;
        var campaign = await CampaignAsync();
        var encounter = await pg.EncounterAsync(campaign);
        var session = await OpenSessionAsync(campaign, TimeSpan.FromHours(1));
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        await HeroesAsync(fight, 3);
        await AllJoinAsync(campaign, session);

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
        (await SessionLinksAsync()).Should().Equal((session, encounter));
        fight.Announcer.Items.Should().Contain(i => i.Part == CampaignPart.Sessions);
    }

    [Fact]
    public async Task A_hidden_encounter_shows_players_nothing_and_a_forgotten_session_takes_it_not()
    {
        var campaign = await CampaignAsync();
        var encounter = await pg.EncounterAsync(campaign);
        await OpenSessionAsync(campaign, TimeSpan.FromDays(2));
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        await HeroesAsync(fight, 1);

        (await StartAsync(fight, encounter, hidden: true)).Should().Be(FightRefusal.None);

        using var _ = fight.AsUser(PlayerId);
        var view = (await fight.Service.GetForPlayerAsync(campaign, PlayerId))!;
        view.FightName.Should().NotContain("Bridge");
        view.Fighters.Select(f => f.Name).Should().Equal("Hero 1");

        (await SessionLinksAsync()).Should().BeEmpty();
        fight.Announcer.Items.Should().NotContain(i => i.Part == CampaignPart.Sessions);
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

    private async Task AllJoinAsync(long campaign, long session)
    {
        await using var db = pg.NewContext();
        var heroes = await db.Heroes.AsNoTracking().Where(h => h.CampaignId == campaign).ToListAsync(Ct);
        foreach (var user in heroes.Select(h => h.UserId).Distinct())
        {
            // Who joins has to exist.
            if (!await db.Users.AnyAsync(u => u.Id == user, Ct))
                db.Users.Add(new User(user, $"user{user}")
                {
                    KeycloakSubject = $"sub-{user}",
                    Email = $"user{user}@example.com",
                    CreatedAt = DateTimeOffset.UtcNow,
                });
            db.CampaignSessionPlayers.Add(new CampaignSessionPlayer
            {
                CampaignId = campaign,
                SessionId = session,
                UserId = user,
                State = AttendanceState.Joined,
                UpdatedAt = DateTime.UtcNow,
            });
        }
        db.CampaignSessionHeroes.AddRange(heroes.Select(h => new CampaignSessionHero
        {
            CampaignId = campaign,
            SessionId = session,
            HeroId = h.Id,
            AddedAt = DateTime.UtcNow,
        }));
        await db.SaveChangesAsync(Ct);
    }

    private async Task<List<(long Session, long Encounter)>> SessionLinksAsync()
    {
        await using var db = pg.NewContext();
        return (await db.CampaignSessionEncounters.AsNoTracking().ToListAsync(Ct))
            .ConvertAll(l => (l.SessionId, l.CampaignEncounterId));
    }

    // The list of fighters is made before the start: a hero that died or was replaced meanwhile must not come in.
    [Fact]
    public async Task A_hero_that_is_not_active_any_more_is_left_out_of_the_start()
    {
        var campaign = await CampaignAsync();
        var encounter = await pg.EncounterAsync(campaign);
        long dead, former, takenOut;
        await using (var db = pg.NewContext())
        {
            var one = new Hero(0, campaign, "Mira", DateTime.UtcNow) { UserId = PlayerId, Standing = HeroStanding.Dead };
            var two = new Hero(0, campaign, "Bren", DateTime.UtcNow) { UserId = PlayerId, Standing = HeroStanding.Former };
            // Taken out since the list was made: a practice hero now, which the DM no longer sees.
            var three = new Hero(0, null, "Cole", DateTime.UtcNow)
            {
                UserId = PlayerId,
                PracticeEdition = DndVersion.Edition2014,
            };
            db.Heroes.AddRange(one, two, three);
            await db.SaveChangesAsync(Ct);
            (dead, former, takenOut) = (one.Id, two.Id, three.Id);
        }

        var repo = new CombatRepository(new TestDb(pg), TimeProvider.System, pg.Gate);
        using var _ = pg.Session.RunAsUser(OwnerId);
        var (refusal, combat) = await repo.StartWithFightersAsync(
            OwnerId, campaign, encounter, "Ambush", DndVersion.Edition2014,
            [
                new Combatant { Name = "Ogre", MaxHp = 59, CurrentHp = 59 },
                new Combatant { Name = "Mira", HeroId = dead, IsPlayer = true },
                new Combatant { Name = "Bren", HeroId = former, IsPlayer = true },
                new Combatant { Name = "Cole", HeroId = takenOut, IsPlayer = true },
            ]);

        refusal.Should().Be(FightRefusal.None);
        (await repo.GetCombatantsAsync(combat, campaign, OwnerId)).Select(c => c.Name).Should().Equal("Ogre");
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
            CampaignId = campaign,
            UserId = OwnerId,
            Name = "Theirs",
            Status = CombatStatus.Active,
            Round = 1,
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
    public async Task A_refused_or_failed_start_leaves_no_fight()
    {
        var campaign = await CampaignAsync();
        var encounter = await pg.EncounterAsync(campaign);
        var other = await pg.CampaignAsync(OwnerId, "Other");
        var elsewhere = await pg.EncounterAsync(other);
        await using var fight = await FightHarness.StartAsync(pg, campaign);

        // Nobody but the DMs starts an encounter.
        foreach (var user in new[] { PlayerId, ViewerId, StrangerId })
        {
            (await StartAsync(fight, encounter, user)).Should().Be(FightRefusal.NotAllowed, $"user {user}");
            var direct = await fight.AskAsync<FightReply>(new StartEncounter(
                campaign, new FightCaller(user, CampaignRole.Player), encounter, false, DndVersion.Edition2014));

            direct.Refusal.Should().Be(FightRefusal.NotAllowed, $"user {user}");
        }

        // An encounter that is not in the campaign starts nothing.
        (await StartAsync(fight, elsewhere)).Should().Be(FightRefusal.EncounterGone);
        (await StartAsync(fight, elsewhere + 100)).Should().Be(FightRefusal.EncounterGone);

        (await StoredAsync()).Should().Be((0, 0));

        // A failure in the middle of a start.
        await HeroesAsync(fight, 2);
        fight.Probe.RefuseWhen = text => text.Contains("INSERT INTO \"Combatants\"");

        var start = () => StartAsync(fight, encounter);

        await start.Should().ThrowAsync<InvalidOperationException>();
        fight.Probe.Refused.Should().BePositive();
        (await StoredAsync()).Should().Be((0, 0));

        fight.Probe.RefuseWhen = null;
        (await StartAsync(fight, encounter)).Should().Be(FightRefusal.None);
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
    public async Task A_hit_says_what_it_changed_and_an_undo_takes_it_back_for_the_players_too()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        await fight.StartFightAsync();
        var ogre = (await fight.AddFighterAsync("Ogre", 41)).State!.Fighters.Single().Id;

        // Line 1 says the ogre joined; the step carries the number of the hit's line, for the undo.
        (await HitAsync(fight, ogre, -7)).Should().BeEquivalentTo(
            new HpAdjusted(FightRefusal.None, new HpStep(ogre, 41, 34, null, Lines: [2])));
        (await HitAsync(fight, ogre, 0)).Should().Be(new HpAdjusted(FightRefusal.None, null));
        (await HitAsync(fight, ogre, -7, ViewerId)).Should().Be(new HpAdjusted(FightRefusal.NotAllowed, null));

        // An undone hit is undone in the players' view too. The ogre is at 34 after the hit above; bring it back to 41.
        await HitAsync(fight, ogre, 7);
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
}