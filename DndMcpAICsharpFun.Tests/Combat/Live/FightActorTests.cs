using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Persistence;

namespace DndMcpAICsharpFun.Tests.Combat.Live;

/// <summary>The fight actor on a real Postgres: one change at a time, the tables follow, the others are refused.</summary>
[Collection("postgres")]
public sealed class FightActorTests(PostgresFixture pg) : IAsyncLifetime
{
    private long _campaign;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _campaign = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static Fighter Named(FightState state, string name) => state.Fighters.Single(f => f.Name == name);

    [Fact]
    public async Task Changes_from_two_senders_both_count()
    {
        await using var fight = await FightHarness.StartAsync(pg, _campaign);
        await fight.HeroAsync("Mira", maxHp: 100, currentHp: 60);
        await fight.StartFightAsync();
        await fight.AskAsync<FightReply>(new AddParty(_campaign, FightHarness.Dm));
        var mira = Named(await fight.FightAsync(), "Mira");

        for (var i = 0; i < 20; i++)
        {
            var hit = fight.DoAsync(FightHarness.Dm, new AdjustHp(mira.Id, -5));
            var heal = fight.DoAsync(FightHarness.Player, new AdjustHp(mira.Id, 3));
            var replies = await Task.WhenAll(hit, heal);
            replies.Should().OnlyContain(r => r.Refusal == FightRefusal.None);
        }

        Named(await fight.FightAsync(), "Mira").CurrentHp.Should().Be(60 - 20 * 2);
    }

    [Fact]
    public async Task Rows_follow_within_two_seconds()
    {
        await using var fight = await FightHarness.StartAsync(pg, _campaign);
        var combatId = (await fight.StartFightAsync()).State!.CombatId;
        var goblin = Named((await fight.AddFighterAsync("Goblin", 30)).State!, "Goblin");

        await fight.DoAsync(FightHarness.Dm, new AdjustHp(goblin.Id, -7));
        await fight.DoAsync(FightHarness.Dm, new NextTurn());

        await Wait.UntilAsync(async () =>
        {
            var row = (await fight.RowsAsync(combatId)).Single();
            var combat = await fight.CombatRowAsync(combatId);
            return row.CurrentHp == 23 && combat!.CurrentTurnCombatantId == goblin.Id && combat.FirstTurnPassed;
        }, "the rows to follow the fight", TimeSpan.FromSeconds(2));
    }

    [Fact]
    public async Task Ending_right_after_a_hit_saves_the_hit()
    {
        // A sync that would take an hour: only the end's own sync can save the hit.
        var slow = new FightTimings(TimeSpan.FromHours(1), TimeSpan.FromHours(1), TimeSpan.FromMinutes(30), TimeSpan.FromSeconds(10));
        await using var fight = await FightHarness.StartAsync(pg, _campaign, slow);
        var heroId = await fight.HeroAsync("Mira", maxHp: 30, currentHp: 30);
        var combatId = (await fight.StartFightAsync()).State!.CombatId;
        await fight.AskAsync<FightReply>(new AddParty(_campaign, FightHarness.Dm));
        var mira = Named(await fight.FightAsync(), "Mira");

        await fight.DoAsync(FightHarness.Dm, new AdjustHp(mira.Id, -11));
        var ended = await fight.AskAsync<FightEnded>(new EndFight(_campaign, FightHarness.Dm, new Dictionary<long, int>()));

        ended.Refusal.Should().Be(FightRefusal.None);
        (await fight.CombatRowAsync(combatId))!.Status.Should().Be(DndMcpAICsharpFun.Features.Combat.CombatStatus.Ended);
        (await pg.HeroStateAsync(heroId)).CurrentHp.Should().Be(19);
        (await fight.GetAsync()).Refusal.Should().Be(FightRefusal.NoFight);
    }

