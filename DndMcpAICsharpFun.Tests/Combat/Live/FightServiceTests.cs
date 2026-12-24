using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Tests.Combat.Live;

/// <summary>The one door pages use: who may look at and change a running fight, and what a page gets back.</summary>
[Collection("postgres")]
public sealed class FightServiceTests(PostgresFixture pg) : IAsyncLifetime
{
    private static readonly MonsterRef Ogre = new("ogre", "Ogre", 2, 450, 0, 59);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private async Task<long> CampaignAsync(bool isPublic = false) =>
        await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic, archived: false);

    private static Fighter Named(FightState state, string name) => state.Fighters.Single(f => f.Name == name);

    private async Task ArchiveAsync(FightHarness fight, long campaign) =>
        await fight.ExecuteAsync($"UPDATE \"Campaigns\" SET \"ArchivedAt\" = now() WHERE \"Id\" = {campaign}");

    private static bool Inserts(string text, string table) =>
        text.StartsWith("INSERT", StringComparison.OrdinalIgnoreCase) && text.Contains($"\"{table}\"");

    [Theory]
    [MemberData(nameof(Coordinates))]
    public async Task Every_method_follows_the_role_and_the_archive(AccessViewer who, bool isPublic, bool archived)
    {
        var campaign = await CampaignAsync(isPublic);
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        await fight.StartFightAsync();
        if (archived) await ArchiveAsync(fight, campaign);

        var viewer = CampaignAccessWorld.ViewerOf(who, isPublic);
        var isDm = !archived && viewer.Role is CampaignRole.Owner or CampaignRole.CoDm;
        var canSee = !archived && (viewer.Role is not null || viewer.IsAdmin);
        var before = await fight.FightAsync();
        var service = fight.Service;
        var user = CampaignAccessWorld.UserOf(who);
        using var _ = fight.AsUser(user, who == AccessViewer.Admin);

        var dm = await service.GetForDmAsync(campaign, user);
        var player = await service.GetForPlayerAsync(campaign, user);
        var send = await service.SendAsync(campaign, user, new SetShowAll(true));
        var start = await service.StartAsync(campaign, user, "Second", DndVersion.Edition2014);
        var party = await service.AddPartyAsync(campaign, user);
        var encounter = await service.StartEncounterAsync(campaign, user, 1, DndVersion.Edition2014, rollHp: false, hidden: false);
        var fighter = await service.AddFighterAsync(campaign, user, "Gob", 10, isPlayer: false, null, hidden: false);
        var ended = await service.EndAsync(campaign, user, new Dictionary<long, int>(), defeated: false);

        (dm is not null).Should().Be(isDm, "only a live campaign's Owner and Co-DM get the DM view");
        (player is not null).Should().Be(canSee, "everyone who can see a live campaign gets the player view");
        var done = isDm ? FightRefusal.None : FightRefusal.NotAllowed;
        send.Should().Be(done);
        start.Should().Be(isDm ? FightRefusal.AlreadyRunning : FightRefusal.NotAllowed);
        party.Should().Be(done);
        encounter.Should().Be(isDm ? FightRefusal.AlreadyRunning : FightRefusal.NotAllowed);
        fighter.Should().Be(done);
        ended.Refusal.Should().Be(done);
        ended.NotSaved.Should().BeEmpty();

        var after = await fight.GetAsync();
        if (isDm)
            after.Refusal.Should().Be(FightRefusal.NoFight, "the fight was ended by the DM at the end of the run");
        else
        {
            after.Refusal.Should().Be(FightRefusal.None);
            after.State!.ShowAll.Should().Be(before.ShowAll, "a refused change reached no actor");
            after.State.Fighters.Should().HaveCount(before.Fighters.Count);
        }
    }

    [Fact]
    public async Task A_viewing_caller_cannot_change_a_fight()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        var started = await fight.StartFightAsync();
        var persistenceId = $"fight-{started.State!.CombatId}";
        var journal = await fight.CountAsync("journal", persistenceId);
        var before = await fight.FightAsync();
        var owner = CampaignAccessWorld.OwnerId;
        var service = fight.Service;

        using (pg.Session.RunAsUser(owner, readOnly: true))
        {
            (await service.SendAsync(campaign, owner, new SetShowAll(true))).Should().Be(FightRefusal.LookOnly);
            (await service.StartAsync(campaign, owner, "Second", DndVersion.Edition2014)).Should().Be(FightRefusal.LookOnly);
            (await service.AddPartyAsync(campaign, owner)).Should().Be(FightRefusal.LookOnly);
            (await service.StartEncounterAsync(campaign, owner, 1, DndVersion.Edition2014, rollHp: false, hidden: false)).Should().Be(FightRefusal.LookOnly);
            (await service.AddFighterAsync(campaign, owner, "Gob", 10, isPlayer: false, null, hidden: false)).Should().Be(FightRefusal.LookOnly);
            var ended = await service.EndAsync(campaign, owner, new Dictionary<long, int>(), defeated: false);
            ended.Refusal.Should().Be(FightRefusal.LookOnly);
            ended.NotSaved.Should().BeEmpty();
            (await service.GetForDmAsync(campaign, owner)).Should().NotBeNull("reading is unchanged");
        }

        (await fight.CountAsync("journal", persistenceId)).Should().Be(journal, "no event reached the journal");
        var after = await fight.FightAsync();
        after.ShowAll.Should().Be(before.ShowAll);
        after.Fighters.Should().HaveCount(before.Fighters.Count);
    }

    public static TheoryData<AccessViewer, bool, bool> Coordinates() => CampaignAccessWorld.Coordinates();

    [Fact]
    public async Task The_player_view_hides_secrets_for_a_co_dm_too()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        await fight.StartFightAsync();
        await fight.AddFighterAsync("Real Dragon", 200, playerName: "A shape in the dark");
        await fight.AddFighterAsync("Secret Cultist", 9, hidden: true);
        using var _ = fight.AsUser(CampaignAccessWorld.CoDmId);

        var view = await fight.Service.GetForPlayerAsync(campaign, CampaignAccessWorld.CoDmId);

        view!.Fighters.Select(f => f.Name).Should().Equal("A shape in the dark");
        view.Fighters.Single().CurrentHp.Should().BeNull("a monster shows no numbers while show-everything is off");
    }

    [Fact]
    public async Task The_dm_view_is_a_fresh_copy_of_everything_the_fight_holds()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        var started = await fight.StartFightAsync("Ambush");
        var dragon = Named((await fight.AddFighterAsync("Real Dragon", 200, playerName: "A shape")).State!, "Real Dragon");
        var cultist = Named((await fight.AddFighterAsync("Cultist", 9, hidden: true)).State!, "Cultist");
        await fight.DoAsync(FightHarness.Dm, new SetInitiative(dragon.Id, 15));
        await fight.DoAsync(FightHarness.Dm, new SetInitiative(cultist.Id, 5));
        await fight.DoAsync(FightHarness.Dm, new SetShowAll(true));
        await fight.DoAsync(FightHarness.Dm, new NextTurn());
        var state = await fight.FightAsync();
        using var _ = fight.AsUser(CampaignAccessWorld.OwnerId);

        var dm = await fight.Service.GetForDmAsync(campaign, CampaignAccessWorld.OwnerId);

        dm!.Combat.Id.Should().Be(started.State!.CombatId);
        dm.Combat.CampaignId.Should().Be(campaign);
        dm.Combat.Name.Should().Be("Ambush");
        dm.Combat.Edition.Should().Be(DndVersion.Edition2014);
        dm.Combat.Status.Should().Be(CombatStatus.Active);
        dm.Combat.Round.Should().Be(state.Round);
        dm.Combat.CurrentTurnCombatantId.Should().Be(state.CurrentTurnId);
        dm.Combat.FirstTurnPassed.Should().BeTrue();
        dm.Combat.ShowAllToPlayers.Should().BeTrue();
        dm.Combatants.Should().HaveCount(2);
        var shown = dm.Combatants.Single(c => c.Id == dragon.Id);
        shown.Name.Should().Be("Real Dragon");
        shown.PlayerName.Should().Be("A shape");
        shown.InitiativeRoll.Should().Be(15);
        shown.MaxHp.Should().Be(200);
        shown.CurrentHp.Should().Be(200);
        shown.CombatId.Should().Be(started.State.CombatId);
        dm.Combatants.Single(c => c.Id == cultist.Id).Hidden.Should().BeTrue();

        // A page that changes its copy changes nothing of the fight.
        shown.CurrentHp = 1;
        dm.Combat.Round = 99;
        (await fight.FightAsync()).Fighters.Single(f => f.Id == dragon.Id).CurrentHp.Should().Be(200);
        var again = await fight.Service.GetForDmAsync(campaign, CampaignAccessWorld.OwnerId);
        again!.Combatants.Single(c => c.Id == dragon.Id).Should().NotBeSameAs(shown);
        again.Combat.Round.Should().Be(state.Round);
    }

    [Fact]
    public async Task No_running_fight_is_null_for_both_views()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        using var _ = fight.AsUser(CampaignAccessWorld.OwnerId);

        (await fight.Service.GetForDmAsync(campaign, CampaignAccessWorld.OwnerId)).Should().BeNull();
        (await fight.Service.GetForPlayerAsync(campaign, CampaignAccessWorld.OwnerId)).Should().BeNull();
    }

    [Fact]
    public async Task Asking_for_another_user_is_nothing_and_changes_nothing()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        await fight.StartFightAsync();
        using var _ = fight.AsUser(CampaignAccessWorld.PlayerId);

        (await fight.Service.GetForDmAsync(campaign, CampaignAccessWorld.OwnerId)).Should().BeNull();
        (await fight.Service.SendAsync(campaign, CampaignAccessWorld.OwnerId, new SetShowAll(true))).Should().Be(FightRefusal.NotAllowed);
        (await fight.FightAsync()).ShowAll.Should().BeFalse();
    }

    [Fact]
    public async Task Concentration_goes_through_the_service_with_the_role_checked_each_call()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        await fight.HeroAsync("Mira", 30, 30);
        await fight.StartFightAsync();
        await fight.AskAsync<FightReply>(new AddParty(campaign, FightHarness.Dm));
        await fight.AskAsync<FightReply>(new AddFighter(campaign, FightHarness.Dm, "Orc", 15, false, null, false));
        var state = await fight.FightAsync();
        long mira = Named(state, "Mira").Id, orc = Named(state, "Orc").Id;

        using (fight.AsUser(CampaignAccessWorld.OwnerId))
        {
            (await fight.Service.SetConcentrationAsync(campaign, CampaignAccessWorld.OwnerId, orc, "Hex")).Should().Be(FightRefusal.None);
            (await fight.Service.SetConcentrationAsync(campaign, CampaignAccessWorld.OwnerId, mira, new string('x', 101))).Should().Be(FightRefusal.Invalid);
        }
        using var _ = fight.AsUser(CampaignAccessWorld.PlayerId);

        (await fight.Service.SetConcentrationAsync(campaign, CampaignAccessWorld.PlayerId, mira, "Bless")).Should().Be(FightRefusal.None);
        (await fight.Service.SetConcentrationAsync(campaign, CampaignAccessWorld.PlayerId, orc, "Hex")).Should().Be(FightRefusal.NotAllowed);
        (await fight.Service.SetConcentrationAsync(campaign, CampaignAccessWorld.ViewerId, mira, "Hex")).Should().Be(FightRefusal.NotAllowed);

        var held = await fight.FightAsync();
        Named(held, "Mira").Concentration.Should().Be("Bless");
        Named(held, "Orc").Concentration.Should().Be("Hex");
        var view = (await fight.Service.GetForPlayerAsync(campaign, CampaignAccessWorld.PlayerId))!;
        view.Fighters.Single(f => f.Id == mira).Concentration.Should().Be("Bless");
        view.Fighters.Single(f => f.Id == orc).Concentration.Should().BeNull();
    }

    // The hero page and the hero cards show the fight's hit points; the hero's own row follows only at the end.
    [Fact]
    public async Task Heroes_hit_points_come_from_the_fight_and_a_hidden_hero_only_to_the_DM()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        var miraHero = await fight.HeroAsync("Mira", 30, 30);
        var tobHero = await fight.HeroAsync("Tob", 20, 20);
        await fight.StartFightAsync();
        await fight.AskAsync<FightReply>(new AddParty(campaign, FightHarness.Dm));
        await fight.AskAsync<FightReply>(new AddFighter(campaign, FightHarness.Dm, "Orc", 15, false, null, false));
        var state = await fight.FightAsync();
        await fight.DoAsync(FightHarness.Dm, new AdjustHp(Named(state, "Mira").Id, -12));
        await fight.DoAsync(FightHarness.Dm, new SetHidden(Named(state, "Tob").Id, true));

        using (fight.AsUser(CampaignAccessWorld.OwnerId))
        {
            (await fight.Service.HeroHpAsync(campaign, CampaignAccessWorld.OwnerId)).Should().BeEquivalentTo(
                new Dictionary<long, FightHp> { [miraHero] = new(18, 30), [tobHero] = new(20, 20) });
        }
        using (fight.AsUser(CampaignAccessWorld.PlayerId))
        {
            (await fight.Service.HeroHpAsync(campaign, CampaignAccessWorld.PlayerId)).Should().BeEquivalentTo(
                new Dictionary<long, FightHp> { [miraHero] = new(18, 30) });
        }
        using (fight.AsUser(CampaignAccessWorld.StrangerId))
        {
            (await fight.Service.HeroHpAsync(campaign, CampaignAccessWorld.StrangerId)).Should().BeEmpty();
        }
    }

    [Fact]
    public async Task Without_a_fight_no_hero_has_fight_hit_points()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        await fight.HeroAsync("Mira", 30, 30);
        using var _ = fight.AsUser(CampaignAccessWorld.OwnerId);

        (await fight.Service.HeroHpAsync(campaign, CampaignAccessWorld.OwnerId)).Should().BeEmpty();
    }

    [Fact]
    public async Task A_player_made_viewer_is_refused_at_once()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        await fight.HeroAsync("Mira", 30, 30);
        await fight.StartFightAsync();
        await fight.AskAsync<FightReply>(new AddParty(campaign, FightHarness.Dm));
        var mira = Named(await fight.FightAsync(), "Mira");
        using var _ = fight.AsUser(CampaignAccessWorld.PlayerId);

        (await fight.Service.SendAsync(campaign, CampaignAccessWorld.PlayerId, new SetInitiative(mira.Id, 12))).Should().Be(FightRefusal.None);
        await using (var db = pg.NewContext())
        {
            var member = await db.CampaignMembers.SingleAsync(
                m => m.CampaignId == campaign && m.UserId == CampaignAccessWorld.PlayerId, TestContext.Current.CancellationToken);
            member.Role = CampaignRole.Viewer;
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        (await fight.Service.SendAsync(campaign, CampaignAccessWorld.PlayerId, new SetInitiative(mira.Id, 20))).Should().Be(FightRefusal.NotAllowed);
        (await fight.Service.SendAsync(campaign, CampaignAccessWorld.PlayerId, new AdjustHp(mira.Id, -5))).Should().Be(FightRefusal.NotAllowed);
        Named(await fight.FightAsync(), "Mira").InitiativeRoll.Should().Be(12);
        Named(await fight.FightAsync(), "Mira").CurrentHp.Should().Be(30);
        (await fight.Service.GetForPlayerAsync(campaign, CampaignAccessWorld.PlayerId))!.Fighters.Single().CanSetInitiative
            .Should().BeFalse();
    }

    [Fact]
    public async Task A_player_cannot_start_add_or_end()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        using var _ = fight.AsUser(CampaignAccessWorld.PlayerId);
        var user = CampaignAccessWorld.PlayerId;

        (await fight.Service.StartAsync(campaign, user, "Mine", DndVersion.Edition2014)).Should().Be(FightRefusal.NotAllowed);
        (await fight.GetAsync()).Refusal.Should().Be(FightRefusal.NoFight);
    }

    [Fact]
    public async Task The_dm_starts_and_ends_through_the_door()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        var owner = CampaignAccessWorld.OwnerId;
        using var _ = fight.AsUser(owner);
        var service = fight.Service;

        (await service.StartAsync(campaign, owner, "Door", DndVersion.Edition2024)).Should().Be(FightRefusal.None);
        (await service.StartAsync(campaign, owner, "Again", DndVersion.Edition2024)).Should().Be(FightRefusal.AlreadyRunning);
        (await service.AddFighterAsync(campaign, owner, "Gob", 7, false, null, false)).Should().Be(FightRefusal.None);
        (await service.AddFighterAsync(campaign, owner, "Ogre", 59, false, null, true)).Should().Be(FightRefusal.None);
        var dm = await service.GetForDmAsync(campaign, owner);
        dm!.Combat.Edition.Should().Be(DndVersion.Edition2024);
        dm.Combatants.Select(c => c.Name).Should().BeEquivalentTo("Gob", "Ogre");
        dm.Combatants.Single(c => c.Name == "Ogre").Hidden.Should().BeTrue();

        var ended = await service.EndAsync(campaign, owner, new Dictionary<long, int>(), defeated: false);

        ended.Refusal.Should().Be(FightRefusal.None);
        (await service.GetForDmAsync(campaign, owner)).Should().BeNull();
    }

    [Fact]
    public async Task No_answer_in_five_seconds_throws_TimeoutException()
    {
        var campaign = await CampaignAsync();
        var timings = FightHarness.Quick with { RequestTimeout = TimeSpan.FromMilliseconds(300) };
        await using var fight = await FightHarness.StartAsync(pg, campaign, timings);
        var owner = CampaignAccessWorld.OwnerId;
        using var _ = fight.AsUser(owner);
        fight.Probe.SlowTime = TimeSpan.FromSeconds(3);
        fight.Probe.SlowNext(t => Inserts(t, "Combats"));

        var act = async () => await fight.Service.StartAsync(campaign, owner, "Slow", DndVersion.Edition2014);

        await act.Should().ThrowAsync<TimeoutException>();
    }

    [Fact]
    public async Task Changes_reported_as_timed_out_are_not_applied_later()
    {
        var campaign = await CampaignAsync();
        var timings = FightHarness.Quick with { RequestTimeout = TimeSpan.FromMilliseconds(300) };
        await using var fight = await FightHarness.StartAsync(pg, campaign, timings);
        var owner = CampaignAccessWorld.OwnerId;
        using var _ = fight.AsUser(owner);
        var service = fight.Service;
        await service.StartAsync(campaign, owner, "Ambush", DndVersion.Edition2014);
        await service.AddFighterAsync(campaign, owner, "Ogre", 100, false, null, false);
        var ogre = (await service.GetForDmAsync(campaign, owner))!.Combatants.Single();

        // The first hit lands; the table sync after it is slow and holds the fight's mailbox.
        fight.Probe.SlowTime = TimeSpan.FromSeconds(2);
        fight.Probe.SlowNext(t => t.StartsWith("UPDATE", StringComparison.OrdinalIgnoreCase) && t.Contains("\"Combatants\""));
        (await service.SendAsync(campaign, owner, new AdjustHp(ogre.Id, -10))).Should().Be(FightRefusal.None);
        await fight.Probe.Entered.Task.WaitAsync(TimeSpan.FromSeconds(20), TestContext.Current.CancellationToken);

        for (var i = 0; i < 3; i++)
        {
            var hit = async () => await service.SendAsync(campaign, owner, new AdjustHp(ogre.Id, -10));
            await hit.Should().ThrowAsync<TimeoutException>();
        }

        await Task.Delay(TimeSpan.FromSeconds(2.5), TestContext.Current.CancellationToken);
        var now = (await service.GetForDmAsync(campaign, owner))!.Combatants.Single();
        now.CurrentHp.Should().Be(90, "the three hits that were reported as failed were never applied");
    }

    [Fact]
    public async Task A_failed_ask_throws_a_fixed_message_with_the_original_inside()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign, FightHarness.Quick);
        var owner = CampaignAccessWorld.OwnerId;
        using var _ = fight.AsUser(owner);
        // Looking for the running fight fails inside the table actor, which answers with a failure.
        fight.Probe.RefuseWhen = t => t.StartsWith("SELECT", StringComparison.OrdinalIgnoreCase) && t.Contains("\"Combats\"");

        var act = async () => await fight.Service.GetForDmAsync(campaign, owner);

        var thrown = (await act.Should().ThrowAsync<Exception>()).Which;
        thrown.Should().NotBeOfType<TimeoutException>();
        thrown.Message.Should().NotContain("refused").And.NotContain("Combats");
        thrown.InnerException.Should().NotBeNull();
        thrown.InnerException!.Message.Should().Contain("refused");
    }

    private static int CombatAnnouncements(FightHarness fight) => fight.Announcer.Items.Count(i => i.Part == CampaignPart.Combat);

    [Fact]
    public async Task Every_change_the_tracker_makes_announces_Combat_once()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        var owner = CampaignAccessWorld.OwnerId;
        using var _ = fight.AsUser(owner);
        var service = fight.Service;
        (await service.StartAsync(campaign, owner, "Ambush", DndVersion.Edition2014)).Should().Be(FightRefusal.None);
        await service.AddFighterAsync(campaign, owner, "Imp", 10, false, null, false);
        await service.AddFighterAsync(campaign, owner, "Bat", 10, false, null, false);
        var held = (await service.GetForDmAsync(campaign, owner))!;
        long imp = held.Combatants.Single(c => c.Name == "Imp").Id, bat = held.Combatants.Single(c => c.Name == "Bat").Id;

        // Only fighters with the same roll can swap places.
        await service.SendAsync(campaign, owner, new SetInitiative(imp, 10));
        await service.SendAsync(campaign, owner, new SetInitiative(bat, 10));
        await service.GetForDmAsync(campaign, owner);

        async Task ExpectOneAsync(string step, Func<Task<FightRefusal>> change)
        {
            fight.Announcer.Clear();
            (await change()).Should().Be(FightRefusal.None, step);
            await Wait.UntilAsync(() => Task.FromResult(CombatAnnouncements(fight) >= 1), $"the announcement of {step}");
            await service.GetForDmAsync(campaign, owner); // behind everything the change still had to do
            CombatAnnouncements(fight).Should().Be(1, $"{step} announces once");
        }

        Task<FightRefusal> Send(FightCommand command) => service.SendAsync(campaign, owner, command);

        await ExpectOneAsync("swapping tied fighters", () => Send(new MoveFighter(bat, Up: true)));
        await ExpectOneAsync("setting initiative", () => Send(new SetInitiative(imp, 12)));
        await ExpectOneAsync("changing a condition", () => Send(new ToggleCondition(imp, Condition.Prone)));
        await ExpectOneAsync("changing condition rounds", () => Send(new SetConditionRounds(imp, Condition.Prone, 3)));
        await ExpectOneAsync("changing HP", () => Send(new AdjustHp(imp, -1)));
        await ExpectOneAsync("changing max HP", () => Send(new SetMaxHp(imp, 20)));
        await ExpectOneAsync("advancing the turn", () => Send(new NextTurn()));
        await ExpectOneAsync("naming a fighter for players", () => Send(new SetPlayerName(imp, "Shadow")));
        await ExpectOneAsync("hiding a fighter", () => Send(new SetHidden(imp, true)));
        await ExpectOneAsync("showing players everything", () => Send(new SetShowAll(true)));
        await ExpectOneAsync("removing a fighter", () => Send(new RemoveFighter(bat)));
        await ExpectOneAsync("adding someone else", () => service.AddFighterAsync(campaign, owner, "Rat", 3, false, null, false));
    }

    [Fact]
    public async Task Refused_or_pointless_changes_announce_nothing()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        await fight.StartFightAsync();
        var imp = Named((await fight.AddFighterAsync("Imp", 10)).State!, "Imp").Id;
        fight.Announcer.Clear();

        foreach (var user in new[] { CampaignAccessWorld.ViewerId, CampaignAccessWorld.StrangerId, CampaignAccessWorld.PlayerId })
        {
            using var _ = fight.AsUser(user);
            (await fight.Service.SendAsync(campaign, user, new SetHidden(imp, true))).Should().Be(FightRefusal.NotAllowed);
            (await fight.Service.SendAsync(campaign, user, new SetMaxHp(imp, 1))).Should().Be(FightRefusal.NotAllowed);
            (await fight.Service.AddFighterAsync(campaign, user, "Gob", 1, false, null, false)).Should().Be(FightRefusal.NotAllowed);
        }
        var owner = CampaignAccessWorld.OwnerId;
        using (fight.AsUser(owner))
            (await fight.Service.SendAsync(campaign, owner, new AdjustHp(imp + 99, -1))).Should().Be(FightRefusal.Invalid);

        await fight.GetAsync();
        CombatAnnouncements(fight).Should().Be(0);
        var state = await fight.FightAsync();
        state.Fighters.Single().Hidden.Should().BeFalse();
        state.Fighters.Single().MaxHp.Should().Be(10);
    }

    [Fact]
    public async Task Changes_after_the_fight_ended_change_nothing()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        var owner = CampaignAccessWorld.OwnerId;
        using var _ = fight.AsUser(owner);
        var service = fight.Service;
        var combatId = (await fight.StartFightAsync()).State!.CombatId;
        var imp = Named((await fight.AddFighterAsync("Imp", 20)).State!, "Imp").Id;
        (await service.EndAsync(campaign, owner, new Dictionary<long, int>(), defeated: false)).Refusal.Should().Be(FightRefusal.None);

        (await service.SendAsync(campaign, owner, new AdjustHp(imp, -5))).Should().Be(FightRefusal.NoFight);
        (await service.SendAsync(campaign, owner, new SetMaxHp(imp, 3))).Should().Be(FightRefusal.NoFight);
        (await service.SendAsync(campaign, owner, new RemoveFighter(imp))).Should().Be(FightRefusal.NoFight);
        (await service.AddFighterAsync(campaign, owner, "Gob", 1, false, null, false)).Should().Be(FightRefusal.NoFight);

        var rows = await fight.RowsAsync(combatId);
        rows.Should().ContainSingle(c => c.Name == "Imp" && c.CurrentHp == 20 && c.MaxHp == 20);
    }
}