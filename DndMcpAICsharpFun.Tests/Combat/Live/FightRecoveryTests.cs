using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DndMcpAICsharpFun.Tests.Combat.Live;

/// <summary>A restart: the journal brings the fight back, and a fight with no readable journal starts again from its rows.</summary>
[Collection("postgres")]
public sealed class FightRecoveryTests(PostgresFixture pg) : IAsyncLifetime
{
    // The tables never follow while this host runs: only the journal can bring a change back.
    private static readonly FightTimings NeverSyncs =
        new(TimeSpan.FromHours(1), TimeSpan.FromHours(1), TimeSpan.FromMinutes(30), TimeSpan.FromSeconds(10));

    private long _campaign;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _campaign = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static Fighter Named(FightState state, string name) => state.Fighters.Single(f => f.Name == name);

    [Fact]
    public async Task Restart_keeps_every_confirmed_change_and_a_removed_fighter_stays_removed()
    {
        long combatId;
        long goblinId;
        long ogreId;
        await using (var first = await FightHarness.StartAsync(pg, _campaign, NeverSyncs))
        {
            combatId = (await first.StartFightAsync()).State!.CombatId;
            goblinId = Named((await first.AddFighterAsync("Goblin", 30, playerName: "Cloaked figure", hidden: true)).State!, "Goblin").Id;
            ogreId = Named((await first.AddFighterAsync("Ogre", 60)).State!, "Ogre").Id;
            (await first.DoAsync(FightHarness.Dm, new RemoveFighter(ogreId))).Refusal.Should().Be(FightRefusal.None);
            await first.DoAsync(FightHarness.Dm, new AdjustHp(goblinId, -8));
            await first.DoAsync(FightHarness.Dm, new SetInitiative(goblinId, 14));
            await first.DoAsync(FightHarness.Dm, new NextTurn());
            await first.DoAsync(FightHarness.Dm, new SetShowAll(true));
            (await first.RowsAsync(combatId)).Should().HaveCount(2, "the row of the removed fighter is still there");
            (await first.RowsAsync(combatId)).Single(r => r.Id == goblinId).CurrentHp.Should().Be(30, "the tables had no time to follow");
            await first.StopAsync();
        }

        await using var second = await FightHarness.StartAsync(pg, _campaign, FightHarness.Quick);
        var state = await second.FightAsync();
        var goblin = state.Fighters.Single();
        goblin.CurrentHp.Should().Be(22);
        goblin.InitiativeRoll.Should().Be(14);
        goblin.Hidden.Should().BeTrue();
        goblin.PlayerName.Should().Be("Cloaked figure");
        state.CurrentTurnId.Should().Be(goblinId);
        state.FirstTurnPassed.Should().BeTrue();
        state.ShowAll.Should().BeTrue();

        state.RemovedIds.Should().Contain(ogreId);
        await Wait.UntilAsync(async () => (await second.RowsAsync(combatId)).Count == 1, "the removal to reach the rows");

        // And the sync continues where it stopped.
        await Wait.UntilAsync(async () =>
        {
            var row = (await second.RowsAsync(combatId)).Single();
            return row is { CurrentHp: 22, Hidden: true, PlayerName: "Cloaked figure" }
                   && (await second.CombatRowAsync(combatId))!.ShowAllToPlayers;
        }, "the sync to continue after the restart");
        (await second.FightAsync()).Fighters.Select(f => f.Name).Should().Equal("Goblin");
    }

    // Exhaustion changes only a maximum that came from the hero; one the DM typed must stay the DM's in the rows too.
    [Fact]
    public async Task A_maximum_the_DM_typed_stays_the_DMs_after_a_restart_from_the_rows()
    {
        long combatId;
        var hero = 0L;
        await using (var first = await FightHarness.StartAsync(pg, _campaign, FightHarness.Quick))
        {
            hero = await first.HeroAsync("Mira", 30, 30);
            combatId = (await first.StartFightAsync()).State!.CombatId;
            using (first.AsUser(CampaignAccessWorld.OwnerId))
                (await first.Service.AddPartyAsync(_campaign, CampaignAccessWorld.OwnerId)).Should().Be(FightRefusal.None);
            var mira = (await first.FightAsync()).Fighters.Single();
            mira.HeroMaxHp.Should().Be(30);
            (await first.DoAsync(FightHarness.Dm, new SetMaxHp(mira.Id, 35))).Refusal.Should().Be(FightRefusal.None);
            await Wait.UntilAsync(async () => (await first.RowsAsync(combatId)).Single().MaxHp == 35, "the row to follow");
            await first.StopAsync();
            await first.ExecuteAsync($"DELETE FROM akka.journal WHERE persistence_id = 'fight-{combatId}'");
        }

        await using var second = await FightHarness.StartAsync(pg, _campaign, FightHarness.Quick);
        var back = (await second.FightAsync()).Fighters.Single();
        (back.HeroId, back.MaxHp, back.HeroMaxHp).Should().Be((hero, 35, (int?)null));
    }