    [Fact]
    public async Task A_failed_sync_is_retried()
    {
        await using var fight = await FightHarness.StartAsync(pg, _campaign, FightHarness.Quick);
        var combatId = (await fight.StartFightAsync()).State!.CombatId;
        var goblin = Named((await fight.AddFighterAsync("Goblin", 30)).State!, "Goblin");
        await Wait.UntilAsync(async () => (await fight.RowsAsync(combatId)).Single().CurrentHp == 30, "the add to settle");

        fight.Probe.RefuseFightWrites = true;
        await fight.DoAsync(FightHarness.Dm, new AdjustHp(goblin.Id, -9));
        await Wait.UntilAsync(() => Task.FromResult(fight.Probe.Refused >= 2), "two refused syncs (a retry)");
        (await fight.RowsAsync(combatId)).Single().CurrentHp.Should().Be(30);

        fight.Probe.RefuseFightWrites = false;
        await Wait.UntilAsync(async () => (await fight.RowsAsync(combatId)).Single().CurrentHp == 21, "the retry to save the hit");
        (await fight.FightAsync()).Fighters.Single().CurrentHp.Should().Be(21);
    }

    [Fact]
    public async Task Adding_the_party_shows_the_heroes_once()
    {
        await using var fight = await FightHarness.StartAsync(pg, _campaign);
        await fight.HeroAsync("Mira", 30, 30);
        await fight.HeroAsync("Thorn", 40, 40, CampaignAccessWorld.CoDmId);
        var combatId = (await fight.StartFightAsync()).State!.CombatId;

        var first = await fight.AskAsync<FightReply>(new AddParty(_campaign, FightHarness.Dm));
        var again = await fight.AskAsync<FightReply>(new AddParty(_campaign, FightHarness.Dm));

        first.State!.Fighters.Select(f => f.Name).Should().BeEquivalentTo("Mira", "Thorn");
        again.State!.Fighters.Should().HaveCount(2);
        Named(again.State, "Mira").HeroOwnerId.Should().Be(CampaignAccessWorld.PlayerId);
        (await fight.RowsAsync(combatId)).Should().HaveCount(2);
    }

    [Fact]
    public async Task Adding_the_party_right_after_removing_a_hero_brings_the_hero_back()
    {
        // The tables follow only after an hour, so the removed hero's row is still there when the party is added.
        var never = new FightTimings(TimeSpan.FromHours(1), TimeSpan.FromHours(1), TimeSpan.FromMinutes(30), TimeSpan.FromSeconds(10));
        await using var fight = await FightHarness.StartAsync(pg, _campaign, never);
        await fight.HeroAsync("Mira", 30, 30);
        await fight.StartFightAsync();
        var mira = Named((await fight.AskAsync<FightReply>(new AddParty(_campaign, FightHarness.Dm))).State!, "Mira");

        (await fight.DoAsync(FightHarness.Dm, new RemoveFighter(mira.Id))).State!.Fighters.Should().BeEmpty();
        var again = await fight.AskAsync<FightReply>(new AddParty(_campaign, FightHarness.Dm));

        again.State!.Fighters.Select(f => f.Name).Should().Equal("Mira");
    }

    // An open hero page asks the tables whether the hero is still in the fight, and they follow a moment later.
    [Fact]
    public async Task Removing_a_hero_is_announced_again_once_its_row_is_gone()
    {
        await using var fight = await FightHarness.StartAsync(pg, _campaign);
        await fight.HeroAsync("Mira", 30, 30);
        var combatId = (await fight.StartFightAsync()).State!.CombatId;
        var mira = Named((await fight.AskAsync<FightReply>(new AddParty(_campaign, FightHarness.Dm))).State!, "Mira");
        await Wait.UntilAsync(async () => (await fight.RowsAsync(combatId)).Count == 1, "the hero's row");
        fight.Announcer.Clear();

        await fight.DoAsync(FightHarness.Dm, new RemoveFighter(mira.Id));

        await Wait.UntilAsync(
            () => Task.FromResult(fight.Announcer.Items.Count(i => i.Part == CampaignPart.Combat) == 2),
            "the announcement after the row is gone");
        (await fight.RowsAsync(combatId)).Should().BeEmpty();
    }

