using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Campaigns.Stories;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Encounters.Treasure;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;

using Npgsql;

using NSubstitute.ExceptionExtensions;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

[Collection("postgres")]
public sealed class StoryRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly SessionWorld _w = new(pg);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => await _w.SeedUsersAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private StoryRepository Stories => StoryWorld.Repository(new TestDb(pg), pg, _w);

    private DateOnly Today => DateOnly.FromDateTime(_w.Now);

    private async Task<long> HeroAsync(long campaign, long user, string name, HeroStanding standing = HeroStanding.Active)
    {
        await using var db = pg.NewContext();
        var hero = new Hero(0, campaign, name, _w.Now) { UserId = user, Standing = standing };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        return hero.Id;
    }

    private static string Text(DateOnly day) =>
        $"""
        #session {day:yyyy-MM-dd} The mill
        #with Mira, Dain
        #history The old mill
        The miller was tied up.
        #note The miller lied
        He has the key.
        #roll Mira Perception 17
        """;

    /// <summary>What the page does: read, plan, save, all as <paramref name="user"/>.</summary>
    private Task<StorySaved> SaveAsync(
        long campaign, string text, long user = OwnerId, bool again = false, Func<StoryPlan, StoryPlan>? change = null,
        Func<Task>? between = null, DateOnly? today = null) =>
        _w.AsAsync(user, async () =>
        {
            var source = await Stories.ReadAsync(user, campaign, Ct);
            DateOnly? open = source?.Open is { } session ? DateOnly.FromDateTime(session.StartedAt) : null;
            var context = new StoryContext(today ?? Today, source?.Heroes ?? [], open)
            {
                // No hero counts as changed since the story: the page's part, tested there.
                Now = [.. (source?.Now ?? []).Select(h => h with { ChangedOn = DateOnly.MinValue })],
                Joined = source?.Joined ?? [],
                Names = source?.Names ?? ItemNames.None,
            };
            var plan = StoryPlanner.Plan(StoryParser.Parse(text), context, newSession: false);
            if (change is not null) plan = change(plan);
            if (between is not null) await between();
            return await Stories.SaveAsync(
                user, campaign, plan, StoryParser.Hash(text), source?.Open?.Id, again, Ct);
        });

    private async Task<(int Sessions, int History, int Notes, int Log, int Players, int Heroes, int Pastes)> CountsAsync()
    {
        await using var db = pg.NewContext();
        return (await db.CampaignSessions.CountAsync(Ct), await db.CampaignHistoryEntries.CountAsync(Ct),
            await db.Notes.CountAsync(Ct), await db.CampaignLogEntries.CountAsync(Ct),
            await db.CampaignSessionPlayers.CountAsync(Ct), await db.CampaignSessionHeroes.CountAsync(Ct),
            await db.CampaignStoryPastes.CountAsync(Ct));
    }

    private async Task<List<string>> JournalAsync(long campaign, long session, long user = OwnerId) =>
        (await _w.AsAsync(user, () => new SessionJournal(new TestDb(pg), pg.Gate).ReadAsync(user, campaign, session, Ct)))!
            .Select(i => $"{i.Kind}:{i.Title}:{i.Detail}:{i.FromStory}").ToList();

    private async Task<(long Campaign, long Mira, long Dain)> WorldAsync(bool archived = false)
    {
        var c = await _w.CampaignAsync(archived: archived);
        var mira = await HeroAsync(c, PlayerId, "Mira");
        var dain = await HeroAsync(c, OwnerId, "Dain", HeroStanding.Dead);
        return (c, mira, dain);
    }

    private async Task<(long Campaign, long Mira, long Thorn)> PartyAsync()
    {
        var c = await _w.CampaignAsync();
        return (c, await StoryWorld.HeroAsync(pg, c, PlayerId, "Mira"),
            await StoryWorld.HeroAsync(pg, c, OwnerId, "Thorn"));
    }

    private async Task<(HeroState State, CharacterSheet Sheet, int Versions)> ReadHeroAsync(long hero)
    {
        await using var db = pg.NewContext();
        var versions = await db.HeroSnapshots.Where(s => s.HeroId == hero).OrderBy(s => s.CreatedAt).ToListAsync(Ct);
        return (await db.HeroStates.SingleAsync(s => s.HeroId == hero, Ct), versions[^1].Sheet, versions.Count);
    }

    private const string Ambush =
        """
        #session 2026-04-24 The mill
        #history Before
        We came.
        #fight Ambush
        #fighters Mira, Goblin x2, Assassin (hidden)
        #round 1
        Goblin 1 hits Mira for 7, Mira hits Goblin 2 for 4, The trap misses Mira, Assassin misses Mira
        #end They ran
        #history After
        We left.
        """;

    [Fact]
    public async Task A_pasted_fight_is_an_ended_fight_in_the_storys_session_all_or_nothing()
    {
        var (c, mira, _) = await PartyAsync();

        var changed = await SaveAsync(c, Ambush, between: async () =>
        {
            await using var db = pg.NewContext();
            await db.HeroStates.Where(s => s.HeroId == mira)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.UpdatedAt, _w.Now.AddMinutes(1)), Ct);
        });
        await using (var db = pg.NewContext())
            (await db.Combats.CountAsync(Ct)).Should().Be(0);
        (await CountsAsync()).Sessions.Should().Be(0);
        _w.Live.Campaigns.Clear();

        var saved = await SaveAsync(c, Ambush);
        var told = _w.Live.Campaigns.Select(x => x.Part).ToList();
        var twice = await SaveAsync(c, Ambush);

        using var _ = new AssertionScope();
        (changed.Result, saved.Result, twice.Result).Should().Be((StorySave.Changed, StorySave.Saved, StorySave.SameText));
        await using var read = pg.NewContext();
        var fight = await read.Combats.SingleAsync(Ct);
        (fight.Name, fight.Status, fight.FromStory, fight.Round).Should().Be(("Ambush", CombatStatus.Ended, true, 1));
        fight.EndedAt.Should().NotBeNull();
        FightLineJson.Read(fight.LinesJson).Select(l => l.Kind).Should().Equal(
            FightLineKind.Hurt, FightLineKind.Hurt, FightLineKind.Missed, FightLineKind.Missed, FightLineKind.Text);
        (await read.Combatants.CountAsync(Ct)).Should().Be(0);
        (await ReadHeroAsync(mira)).State.CurrentHp.Should().Be(13);
        (await JournalAsync(c, saved.SessionId!.Value)).Should().HaveCount(3)
            .And.SatisfyRespectively(
                first => first.Should().StartWith("History:Before"),
                second => second.Should().StartWith("Fight:Ambush").And.EndWith(":True"),
                third => third.Should().StartWith("History:After"));
        told.Should().Contain([CampaignPart.Combat, CampaignPart.Log]);
        var entry = await read.CampaignLogEntries.SingleAsync(e => e.Kind == CampaignLogKind.Combat, Ct);
        // No number on a monster, nothing of the hidden one, and who is no fighter by the written name.
        JsonSerializer.Deserialize<CombatLogPayload>(entry.PayloadJson)!.RoundLog.Should().ContainSingle()
            .Which.Lines.Should().Equal(
                "Goblin 1 hits Mira for 7", "Mira hits Goblin 2", "The trap misses Mira", "They ran");
    }

    private const string Everything =
        """
        #session 2026-04-24 The mill
        #with Mira, Thorn
        #hp Mira -7
        #spent Mira slot 1
        #xp each 50
        #treasure Mira: 5 gp, Cloak of Protection
        #treasure party: 3 sp, Longsword x2
        #history The old mill
        The miller was tied up.
        """;

    [Fact]
    public async Task A_story_changes_heroes_stash_and_log_in_its_session_and_tells_each_part_once()
    {
        var (c, mira, thorn) = await PartyAsync();
        var open = (await _w.RunAsync(c)).Id;
        _w.Live.Campaigns.Clear();

        var saved = await SaveAsync(c, Everything, CoDmId);
        var told = _w.Live.Campaigns.Select(x => (x.Part, x.ItemId)).ToList();
        var twice = await SaveAsync(c, Everything, CoDmId);

        saved.Result.Should().Be(StorySave.Saved);
        var (state, sheet, versions) = await ReadHeroAsync(mira);
        var other = await ReadHeroAsync(thorn);
        await using var db = pg.NewContext();
        var stash = await db.CampaignStashes.SingleAsync(Ct);
        var stashed = await db.CampaignStashItems.SingleAsync(Ct);
        var log = await db.CampaignLogEntries.ToListAsync(Ct);
        using var scope = new AssertionScope();
        twice.Should().Be(new StorySaved(StorySave.SameText, null));
        (state.CurrentHp, state.UsedSlots[0], state.Coins.Gold).Should().Be((13, 1, 5));
        (sheet.ExperiencePoints, versions).Should().Be((150, 2), "one new version with experience and items");
        sheet.EquipmentNames.Should().Equal("Cloak of Protection");
        (other.Sheet.ExperiencePoints, other.State.CurrentHp).Should().Be((150, 20));
        (stash.Coins.Silver, stashed.Name, stashed.Quantity).Should().Be((3, "Longsword", 2));
        log.Should().OnlyContain(e => e.SessionId == saved.SessionId && e.UserId == CoDmId);
        (await JournalAsync(c, saved.SessionId!.Value)).Should().BeEquivalentTo(
        [
            "History:The old mill::False",
            "Experience:Experience:Mira +50 XP · Thorn +50 XP:True",
            "Reward:Reward:The mill · Mira 5 gp:True",
            "Gift:Item:Cloak of Protection for Mira from The mill:True",
            "Stash:Party stash:put in 3 sp, 2 × Longsword:True",
        ]);
        (await JournalAsync(c, open)).Should().BeEmpty("a past story adds nothing to the open session");
        told.Should().BeEquivalentTo(new (CampaignPart, long?)[]
        {
            (CampaignPart.Sessions, null), (CampaignPart.History, null), (CampaignPart.Attendance, null),
            (CampaignPart.Log, null), (CampaignPart.Stash, null), (CampaignPart.Party, mira), (CampaignPart.Party, thorn),
        });
    }

    [Fact]
    public async Task A_save_whose_commit_answer_was_lost_is_not_made_again()
    {
        var (c, _, _) = await PartyAsync();
        const string text = "#session 2026-04-24\n#history A\nb";
        await SaveAsync(c, text);
        _w.Live.Campaigns.Clear();
        var lost = StoryWorld.Repository(new LostCommitDb(pg), pg, _w);

        var saved = await _w.AsAsync(OwnerId, async () =>
        {
            var plan = StoryPlanner.Plan(StoryParser.Parse(text), new StoryContext(Today, [], null), false);
            return await lost.SaveAsync(OwnerId, c, plan, StoryParser.Hash(text), null, again: true, Ct);
        });

        await using var db = pg.NewContext();
        var newest = await db.CampaignSessions.MaxAsync(s => s.Id, Ct);
        using var scope = new AssertionScope();
        saved.Should().Be(new StorySaved(StorySave.Saved, newest));
        var counts = await CountsAsync();
        (counts.Sessions, counts.History).Should().Be((2, 2));
        _w.Live.Campaigns.Select(x => x.Part).Should().BeEquivalentTo([CampaignPart.Sessions, CampaignPart.History]);
    }

    [Fact]
    public async Task A_catalog_that_can_not_be_read_leaves_the_story_readable()
    {
        var (c, mira, _) = await PartyAsync();
        var catalog = Substitute.For<IEquipmentCatalog>();
        catalog.GetAsync(Arg.Any<DndVersion>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new HttpRequestException("the search is down"));
        var stories = StoryWorld.Repository(new TestDb(pg), pg, _w, catalog);

        var source = await _w.AsAsync(OwnerId, () => stories.ReadAsync(OwnerId, c, Ct));

        using var scope = new AssertionScope();
        source!.Heroes.Select(h => h.Id).Should().Contain(mira);
        source.Names.Catalog.Should().BeEmpty("no item is known without the catalog");
    }

    [Fact]
    public async Task A_secret_item_leaves_no_trace_for_others()
    {
        var (c, mira, _) = await PartyAsync();

        var saved = await SaveAsync(c, "#session 2026-04-24\n#treasure Mira: Cloak of Protection (secret)");

        var (_, sheet, _) = await ReadHeroAsync(mira);
        await using var db = pg.NewContext();
        var label = (await db.HeroSnapshots.Where(s => s.HeroId == mira).OrderByDescending(s => s.CreatedAt)
            .FirstAsync(Ct)).SessionLabel;
        var entry = await db.CampaignLogEntries.SingleAsync(Ct);
        using var scope = new AssertionScope();
        sheet.Equipment.Should().ContainSingle().Which.Secret.Should().BeTrue();
        label.Should().BeEmpty();
        (entry.Kind, entry.Hidden, entry.ForHeroId).Should().Be((CampaignLogKind.Gift, true, (long?)mira));
        (await JournalAsync(c, saved.SessionId!.Value, ViewerId)).Should().BeEmpty();
    }

    [Fact]
    public async Task A_hero_changed_or_in_a_fight_since_the_preview_saves_nothing()
    {
        var (c, mira, _) = await PartyAsync();
        const string text = "#session 2026-04-24\n#hp Mira -7\n#treasure party: 1 gp\n#history A\nb";

        var changed = await SaveAsync(c, text, between: async () =>
        {
            await using var db = pg.NewContext();
            await db.Database.ExecuteSqlAsync(
                $"""UPDATE "HeroStates" SET "UsedPactSlots" = 1, "UpdatedAt" = now() + interval '1 second' WHERE "HeroId" = {mira}""",
                Ct);
        });
        var fighting = await SaveAsync(c, text, between: async () =>
        {
            var fight = await _w.FightAsync(c, _w.Now);
            await using var db = pg.NewContext();
            db.Combatants.Add(new Combatant { CombatId = fight, HeroId = mira, Name = "Mira" });
            await db.SaveChangesAsync(Ct);
        });

        using var scope = new AssertionScope();
        changed.Should().Be(new StorySaved(StorySave.Changed, null));
        fighting.Should().Be(new StorySaved(StorySave.Changed, null));
        (await ReadHeroAsync(mira)).State.CurrentHp.Should().Be(20);
        (await CountsAsync()).Should().Be((0, 0, 0, 0, 0, 0, 0));
        await using var read = pg.NewContext();
        (await read.CampaignStashes.CountAsync(Ct)).Should().Be(0);
    }

    [Fact]
    public async Task A_save_that_is_refused_at_the_end_takes_the_changes_back()
    {
        var (c, mira, _) = await PartyAsync();

        var refused = await SaveAsync(c, Everything, change: p => p with { HeroIds = [.. p.HeroIds, long.MaxValue] });

        var (state, _, versions) = await ReadHeroAsync(mira);
        using var scope = new AssertionScope();
        refused.Should().Be(new StorySaved(StorySave.Changed, null));
        (state.CurrentHp, state.Coins.Gold, versions).Should().Be((20, 0, 1));
        (await CountsAsync()).Should().Be((0, 0, 0, 0, 0, 0, 0));
        await using var db = pg.NewContext();
        (await db.CampaignStashItems.CountAsync(Ct)).Should().Be(0);
        _w.Live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task A_story_makes_the_session_its_entries_and_who_was_there_and_tells_once()
    {
        var (c, mira, dain) = await WorldAsync();
        var open = (await _w.RunAsync(c)).Id;
        var before = await CountsAsync();
        _w.Live.Campaigns.Clear();

        var saved = await SaveAsync(c, Text(new DateOnly(2026, 4, 24)), CoDmId);

        saved.Result.Should().Be(StorySave.Saved);
        saved.SessionId.Should().NotBe(open);
        await using var db = pg.NewContext();
        var session = await db.CampaignSessions.SingleAsync(s => s.Id == saved.SessionId, Ct);
        var history = await db.CampaignHistoryEntries.SingleAsync(Ct);
        var note = await db.Notes.SingleAsync(Ct);
        var roll = await db.CampaignLogEntries.SingleAsync(Ct);
        using var scope = new AssertionScope();
        (session.Title, session.FromStory).Should().Be(("The mill", true));
        session.StartedAt.Should().Be(new DateTime(2026, 4, 24, 12, 0, 0, DateTimeKind.Utc));
        session.EndedAt.Should().BeAfter(roll.CreatedAt);
        history.SessionDate.Should().Be(new DateOnly(2026, 4, 24));
        (note.UserId, roll.UserId).Should().Be((CoDmId, CoDmId));
        (await JournalAsync(c, session.Id, CoDmId)).Should().Equal(
            "History:The old mill::False", "Note:The miller lied::False", "Roll:Perception:Mira's roll of 17:True");
        (await db.CampaignSessionHeroes.Where(h => h.SessionId == session.Id).Select(h => h.HeroId).ToListAsync(Ct))
            .Should().BeEquivalentTo([mira, dain]);
        (await db.CampaignSessionPlayers.CountAsync(p => p.SessionId == session.Id, Ct)).Should().Be(2);
        (await CountsAsync()).History.Should().Be(before.History + 1);
        (await JournalAsync(c, open)).Should().BeEmpty("a past story adds nothing to the open session");
        (await db.CampaignSessions.SingleAsync(s => s.Id == open, Ct)).EndedAt.Should().BeNull();
        _w.Live.Campaigns.Select(x => x.Part).Should().BeEquivalentTo(
        [
            CampaignPart.Sessions, CampaignPart.History, CampaignPart.Log, CampaignPart.Rolls, CampaignPart.Attendance,
            CampaignPart.Notes,
        ]);
        _w.Live.Own.Should().Equal((CoDmId, c, CampaignPart.Notes));
    }

    [Fact]
    public async Task Today_s_story_goes_into_today_s_open_session_and_leaves_who_joined()
    {
        var (c, _, _) = await WorldAsync();
        var open = (await _w.RunAsync(c)).Id;
        var before = await CountsAsync();
        _w.Clock.Advance(TimeSpan.FromMinutes(1));

        var saved = await SaveAsync(c, Text(Today));

        using var scope = new AssertionScope();
        saved.Should().Be(new StorySaved(StorySave.Saved, open));
        var after = await CountsAsync();
        after.Should().Be((before.Sessions, 1, 1, 1, before.Players, before.Heroes, 1));
        (await JournalAsync(c, open)).Should().HaveCount(3);
        await using var db = pg.NewContext();
        (await db.CampaignSessions.SingleAsync(s => s.Id == open, Ct)).FromStory.Should().BeFalse("it was played");
    }

    [Fact]
    public async Task A_story_of_today_without_an_open_session_starts_now_and_ends()
    {
        var (c, _, _) = await WorldAsync();

        var saved = await SaveAsync(c, Text(Today));

        await using var db = pg.NewContext();
        var session = await db.CampaignSessions.SingleAsync(s => s.Id == saved.SessionId, Ct);
        session.StartedAt.Should().Be(_w.Now);
        session.EndedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task Yesterday_s_story_keeps_its_day_when_the_server_is_still_on_it()
    {
        var (c, _, _) = await WorldAsync();

        var saved = await SaveAsync(c, Text(Today), today: Today.AddDays(1));

        await using var db = pg.NewContext();
        (await db.CampaignSessions.SingleAsync(s => s.Id == saved.SessionId, Ct)).StartedAt
            .Should().Be(Today.ToDateTime(new TimeOnly(12, 0), DateTimeKind.Utc));
    }

    [Fact]
    public async Task A_save_that_is_refused_at_the_end_leaves_nothing()
    {
        var (c, _, _) = await WorldAsync();
        var day = new DateOnly(2026, 4, 24);

        // Who was there is written last: a hero that is not of the campaign refuses it.
        var refused = await SaveAsync(c, Text(day), change: p => p with { HeroIds = [.. p.HeroIds, long.MaxValue] });
        // A row the database itself cannot take, after the others are written.
        var broken = () => SaveAsync(
            c, Text(day), change: p => p with { Entries = [.. p.Entries, p.Entries[1] with { Title = "a\0b" }] });

        using var scope = new AssertionScope();
        refused.Should().Be(new StorySaved(StorySave.Changed, null));
        await broken.Should().ThrowAsync<Exception>()
            .Where(e => e is PostgresException || e.InnerException is PostgresException);
        (await CountsAsync()).Should().Be((0, 0, 0, 0, 0, 0, 0));
        _w.Live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task The_same_text_is_saved_again_only_on_purpose()
    {
        var (c, _, _) = await WorldAsync();
        var text = Text(new DateOnly(2026, 4, 24));
        await SaveAsync(c, text);
        var once = await CountsAsync();
        _w.Live.Campaigns.Clear();

        var twice = await SaveAsync(c, "\n" + text.ReplaceLineEndings("\r\n") + "\n\n", CoDmId);
        var after = await CountsAsync();
        var told = _w.Live.Campaigns.Count;
        var onPurpose = await SaveAsync(c, text, again: true);

        using var scope = new AssertionScope();
        twice.Should().Be(new StorySaved(StorySave.SameText, null));
        after.Should().Be(once);
        told.Should().Be(0);
        onPurpose.Result.Should().Be(StorySave.Saved);
        (await CountsAsync()).Sessions.Should().Be(2);
    }

    [Fact]
    public async Task Only_the_dms_of_a_live_campaign_read_and_save()
    {
        var (c, _, _) = await WorldAsync();
        var archived = (await WorldAsync(archived: true)).Campaign;
        var text = Text(new DateOnly(2026, 4, 24));
        var plan = StoryPlanner.Plan(
            StoryParser.Parse("#session 2026-04-24\n#history A\nb"), new StoryContext(Today, [], null), false);

        using var scope = new AssertionScope();
        foreach (var (name, user, campaign) in new (string, long, long)[]
        {
            ("a player", PlayerId, c), ("a viewer", ViewerId, c), ("a stranger", StrangerId, c),
            ("an admin without a role", AdminId, c), ("an archived campaign", OwnerId, archived),
        })
        {
            (await _w.AsAsync(user, () => Stories.ReadAsync(user, campaign, Ct), admin: user == AdminId))
                .Should().BeNull(name);
            (await _w.AsAsync(
                    user, () => Stories.SaveAsync(user, campaign, plan, StoryParser.Hash(text), null, false, Ct),
                    admin: user == AdminId))
                .Should().Be(new StorySaved(StorySave.NotAllowed, null), name);
        }

        (await CountsAsync()).Should().Be((0, 0, 0, 0, 0, 0, 0));
    }

    [Fact]
    public async Task The_heroes_come_with_who_still_plays_and_an_ended_open_session_is_said()
    {
        var (c, mira, dain) = await WorldAsync();
        var watching = await HeroAsync(c, ViewerId, "Gwen");
        var open = (await _w.RunAsync(c)).Id;

        var source = await _w.AsAsync(OwnerId, () => Stories.ReadAsync(OwnerId, c, Ct));
        var saved = await SaveAsync(
            c, Text(Today), between: () => _w.AsAsync(OwnerId, () => _w.Sessions.EndAsync(c, open, 0, 0, Ct)));

        using var scope = new AssertionScope();
        source!.Heroes.Should().BeEquivalentTo(
        [
            new StoryHero(mira, PlayerId, "Mira", true), new StoryHero(dain, OwnerId, "Dain", true),
            new StoryHero(watching, ViewerId, "Gwen", false),
        ]);
        source.Open!.Id.Should().Be(open);
        saved.Should().Be(new StorySaved(StorySave.Changed, null));
        var counts = await CountsAsync();
        (counts.History, counts.Notes, counts.Log, counts.Pastes).Should().Be((0, 0, 0, 0));
    }
}