    // The end writes the hit points and the death in one call, also when the fight came back from its journal.
    [Fact]
    public async Task A_hero_that_ends_the_fight_at_0_hit_points_is_dead()
    {
        long mira, bren;
        await using (var first = await FightHarness.StartAsync(pg, _campaign, NeverSyncs))
        {
            mira = await first.HeroAsync("Mira", 30, 25);
            bren = await first.HeroAsync("Bren", 30, 25, CampaignAccessWorld.CoDmId);
            await first.StartFightAsync();
            using var dm = first.AsUser(CampaignAccessWorld.OwnerId);
            (await first.Service.AddPartyAsync(_campaign, CampaignAccessWorld.OwnerId)).Should().Be(FightRefusal.None);
            await first.StopAsync();
        }

        await using var second = await FightHarness.StartAsync(pg, _campaign, FightHarness.Quick);
        var state = await second.FightAsync();
        using var _ = second.AsUser(CampaignAccessWorld.OwnerId);
        var ended = await second.Service.EndAsync(_campaign, CampaignAccessWorld.OwnerId, new Dictionary<long, int>
        {
            [state.Fighters.Single(f => f.HeroId == mira).Id] = 0,
            [state.Fighters.Single(f => f.HeroId == bren).Id] = 1,
        }, defeated: false);

        ended.NotSaved.Should().BeEmpty();
        await using var db = pg.NewContext();
        var standings = await db.Heroes.ToDictionaryAsync(h => h.Id, h => h.Standing, TestContext.Current.CancellationToken);
        standings[mira].Should().Be(HeroStanding.Dead);
        standings[bren].Should().Be(HeroStanding.Active);
        (await pg.HeroStateAsync(mira)).CurrentHp.Should().Be(0);
    }