    [Fact]
    public async Task A_player_cannot_start_add_or_end()
    {
        await using var fight = await FightHarness.StartAsync(pg, _campaign);
        (await fight.StartFightAsync(caller: FightHarness.Player)).Refusal.Should().Be(FightRefusal.NotAllowed);
        (await fight.GetAsync()).Refusal.Should().Be(FightRefusal.NoFight);

        var combatId = (await fight.StartFightAsync()).State!.CombatId;
        (await fight.StartFightAsync(caller: FightHarness.Player)).Refusal.Should().Be(FightRefusal.NotAllowed);
        (await fight.StartFightAsync()).Refusal.Should().Be(FightRefusal.AlreadyRunning);

        var player = FightHarness.Player;
        (await fight.AskAsync<FightReply>(new AddParty(_campaign, player))).Refusal.Should().Be(FightRefusal.NotAllowed);
        (await fight.AskAsync<FightReply>(new AddFighter(_campaign, player, "Orc", 10, false, null, false)))
            .Refusal.Should().Be(FightRefusal.NotAllowed);
        (await fight.AskAsync<FightReply>(new AddMonsters(_campaign, player, [], false, false)))
            .Refusal.Should().Be(FightRefusal.NotAllowed);
        (await fight.AskAsync<FightEnded>(new EndFight(_campaign, player, new Dictionary<long, int>())))
            .Refusal.Should().Be(FightRefusal.NotAllowed);

        (await fight.FightAsync()).Fighters.Should().BeEmpty();
        (await fight.RowsAsync(combatId)).Should().BeEmpty();
        (await fight.CombatRowAsync(combatId))!.Status.Should().Be(DndMcpAICsharpFun.Features.Combat.CombatStatus.Active);
    }

    [Fact]
    public async Task A_hero_that_leaves_on_its_turn_is_gone_and_the_turn_moves_on()
    {
        await using var fight = await FightHarness.StartAsync(pg, _campaign);
        await fight.HeroAsync("Mira", 30, 30);
        await fight.HeroAsync("Thorn", 40, 40, CampaignAccessWorld.CoDmId);
        var combatId = (await fight.StartFightAsync()).State!.CombatId;
        var party = (await fight.AskAsync<FightReply>(new AddParty(_campaign, FightHarness.Dm))).State!;
        var mira = Named(party, "Mira");
        var thorn = Named(party, "Thorn");
        await fight.DoAsync(FightHarness.Dm, new SetInitiative(mira.Id, 18));
        await fight.DoAsync(FightHarness.Dm, new SetInitiative(thorn.Id, 12));
        (await fight.DoAsync(FightHarness.Dm, new NextTurn())).State!.CurrentTurnId.Should().Be(thorn.Id);
        (await fight.DoAsync(FightHarness.Dm, new NextTurn())).State!.CurrentTurnId.Should().Be(mira.Id);

        // The database function that takes a leaving hero out of the fight deletes its row; the worker then tells the table.
        await fight.ExecuteAsync($"DELETE FROM \"Combatants\" WHERE \"Id\" = {mira.Id}");
        await fight.TellAsync(new CampaignRowsChanged(_campaign));

        var state = await fight.FightAsync();
        state.Fighters.Select(f => f.Id).Should().Equal(thorn.Id);
        state.CurrentTurnId.Should().Be(thorn.Id);
        state.RemovedIds.Should().Contain(mira.Id);
        (await fight.RowsAsync(combatId)).Select(r => r.Id).Should().Equal(thorn.Id);
    }

    [Fact]
    public async Task A_change_found_in_the_rows_is_announced_after_the_state_changed()
    {
        await using var fight = await FightHarness.StartAsync(pg, _campaign);
        await fight.HeroAsync("Mira", 30, 30);
        await fight.HeroAsync("Thorn", 40, 40, CampaignAccessWorld.CoDmId);
        await fight.StartFightAsync();
        var party = (await fight.AskAsync<FightReply>(new AddParty(_campaign, FightHarness.Dm))).State!;
        var mira = Named(party, "Mira");
        fight.Announcer.Clear();

        // What a page does when told: it reads. Nobody announced the removal (the database function did, before the actor knew).
        Task<FightReply>? read = null;
        fight.Announcer.OnAnnounce = part =>
        {
            if (part == CampaignPart.Combat) read ??= Task.Run(() => fight.GetAsync());
        };
        await fight.ExecuteAsync($"DELETE FROM \"Combatants\" WHERE \"Id\" = {mira.Id}");
        await fight.TellAsync(new CampaignRowsChanged(_campaign));

        await Wait.UntilAsync(
            () => Task.FromResult(Volatile.Read(ref read) is not null), "the announcement after the removal"); // recorded first, then read
        (await read!).State!.Fighters.Select(f => f.Name).Should().Equal("Thorn");
        await fight.GetAsync();
        fight.Announcer.Items.Count(i => i.Part == CampaignPart.Combat).Should().Be(1);
    }

