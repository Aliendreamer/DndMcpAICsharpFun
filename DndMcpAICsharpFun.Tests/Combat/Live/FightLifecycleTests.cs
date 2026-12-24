using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.Extensions.Logging;

namespace DndMcpAICsharpFun.Tests.Combat.Live;

/// <summary>How a fight's actors start, stop and hand over: idle, a start right after an end, an end that fails halfway.</summary>
[Collection("postgres")]
public sealed class FightLifecycleTests(PostgresFixture pg) : IAsyncLifetime
{
    private long _campaign;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _campaign = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static Fighter Named(FightState state, string name) => state.Fighters.Single(f => f.Name == name);

    private static bool Inserts(string text, string table) =>
        text.StartsWith("INSERT", StringComparison.OrdinalIgnoreCase) && text.Contains($"\"{table}\"");

    private static bool Updates(string text, string table) =>
        text.StartsWith("UPDATE", StringComparison.OrdinalIgnoreCase) && text.Contains($"\"{table}\"");

    [Fact]
    public async Task Idle_stop_keeps_every_change_and_answers_every_message()
    {
        // The tables never follow on their own; only the final sync of the idle stop can write the hit.
        var timings = new FightTimings(TimeSpan.FromHours(1), TimeSpan.FromMilliseconds(300), TimeSpan.FromMilliseconds(700), TimeSpan.FromSeconds(10));
        await using var fight = await FightHarness.StartAsync(pg, _campaign, timings);
        var combatId = (await fight.StartFightAsync()).State!.CombatId;
        var goblin = Named((await fight.AddFighterAsync("Goblin", 30)).State!, "Goblin");
        await fight.DoAsync(FightHarness.Dm, new AdjustHp(goblin.Id, -9));

        // The idle time passes, and the final sync is slow, so messages arrive while the old actors are stopping.
        var overlapsBefore = FightActorCensus.Overlaps;
        fight.Probe.SlowNext(t => Updates(t, "Combatants"));
        await fight.Probe.Entered.Task.WaitAsync(TimeSpan.FromSeconds(20), TestContext.Current.CancellationToken);
        var asked = Enumerable.Range(0, 12).Select(async i =>
        {
            await Task.Delay(i * 60, TestContext.Current.CancellationToken);
            return await fight.GetAsync();
        }).ToList();

        var replies = await Task.WhenAll(asked);

        replies.Should().OnlyContain(r => r.Refusal == FightRefusal.None);
        replies.Should().OnlyContain(r => r.State!.Fighters.Single().CurrentHp == 21);
        await Wait.UntilAsync(async () => (await fight.RowsAsync(combatId)).Single().CurrentHp == 21, "the idle stop to save the hit");
        FightActorCensus.Overlaps.Should().Be(overlapsBefore, "a fight never has two live actors");
        (await fight.DoAsync(FightHarness.Dm, new AdjustHp(goblin.Id, -1))).State!.Fighters.Single().CurrentHp.Should().Be(20);
    }