    [Fact]
    public async Task A_fight_without_a_journal_loads_from_its_rows()
    {
        // A fight started the way the old tracker does, straight into the tables.
        await using var fight = await FightHarness.StartAsync(pg, _campaign);
        var heroId = await fight.HeroAsync("Mira", 30, 25);
        long combatId;
        await using (var db = pg.NewContext())
        {
            var combat = new global::DndMcpAICsharpFun.Features.Combat.Combat
            {
                CampaignId = _campaign,
                UserId = CampaignAccessWorld.OwnerId,
                Name = "Old fight",
                Edition = DndMcpAICsharpFun.Domain.DndVersion.Edition2014,
                Status = CombatStatus.Active,
                Round = 3,
                CreatedAt = DateTime.UtcNow,
                FirstTurnPassed = true,
            };
            db.Combats.Add(combat);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
            combatId = combat.Id;
            db.Combatants.AddRange(
                new Combatant { CombatId = combatId, HeroId = heroId, Name = "Mira", IsPlayer = true, MaxHp = 30, CurrentHp = 25, InitiativeRoll = 12, PlayerName = "   " },
                new Combatant { CombatId = combatId, Name = "Orc", MaxHp = 15, CurrentHp = 9, AddedOrder = 1, Hidden = true, PlayerName = "The brute" });
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var state = await fight.FightAsync();

        state.CombatId.Should().Be(combatId);
        state.Name.Should().Be("Old fight");
        state.Round.Should().Be(3);
        state.FirstTurnPassed.Should().BeTrue();
        var mira = Named(state, "Mira");
        mira.HeroOwnerId.Should().Be(CampaignAccessWorld.PlayerId);
        mira.PlayerName.Should().BeNull("a blank name for players means none");
        mira.CurrentHp.Should().Be(25);
        var orc = Named(state, "Orc");
        orc.Hidden.Should().BeTrue();
        orc.PlayerName.Should().Be("The brute");
        (await fight.CountAsync("journal", $"fight-{combatId}")).Should().Be(1, "the loaded fight is the first journal event");
    }

    [Fact]
    public async Task An_unreadable_journal_falls_back_to_the_rows()
    {
        long combatId;
        long goblinId;
        await using (var first = await FightHarness.StartAsync(pg, _campaign, FightHarness.Quick))
        {
            combatId = (await first.StartFightAsync()).State!.CombatId;
            goblinId = Named((await first.AddFighterAsync("Goblin", 30)).State!, "Goblin").Id;
            await first.DoAsync(FightHarness.Dm, new AdjustHp(goblinId, -10));
            await Wait.UntilAsync(async () => (await first.RowsAsync(combatId)).Single().CurrentHp == 20, "the hit to reach the rows");
            await first.StopAsync();

            // A version of the event this code does not know.
            var persistenceId = $"fight-{combatId}";
            await first.ExecuteAsync($"UPDATE akka.journal SET manifest = 'fight.changed.v99' WHERE persistence_id = '{persistenceId}' AND sequence_number > 1");
            (await first.CountAsync("journal", persistenceId)).Should().BeGreaterThan(1);
        }

        await using var second = await FightHarness.StartAsync(pg, _campaign, FightHarness.Quick);
        var state = await second.FightAsync();

        state.Fighters.Single().CurrentHp.Should().Be(20, "the rows are the base when the journal cannot be read");
        second.Logs.Items.Should().Contain(l => l.Level == LogLevel.Error && l.Message.Contains(combatId.ToString()));
        (await second.DoAsync(FightHarness.Dm, new AdjustHp(goblinId, -3))).State!.Fighters.Single().CurrentHp.Should().Be(17);
        await Wait.UntilAsync(async () => (await second.RowsAsync(combatId)).Single().CurrentHp == 17, "the fight to carry on");

        await second.StopAsync();
        await using var third = await FightHarness.StartAsync(pg, _campaign, FightHarness.Quick);
        (await third.FightAsync()).Fighters.Single().CurrentHp.Should().Be(17, "the journal was replaced, so the next restart reads it");
    }

    // The journal is read with the app login; taking its right to read away is a read that fails, giving it back is a read that works.
    private const string JournalRead = "akka.journal";

    [Fact]
    public async Task A_journal_that_cannot_be_read_for_a_moment_is_kept_and_read_again_on_the_next_message()
    {
        long combatId;
        await using (var first = await FightHarness.StartAsync(pg, _campaign, NeverSyncs))
        {
            combatId = (await first.StartFightAsync()).State!.CombatId;
            var goblinId = Named((await first.AddFighterAsync("Goblin", 30, hidden: true)).State!, "Goblin").Id;
            await first.DoAsync(FightHarness.Dm, new AdjustHp(goblinId, -8));
            (await first.RowsAsync(combatId)).Single().CurrentHp.Should().Be(30, "the tables had no time to follow");
            await first.StopAsync();
        }
        var persistenceId = $"fight-{combatId}";

        await using var second = await FightHarness.StartAsync(pg, _campaign, FightHarness.Quick);
        var journalRows = await second.CountAsync("journal", persistenceId);
        await second.ExecuteAsync($"REVOKE SELECT ON {JournalRead} FROM {PostgresFixture.AppRole}");
        try
        {
            var failing = () => second.GetAsync();
            await failing.Should().ThrowAsync<Exception>("a read that fails is answered with a failure, not with a fight made from the rows");
            (await second.CountAsync("journal", persistenceId)).Should().Be(journalRows, "a failed read must not clear the journal");
        }
        finally
        {
            await second.ExecuteAsync($"GRANT SELECT ON {JournalRead} TO {PostgresFixture.AppRole}");
        }

        var goblin = (await second.FightAsync()).Fighters.Single();
        goblin.CurrentHp.Should().Be(22, "the confirmed hit was in the journal, not yet in the rows");
        goblin.Hidden.Should().BeTrue();
        second.Logs.Items.Should().NotContain(l => l.Message.Contains("starts again from its rows"));
    }

    [Fact]
    public async Task A_final_sync_that_fails_loses_nothing_because_the_journal_holds_the_change()
    {
        long combatId;
        await using (var first = await FightHarness.StartAsync(pg, _campaign, FightHarness.Quick, probe => probe.RefuseFightWrites = true))
        {
            combatId = (await first.StartFightAsync()).State!.CombatId;
            var goblinId = Named((await first.AddFighterAsync("Goblin", 30, hidden: true)).State!, "Goblin").Id;
            await first.DoAsync(FightHarness.Dm, new AdjustHp(goblinId, -8));
            await first.StopAsync();
            (await first.RowsAsync(combatId)).Single().CurrentHp.Should().Be(30, "every write to the tables was refused");
        }

        await using var second = await FightHarness.StartAsync(pg, _campaign, FightHarness.Quick);
        var goblin = (await second.FightAsync()).Fighters.Single();
        goblin.CurrentHp.Should().Be(22);
        goblin.Hidden.Should().BeTrue();
    }

    [Fact]
    public async Task The_journal_is_empty_after_the_fight_ends()
    {
        await using var fight = await FightHarness.StartAsync(pg, _campaign, FightHarness.Quick);
        var combatId = (await fight.StartFightAsync()).State!.CombatId;
        var goblin = Named((await fight.AddFighterAsync("Goblin", 500)).State!, "Goblin");
        var persistenceId = $"fight-{combatId}";

        // More than a hundred events, so a snapshot exists too.
        for (var i = 0; i < 60; i++)
        {
            await fight.DoAsync(FightHarness.Dm, new AdjustHp(goblin.Id, -1));
            await fight.DoAsync(FightHarness.Dm, new AdjustHp(goblin.Id, 1));
        }
        await Wait.UntilAsync(async () => await fight.CountAsync("snapshot", persistenceId) > 0, "a snapshot");
        (await fight.CountAsync("journal", persistenceId)).Should().BeGreaterThan(100);

        var ended = await fight.AskAsync<FightEnded>(new EndFight(_campaign, FightHarness.Dm, new Dictionary<long, int>()));

        ended.Refusal.Should().Be(FightRefusal.None);
        (await fight.GetAsync()).Refusal.Should().Be(FightRefusal.NoFight);
        await Wait.UntilAsync(async () => await fight.CountAsync("journal", persistenceId) == 0
                                          && await fight.CountAsync("snapshot", persistenceId) == 0, "an empty journal");
    }

    // Three fights each with a journal, then the host goes away; the ended one and the missing one are the leftovers.
    private async Task<(long Running, long Ended, long Missing)> LeaveJournalsAsync()
    {
        var campaignB = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        var campaignC = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        await using var first = await FightHarness.StartAsync(pg, _campaign, NeverSyncs);
        var ids = new List<long>();
        foreach (var campaign in new[] { _campaign, campaignB, campaignC })
        {
            var started = await first.AskAsync<FightReply>(new StartFight(campaign, FightHarness.Dm, "Fight", DndMcpAICsharpFun.Domain.DndVersion.Edition2014));
            ids.Add(started.State!.CombatId);
            await first.AskAsync<FightReply>(new AddFighter(campaign, FightHarness.Dm, "Goblin", 20, false, null, false));
        }
        await first.StopAsync();

        // The app died after the end was stored but before the journal was purged; the campaign vanished with no actor.
        await first.ExecuteAsync($"UPDATE \"Combats\" SET \"Status\" = 'Ended' WHERE \"Id\" = {ids[1]}");
        await first.ExecuteAsync($"DELETE FROM \"Combats\" WHERE \"Id\" = {ids[2]}");
        // Snapshots too, and the persistence ids of others, which must stay.
        foreach (var id in new[] { ids[0], ids[1], ids[2] })
            await first.ExecuteAsync(
                $"INSERT INTO akka.snapshot (persistence_id, sequence_number, created, snapshot, manifest, serializer_id) VALUES ('fight-{id}', 1, 0, '\\x00', 'x', 1)");
        foreach (var other in new[] { "other-1", "fight-abc", "fight-7-x" })
            await first.ExecuteAsync(
                $"INSERT INTO akka.journal (persistence_id, sequence_number, deleted, created, manifest, message, identifier, writer_uuid) " +
                $"SELECT '{other}', sequence_number, deleted, created, manifest, message, identifier, writer_uuid FROM akka.journal WHERE persistence_id = 'fight-{ids[0]}' LIMIT 1");
        return (ids[0], ids[1], ids[2]);
    }

    [Fact]
    public async Task Startup_removes_only_the_journals_of_fights_that_are_over_and_a_failed_cleanup_leaves_the_host_running()
    {
        var (running, ended, missing) = await LeaveJournalsAsync();

        await CleanupThatFailsAsync(running, ended);
        await CleanupThatWorksAsync(running, ended, missing);
    }

    private async Task CleanupThatFailsAsync(long running, long ended)
    {
        await using var second = await FightHarness.StartAsync(
            pg, _campaign, FightHarness.Quick, probe => probe.RefuseWhen = t => t.Contains("FROM \"Combats\"") && t.Contains("ANY"));

        await Wait.UntilAsync(
            () => Task.FromResult(second.Logs.Items.Any(l => l.Level == LogLevel.Warning && l.Message.Contains("journals of fights that are over"))),
            "the warning about the failed cleanup");
        (await second.CountAsync("journal", $"fight-{ended}")).Should().BeGreaterThan(0);
        (await second.CountAsync("journal", $"fight-{running}")).Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task A_cleanup_that_times_out_logs_one_warning_and_leaves_the_host_running()
    {
        await LeaveJournalsAsync();

        // A limit of nothing: every call of the cleanup is cancelled by its own limit, as a hanging database would be.
        var hanging = FightHarness.Quick with { CleanupLimit = TimeSpan.Zero };
        await using var second = await FightHarness.StartAsync(pg, _campaign, hanging);

        await Wait.UntilAsync(
            () => Task.FromResult(second.Logs.Items.Any(l => l.Level == LogLevel.Warning && l.Message.Contains("journals of fights that are over"))),
            "the warning about the cleanup that ran out of time");
        (await second.StartFightAsync()).Refusal.Should().NotBe(FightRefusal.NotAllowed, "the host still answers");
        second.Logs.Items.Count(l => l.Level == LogLevel.Warning && l.Message.Contains("journals of fights that are over")).Should().Be(1);
    }

    private async Task CleanupThatWorksAsync(long running, long ended, long missing)
    {
        await using var second = await FightHarness.StartAsync(pg, _campaign, FightHarness.Quick);

        await Wait.UntilAsync(async () =>
            await second.CountAsync("journal", $"fight-{ended}") == 0 && await second.CountAsync("journal", $"fight-{missing}") == 0
            && await second.CountAsync("snapshot", $"fight-{ended}") == 0 && await second.CountAsync("snapshot", $"fight-{missing}") == 0,
            "the journals of the ended and the missing fight to go");
        (await second.CountAsync("journal", $"fight-{running}")).Should().BeGreaterThan(1);
        (await second.CountAsync("snapshot", $"fight-{running}")).Should().Be(1, "a running fight keeps its snapshot");
        foreach (var other in new[] { "other-1", "fight-abc", "fight-7-x" })
            (await second.CountAsync("journal", other)).Should().Be(1, $"{other} is not ours to touch");

        var state = await second.FightAsync();
        state.CombatId.Should().Be(running);
        state.Fighters.Select(f => f.Name).Should().Equal("Goblin");
    }

    [Fact]
    public async Task The_rounds_survive_a_restart_from_the_journal_and_from_the_rows()
    {
        long combatId;
        static (int, FightLineKind, string, int?)[] Lines(IEnumerable<FightLine> lines) =>
            [.. lines.Select(l => (l.Seq, l.Kind, l.Who!.Name, l.Amount))];
        (int, FightLineKind, string, int?)[] expected;
        await using (var first = await FightHarness.StartAsync(pg, _campaign, NeverSyncs))
        {
            combatId = (await first.StartFightAsync()).State!.CombatId;
            var goblin = Named((await first.AddFighterAsync("Goblin", 30)).State!, "Goblin").Id;
            var ogre = Named((await first.AddFighterAsync("Ogre", 60, hidden: true)).State!, "Ogre").Id;
            var hit = await first.DoAsync(FightHarness.Dm, new AdjustHp(goblin, -7));
            await first.DoAsync(FightHarness.Dm, new AdjustHp(ogre, -5));
            (await first.DoAsync(FightHarness.Dm, new UndoHp(hit.Step!))).Refusal.Should().Be(FightRefusal.None);
            expected = [(1, FightLineKind.Joins, "Goblin", null), (2, FightLineKind.Joins, "Ogre", null), (4, FightLineKind.Hurt, "Ogre", 5)];
            Lines((await first.FightAsync()).Lines!).Should().Equal(expected, "the hit that was taken back has no line");
            await first.StopAsync();
        }

        await using (var second = await FightHarness.StartAsync(pg, _campaign, FightHarness.Quick))
        {
            Lines((await second.FightAsync()).Lines!).Should().Equal(expected, "the journal has them");
            await Wait.UntilAsync(
                async () => Lines(FightLineJson.Read((await second.CombatRowAsync(combatId))!.LinesJson)).SequenceEqual(expected),
                "the lines to reach the row");
            await second.StopAsync();
            await second.ExecuteAsync($"DELETE FROM akka.journal WHERE persistence_id = 'fight-{combatId}'");
        }

        await using var third = await FightHarness.StartAsync(pg, _campaign, FightHarness.Quick);
        Lines((await third.FightAsync()).Lines!).Should().Equal(expected, "the rows have them");
    }

    // Every 100th change saves the whole fight; this is how such a save is read, also when it lacks a newer field.
    [Fact]
    public void A_saved_fight_state_without_a_newer_field_still_loads()
    {
        using var system = Akka.Actor.ActorSystem.Create("saved-state");
        var serializer = new FightSerializer((Akka.Actor.ExtendedActorSystem)system);
        var saved = """
            {"CombatId":1,"CampaignId":2,"Name":"Ambush","Edition":"Edition2014","Round":3,"CurrentTurnId":null,
             "FirstTurnPassed":false,"ShowAll":false,"RemovedIds":[],"Fighters":[
               {"Id":4,"HeroId":9,"HeroOwnerId":7,"Name":"Mira","PlayerName":null,"Hidden":false,"IsPlayer":true,
                "InitiativeRoll":12,"InitiativeModifier":1,"MaxHp":30,"CurrentHp":0,"Ac":15,"Conditions":[],"AddedOrder":0}]}
            """u8.ToArray();

        var state = (FightState)serializer.FromBinary(saved, FightSerializer.StateManifest);

        state.Round.Should().Be(3);
        state.CampaignEncounterId.Should().BeNull();
        state.Lines.Should().BeNull();
        var mira = state.Fighters.Single();
        (mira.DeathSuccesses, mira.DeathFailures, mira.DeathSaveRound, mira.DeathSavePending)
            .Should().Be((0, 0, (int?)null, false));
    }

    // A field renamed in an update must not come back as an empty value: the fight then starts from its rows instead.
    [Fact]
    public void A_stored_fight_with_a_missing_or_unknown_field_is_unreadable()
    {
        using var system = Akka.Actor.ActorSystem.Create("renamed-field");
        var serializer = new FightSerializer((Akka.Actor.ExtendedActorSystem)system);
        const string Good = """{"Set":null,"Removed":[4],"Turn":{"Round":2,"CurrentTurnId":7,"FirstTurnPassed":true},"ShowAll":null}""";

        // A change journaled before the rounds were kept.
        var old = (FightChanged)Read(Good);
        old.Turn!.Round.Should().Be(2);
        (old.Lines, old.Dropped).Should().Be(((IReadOnlyList<FightLine>?)null, (IReadOnlyList<int>?)null));
        FluentRead(Good.Replace("\"Round\":2,", "")).Should().Throw<System.Text.Json.JsonException>();
        FluentRead(Good.Replace("\"Removed\"", "\"Gone\"")).Should().Throw<System.Text.Json.JsonException>();

        object Read(string json) => serializer.FromBinary(System.Text.Encoding.UTF8.GetBytes(json), FightSerializer.ChangedManifest);
        Action FluentRead(string json) => () => Read(json);
    }
}