    [Fact]
    public async Task Reads_do_not_touch_the_fight_tables()
    {
        await using var fight = await FightHarness.StartAsync(pg, _campaign);
        await fight.StartFightAsync();

        var before = fight.Probe.Count;
        for (var i = 0; i < 50; i++) (await fight.GetAsync()).Refusal.Should().Be(FightRefusal.None);

        fight.Probe.Count.Should().Be(before);
    }

    [Fact]
    public async Task A_deleted_campaign_answers_NoFight()
    {
        await using var fight = await FightHarness.StartAsync(pg, _campaign);
        var combatId = (await fight.StartFightAsync()).State!.CombatId;
        (await fight.GetAsync()).Refusal.Should().Be(FightRefusal.None);

        using (pg.Session.RunAsUser(CampaignAccessWorld.OwnerId))
            await new CampaignRepository(new TestDb(pg), TimeProvider.System, pg.Gate)
                .DeleteAsync(_campaign, CampaignAccessWorld.OwnerId);
        await fight.TellAsync(new CampaignRowsChanged(_campaign));

        (await fight.GetAsync()).Refusal.Should().Be(FightRefusal.NoFight);
        (await fight.GetAsync()).Refusal.Should().Be(FightRefusal.NoFight);
        await Wait.UntilAsync(async () => await fight.CountAsync("journal", $"fight-{combatId}") == 0, "the journal to go");
    }

    [Fact]
    public async Task The_change_announces_after_it_is_stored()
    {
        await using var fight = await FightHarness.StartAsync(pg, _campaign);
        var combatId = (await fight.StartFightAsync()).State!.CombatId;
        var goblin = Named((await fight.AddFighterAsync("Goblin", 30)).State!, "Goblin");
        var persistenceId = $"fight-{combatId}";
        var storedBefore = await fight.CountAsync("journal", persistenceId);

        fight.Announcer.AtAnnounce = () => fight.CountNow("journal", persistenceId);
        fight.Announcer.Clear();
        await fight.DoAsync(FightHarness.Dm, new AdjustHp(goblin.Id, -4));

        await Wait.UntilAsync(
            () => Task.FromResult(fight.Announcer.Items.Any(i => i.Part == CampaignPart.Combat)), "the announcement");
        var announced = fight.Announcer.Items.Single(i => i.Part == CampaignPart.Combat);
        announced.CampaignId.Should().Be(_campaign);
        announced.Seen.Should().Be(storedBefore + 1, "the event is in the journal when the pages are told");
    }

    [Fact]
    public async Task A_journal_that_refuses_a_change_leaves_the_fight_as_it_was()
    {
        await using var fight = await FightHarness.StartAsync(pg, _campaign);
        await fight.StartFightAsync();
        var goblin = Named((await fight.AddFighterAsync("Goblin", 30)).State!, "Goblin");

        await fight.ExecuteAsync("ALTER TABLE akka.journal RENAME TO journal_away");
        try
        {
            var refused = async () => await fight.DoAsync(FightHarness.Dm, new AdjustHp(goblin.Id, -5));
            await refused.Should().ThrowAsync<Exception>();
        }
        finally
        {
            await fight.ExecuteAsync("ALTER TABLE akka.journal_away RENAME TO journal");
        }

        (await fight.FightAsync()).Fighters.Single().CurrentHp.Should().Be(30);
        (await fight.DoAsync(FightHarness.Dm, new AdjustHp(goblin.Id, -5))).State!.Fighters.Single().CurrentHp.Should().Be(25);
    }

    [Fact]
    public async Task A_second_start_answers_AlreadyRunning()
    {
        long combatId;
        await using (var first = await FightHarness.StartAsync(pg, _campaign))
        {
            combatId = (await first.StartFightAsync()).State!.CombatId;
            var again = await first.StartFightAsync("Another");
            again.Refusal.Should().Be(FightRefusal.AlreadyRunning);
            again.State.Should().BeNull();
            await first.StopAsync();
        }

        // After a restart the table has no fight actor yet and finds the running fight in the tables.
        await using var second = await FightHarness.StartAsync(pg, _campaign);
        (await second.StartFightAsync("Another")).Refusal.Should().Be(FightRefusal.AlreadyRunning);
        (await second.FightAsync()).CombatId.Should().Be(combatId);
        await using var db = pg.NewContext();
        db.Combats.Count(c => c.CampaignId == _campaign).Should().Be(1);
    }