    // An actor that stops never runs what its handler still had to do. The save must finish or roll back all the same: a
    // transaction left open keeps its locks until the program ends.
    [Fact]
    public async Task Stopping_in_the_middle_of_a_save_leaves_no_transaction_open()
    {
        await using var fight = await FightHarness.StartAsync(pg, _campaign, FightHarness.Quick);
        await fight.StartFightAsync();
        var goblin = Named((await fight.AddFighterAsync("Goblin", 30)).State!, "Goblin");
        fight.Probe.SlowNext(t => Updates(t, "Combats")); // the fighter is written by then, the fight's own row is not
        await fight.DoAsync(FightHarness.Dm, new AdjustHp(goblin.Id, -9));
        await fight.Probe.Entered.Task.WaitAsync(TimeSpan.FromSeconds(20), TestContext.Current.CancellationToken);

        await fight.StopActorsAsync();

        await Wait.UntilAsync(async () => await fight.ExecuteScalarAsync(
            "SELECT count(*) FROM pg_stat_activity WHERE datname = current_database() AND usename = 'dnd_app' AND xact_start IS NOT NULL") == 0,
            "the interrupted save to close its transaction", TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task A_start_right_after_an_end_starts_the_new_fight()
    {
        await using var fight = await FightHarness.StartAsync(pg, _campaign, FightHarness.Quick);
        var previous = (await fight.StartFightAsync("First")).State!.CombatId;

        for (var round = 0; round < 8; round++)
        {
            var ended = await fight.AskAsync<FightEnded>(new EndFight(_campaign, FightHarness.Dm, new Dictionary<long, int>()));
            ended.Refusal.Should().Be(FightRefusal.None);

            // At once: the ended fight's actor may still be purging and stopping.
            var started = await fight.StartFightAsync($"Round {round}");
            started.Refusal.Should().Be(FightRefusal.None);
            started.State!.CombatId.Should().NotBe(previous);
            previous = started.State.CombatId;
            (await fight.FightAsync()).CombatId.Should().Be(previous);
        }
    }

    [Fact]
    public async Task An_end_whose_log_entry_fails_finishes_as_ended()
    {
        await using var fight = await FightHarness.StartAsync(pg, _campaign, FightHarness.Quick);
        var heroId = await fight.HeroAsync("Mira", 30, 30);
        var combatId = (await fight.StartFightAsync()).State!.CombatId;
        await fight.AskAsync<FightReply>(new AddParty(_campaign, FightHarness.Dm));
        var mira = Named(await fight.FightAsync(), "Mira");
        await fight.DoAsync(FightHarness.Dm, new AdjustHp(mira.Id, -11));

        fight.Probe.RefuseWhen = t => Inserts(t, "CampaignLogEntries");
        var ended = await fight.AskAsync<FightEnded>(new EndFight(_campaign, FightHarness.Dm, new Dictionary<long, int>()));

        ended.Refusal.Should().Be(FightRefusal.None);
        ended.NotSaved.Should().BeEmpty("the HP was saved before the log entry failed");
        (await fight.CombatRowAsync(combatId))!.Status.Should().Be(CombatStatus.Ended);
        (await pg.HeroStateAsync(heroId)).CurrentHp.Should().Be(19);
        fight.Logs.Items.Should().Contain(l => l.Level == LogLevel.Warning && l.Message.Contains(combatId.ToString()));
        (await fight.GetAsync()).Refusal.Should().Be(FightRefusal.NoFight);
        await Wait.UntilAsync(async () => await fight.CountAsync("journal", $"fight-{combatId}") == 0, "the journal to go");
    }

    [Fact]
    public async Task An_end_that_fails_before_it_ended_keeps_the_fight_and_can_be_retried()
    {
        await using var fight = await FightHarness.StartAsync(pg, _campaign, FightHarness.Quick);
        var heroId = await fight.HeroAsync("Mira", 30, 30);
        var combatId = (await fight.StartFightAsync()).State!.CombatId;
        await fight.AskAsync<FightReply>(new AddParty(_campaign, FightHarness.Dm));
        var mira = Named(await fight.FightAsync(), "Mira");
        await fight.DoAsync(FightHarness.Dm, new AdjustHp(mira.Id, -11));

        fight.Probe.RefuseWhen = t => t.Contains("app_save_fight_hp");
        var failing = async () => await fight.AskAsync<FightEnded>(new EndFight(_campaign, FightHarness.Dm, new Dictionary<long, int>()));
        await failing.Should().ThrowAsync<Exception>();

        (await fight.CombatRowAsync(combatId))!.Status.Should().Be(CombatStatus.Active);
        (await fight.FightAsync()).Fighters.Single().CurrentHp.Should().Be(19, "the fight goes on as it was");

        fight.Probe.RefuseWhen = null;
        var ended = await fight.AskAsync<FightEnded>(new EndFight(_campaign, FightHarness.Dm, new Dictionary<long, int>()));
        ended.Refusal.Should().Be(FightRefusal.None);
        ended.NotSaved.Should().BeEmpty();
        (await pg.HeroStateAsync(heroId)).CurrentHp.Should().Be(19);
    }

    [Fact]
    public async Task An_add_whose_journal_write_fails_is_brought_in_later()
    {
        await using var fight = await FightHarness.StartAsync(pg, _campaign, FightHarness.Quick);
        var combatId = (await fight.StartFightAsync()).State!.CombatId;
        await fight.AddFighterAsync("Goblin", 30);

        await fight.ExecuteAsync("ALTER TABLE akka.journal RENAME TO journal_away");
        try
        {
            var refused = async () => await fight.AddFighterAsync("Orc", 60);
            await refused.Should().ThrowAsync<Exception>();
            (await fight.RowsAsync(combatId)).Should().HaveCount(2, "the rows were stored before the journal refused");
        }
        finally
        {
            await fight.ExecuteAsync("ALTER TABLE akka.journal_away RENAME TO journal");
        }

        await Wait.UntilAsync(
            async () => (await fight.FightAsync()).Fighters.Any(f => f.Name == "Orc"), "the stored row to come into the fight");
        (await fight.FightAsync()).Fighters.Select(f => f.Name).Should().BeEquivalentTo("Goblin", "Orc");
    }

    [Fact]
    public async Task An_add_announces_once_and_a_read_after_it_sees_the_fighter()
    {
        await using var fight = await FightHarness.StartAsync(pg, _campaign);
        await fight.StartFightAsync();
        fight.Announcer.Clear();

        // What a page does: it reads when it is told. The read queues behind the add.
        Task<FightReply>? read = null;
        fight.Announcer.OnAnnounce = part =>
        {
            if (part == CampaignPart.Combat) read ??= Task.Run(() => fight.GetAsync());
        };
        var added = await fight.AddFighterAsync("Orc", 60);
        added.State!.Fighters.Should().ContainSingle(f => f.Name == "Orc");

        read.Should().NotBeNull("the add announced");
        (await read!).State!.Fighters.Should().ContainSingle(f => f.Name == "Orc");
        await fight.GetAsync(); // behind everything the add still had to do
        fight.Announcer.Items.Count(i => i.Part == CampaignPart.Combat).Should().Be(1);
    }

    [Fact]
    public async Task The_fight_methods_of_the_repository_refuse_to_run_without_a_session()
    {
        var repository = new CombatRepository(new TestDb(pg), TimeProvider.System, pg.Gate);

        var load = async () => await repository.LoadFightAsync(1, TestContext.Current.CancellationToken);
        var find = async () => await repository.FindActiveIdAsync(1, TestContext.Current.CancellationToken);
        var active = async () => await repository.ActiveIdsAsync([1], TestContext.Current.CancellationToken);

        await load.Should().ThrowAsync<InvalidOperationException>().WithMessage("*DbSessionContext*");
        await find.Should().ThrowAsync<InvalidOperationException>();
        await active.Should().ThrowAsync<InvalidOperationException>();
    }
}