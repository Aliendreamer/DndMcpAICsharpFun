using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Campaigns.Stories;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using Npgsql;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

[Collection("postgres")]
public sealed class StoryRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly SessionWorld _w = new(pg);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => await _w.SeedUsersAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private StoryRepository Stories => new(new TestDb(pg), _w.Clock, pg.Gate, _w.Sessions, _w.Live);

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
            var plan = StoryPlanner.Plan(
                StoryParser.Parse(text), new StoryContext(today ?? Today, source?.Heroes ?? [], open), newSession: false);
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
            c, Text(Today), between: () => _w.AsAsync(OwnerId, () => _w.Sessions.EndAsync(c, open, Ct)));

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