    [Fact]
    public async Task Monsters_and_fighters_arrive_with_their_hidden_flag_and_player_name()
    {
        await using var fight = await FightHarness.StartAsync(pg, _campaign);
        var combatId = (await fight.StartFightAsync()).State!.CombatId;

        var goblin = new DndMcpAICsharpFun.Features.Encounters.MonsterRef("goblin", "Goblin", 0.25, 50, 2, 7, null, 15);
        var monsters = await fight.AskAsync<FightReply>(new AddMonsters(_campaign, FightHarness.Dm, [goblin, goblin], false, true));
        var stranger = await fight.AskAsync<FightReply>(
            new AddFighter(_campaign, FightHarness.Dm, "Cloaked figure", 12, false, "  A stranger ", true));
        var friend = await fight.AskAsync<FightReply>(new AddFighter(_campaign, FightHarness.Dm, "Pip", 8, true, null, false));

        var state = friend.State!;
        state.Fighters.Should().HaveCount(4);
        var hiddenGoblins = state.Fighters.Where(f => f.Name.StartsWith("Goblin")).ToList();
        hiddenGoblins.Should().HaveCount(2).And.OnlyContain(f => f.Hidden && f.MaxHp == 7 && f.Ac == 15 && !f.IsPlayer && f.PlayerName == null);
        var cloaked = Named(state, "Cloaked figure");
        cloaked.Hidden.Should().BeTrue();
        cloaked.PlayerName.Should().Be("A stranger");
        var pip = Named(state, "Pip");
        pip.Hidden.Should().BeFalse();
        pip.IsPlayer.Should().BeTrue();
        pip.PlayerName.Should().BeNull();
        monsters.State!.Fighters.Should().HaveCount(2);
        stranger.State!.Fighters.Should().HaveCount(3);

        var rows = await fight.RowsAsync(combatId);
        rows.Count(r => r.Hidden).Should().Be(3);
        rows.Single(r => r.Name == "Cloaked figure").PlayerName.Should().Be("A stranger");
    }

    [Fact]
    public async Task A_change_sent_during_an_add_waits_for_it_and_counts()
    {
        await using var fight = await FightHarness.StartAsync(pg, _campaign);
        await fight.StartFightAsync();
        var goblin = Named((await fight.AddFighterAsync("Goblin", 30)).State!, "Goblin");

        fight.Probe.SlowNext(t => t.StartsWith("INSERT", StringComparison.OrdinalIgnoreCase) && t.Contains("\"Combatants\""));
        var add = fight.AddFighterAsync("Orc", 60);
        await fight.Probe.Entered.Task.WaitAsync(TimeSpan.FromSeconds(20), TestContext.Current.CancellationToken);
        var hit = await fight.DoAsync(FightHarness.Dm, new AdjustHp(goblin.Id, -4));
        var added = await add;

        added.State!.Fighters.Select(f => f.Name).Should().BeEquivalentTo("Goblin", "Orc");
        hit.Refusal.Should().Be(FightRefusal.None);
        hit.State!.Fighters.Select(f => f.Name).Should().BeEquivalentTo(["Goblin", "Orc"], "the change was applied after the add");
        Named(hit.State, "Goblin").CurrentHp.Should().Be(26);
        Named(await fight.FightAsync(), "Orc").MaxHp.Should().Be(60);
    }

    [Fact]
    public async Task A_change_whose_deadline_passes_while_it_waits_behind_a_slow_add_is_dropped()
    {
        var clock = new Microsoft.Extensions.Time.Testing.FakeTimeProvider(DateTimeOffset.UtcNow);
        await using var fight = await FightHarness.StartAsync(pg, _campaign, clock: clock);
        await fight.StartFightAsync();
        var goblin = Named((await fight.AddFighterAsync("Goblin", 30)).State!, "Goblin");

        fight.Probe.SlowNext(t => t.StartsWith("INSERT", StringComparison.OrdinalIgnoreCase) && t.Contains("\"Combatants\""));
        var add = fight.AddFighterAsync("Orc", 60);
        await fight.Probe.Entered.Task.WaitAsync(TimeSpan.FromSeconds(20), TestContext.Current.CancellationToken);
        await fight.TellAsync(new ChangeFight(_campaign, FightHarness.Dm, new AdjustHp(goblin.Id, -4), clock.GetUtcNow().AddSeconds(5)));
        clock.Advance(TimeSpan.FromSeconds(6)); // the sender gave up while the change waited
        await add;

        var state = await fight.FightAsync(); // queues behind the dropped change
        Named(state, "Goblin").CurrentHp.Should().Be(30, "a change its sender gave up on is not applied later");
        state.Fighters.Should().HaveCount(2);
    }

    [Fact]
    public async Task A_message_whose_deadline_has_passed_is_dropped_before_anything_is_decided_or_written()
    {
        var clock = new Microsoft.Extensions.Time.Testing.FakeTimeProvider(DateTimeOffset.UtcNow);
        await using var fight = await FightHarness.StartAsync(pg, _campaign, clock: clock);
        var combatId = (await fight.StartFightAsync()).State!.CombatId;
        var goblin = Named((await fight.AddFighterAsync("Goblin", 30)).State!, "Goblin");
        var past = clock.GetUtcNow().AddSeconds(-1);

        await fight.TellAsync(new ChangeFight(_campaign, FightHarness.Dm, new AdjustHp(goblin.Id, -4), past));
        await fight.TellAsync(new AddFighter(_campaign, FightHarness.Dm, "Orc", 60, false, null, false, past));
        await fight.TellAsync(new AddParty(_campaign, FightHarness.Dm, past));
        await fight.TellAsync(new AddMonsters(_campaign, FightHarness.Dm, [new("ogre", "Ogre", 2, 450, 0, 59)], false, false, past));
        await fight.TellAsync(new EndFight(_campaign, FightHarness.Dm, new Dictionary<long, int>(), past));
        await fight.TellAsync(new StartFight(_campaign, FightHarness.Dm, "Second", DndVersion.Edition2014, past));

        var state = await fight.FightAsync();
        state.CombatId.Should().Be(combatId, "the fight was not ended");
        state.Fighters.Should().ContainSingle().Which.CurrentHp.Should().Be(30);
        (await fight.RowsAsync(combatId)).Should().ContainSingle();
    }

    [Fact]
    public async Task An_expired_start_creates_no_fight()
    {
        var clock = new Microsoft.Extensions.Time.Testing.FakeTimeProvider(DateTimeOffset.UtcNow);
        await using var fight = await FightHarness.StartAsync(pg, _campaign, clock: clock);

        await fight.TellAsync(new StartFight(_campaign, FightHarness.Dm, "Late", DndVersion.Edition2014, clock.GetUtcNow().AddSeconds(-1)));

        (await fight.GetAsync()).Refusal.Should().Be(FightRefusal.NoFight);
        (await fight.ExecuteScalarAsync("SELECT count(*) FROM \"Combats\"")).Should().Be(0);
    }

    /// <summary>Every column the sync writes, and the ones it must leave alone, for every fighter and the fight row.</summary>
    private static async Task<string> RowsDifferAsync(FightHarness fight, FightState state)
    {
        var rows = await fight.RowsAsync(state.CombatId);
        var combat = await fight.CombatRowAsync(state.CombatId);
        var diffs = new List<string>();
        void Check<T>(string what, T row, T held)
        {
            if (!EqualityComparer<T>.Default.Equals(row, held)) diffs.Add($"{what}: row {row}, fight {held}");
        }

        Check("fighter count", rows.Count, state.Fighters.Count);
        foreach (var f in state.Fighters)
        {
            var row = rows.SingleOrDefault(r => r.Id == f.Id);
            if (row is null)
            {
                diffs.Add($"{f.Name}: no row");
                continue;
            }
            Check($"{f.Name} name", row.Name, f.Name);
            Check($"{f.Name} hero", row.HeroId, f.HeroId);
            Check($"{f.Name} isPlayer", row.IsPlayer, f.IsPlayer);
            Check($"{f.Name} initiative", row.InitiativeRoll, f.InitiativeRoll);
            Check($"{f.Name} modifier", row.InitiativeModifier, f.InitiativeModifier);
            Check($"{f.Name} maxHp", row.MaxHp, f.MaxHp);
            Check($"{f.Name} currentHp", row.CurrentHp, f.CurrentHp);
            Check($"{f.Name} ac", row.Ac, f.Ac);
            Check($"{f.Name} addedOrder", row.AddedOrder, f.AddedOrder);
            Check($"{f.Name} hidden", row.Hidden, f.Hidden);
            Check($"{f.Name} playerName", string.IsNullOrWhiteSpace(row.PlayerName) ? null : row.PlayerName, f.PlayerName);
            Check($"{f.Name} concentration", row.Concentration, f.Concentration);
            Check($"{f.Name} conditions", string.Join(",", row.Conditions), string.Join(",", f.Conditions));
        }
        Check("round", combat!.Round, state.Round);
        Check("current turn", combat.CurrentTurnCombatantId, state.CurrentTurnId);
        Check("first turn passed", combat.FirstTurnPassed, state.FirstTurnPassed);
        Check("show all", combat.ShowAllToPlayers, state.ShowAll);
        Check("fight name", combat.Name, state.Name);
        Check("edition", combat.Edition, state.Edition);
        return string.Join("; ", diffs);
    }

    [Fact]
    public async Task Every_command_reaches_the_rows_column_by_column()
    {
        await using var fight = await FightHarness.StartAsync(pg, _campaign, FightHarness.Quick);
        await fight.StartFightAsync();
        long Id(FightState s, string name) => Named(s, name).Id;
        var state = (await fight.AddFighterAsync("Ann", 20)).State!;
        state = (await fight.AddFighterAsync("Bob", 20)).State!;
        state = (await fight.AddFighterAsync("Cid", 20)).State!;
        state = (await fight.AddFighterAsync("Dax", 20)).State!;
        long ann = Id(state, "Ann"), bob = Id(state, "Bob"), cid = Id(state, "Cid"), dax = Id(state, "Dax");

        async Task Send(FightCommand command) =>
            (await fight.DoAsync(FightHarness.Dm, command)).Refusal.Should().Be(FightRefusal.None, command.GetType().Name);

        await Send(new SetInitiative(ann, 15));
        await Send(new SetInitiative(bob, 15));
        await Send(new SetInitiative(cid, 10));
        await Send(new SetInitiative(dax, 5));
        await Send(new SetInitiative(dax, null));
        await Send(new SetMaxHp(bob, 30));
        await Send(new AdjustHp(cid, -6));
        await Send(new ToggleCondition(ann, Condition.Prone));
        await Send(new ToggleCondition(ann, Condition.Poisoned));
        await Send(new ToggleCondition(ann, Condition.Poisoned));
        await Send(new SetConditionRounds(ann, Condition.Prone, 2));
        await Send(new ToggleCondition(cid, Condition.Blinded));
        await Send(new SetConditionRounds(cid, Condition.Blinded, 1));
        await Send(new MoveFighter(bob, Up: true));
        await Send(new SetPlayerName(cid, "  A stranger  "));
        await Send(new SetConcentration(bob, "  Bless "));
        await Send(new SetConcentration(ann, "Hex"));
        await Send(new SetConcentration(ann, null));
        await Send(new SetHidden(cid, true));
        await Send(new SetHidden(bob, true));
        await Send(new SetHidden(bob, false));
        await Send(new SetShowAll(true));
        await Send(new RemoveFighter(dax));
        // Three fighters are left: three passes go round the table, the round rolls over and the timers tick.
        await Send(new NextTurn());
        await Send(new NextTurn());
        await Send(new NextTurn());

        var held = await fight.FightAsync();
        held.Round.Should().Be(2);
        Named(held, "Ann").Conditions.Should().Equal(new ConditionTimer(Condition.Prone, 1));
        Named(held, "Cid").Conditions.Should().BeEmpty("a condition that reached 0 rounds expired");
        held.Fighters.Should().NotContain(f => f.Id == dax);
        Named(held, "Bob").Concentration.Should().Be("Bless");
        Named(held, "Ann").Concentration.Should().BeNull();

        var last = "";
        try
        {
            await Wait.UntilAsync(async () => (last = await RowsDifferAsync(fight, held)).Length == 0, "the rows to match the fight");
        }
        catch (TimeoutException)
        {
        }
        last.Should().BeEmpty("every synced column of every fighter and the fight row holds what the fight holds");
    }
}