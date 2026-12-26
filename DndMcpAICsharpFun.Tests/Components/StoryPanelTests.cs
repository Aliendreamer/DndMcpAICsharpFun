using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Campaigns.Stories;
using DndMcpAICsharpFun.Features.Campaigns.Stories.Tagging;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>"+ From a story" on the Sessions tab, over the real repositories and row-level security.</summary>
[Collection("postgres")]
public sealed class StoryPanelTests(PostgresFixture pg) : IAsyncLifetime
{
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(10);
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private readonly BunitContext _ctx = new();
    private readonly SessionWorld _w = new(pg);
    private readonly SessionsTab.Kept _kept = new();
    private GatedDbFactory _db = null!;

    public async ValueTask InitializeAsync()
    {
        await _w.SeedUsersAsync();
        _db = new GatedDbFactory(new TestDb(pg));
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        var sessions = new SessionRepository(_db, _w.Clock, pg.Gate, _w.Live);
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(sessions);
        _ctx.Services.AddSingleton(new SessionJournal(_db, pg.Gate));
        var stories = StoryWorld.Repository(_db, pg, _w);
        _ctx.Services.AddSingleton(stories);
        _ctx.Services.AddSingleton(new StoryTaggingService(
            stories, new ChatRateLimiter(10, _w.Clock), new FakeChatClient(),
            NullLogger<StoryTaggingService>.Instance));
        _ctx.Services.AddSingleton<TimeProvider>(_w.Clock);
    }

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    private IRenderedComponent<SessionsTab> Render(long campaign, long user = OwnerId, bool canWrite = true)
    {
        var cut = _ctx.Render<SessionsTab>(p => p
            .Add(c => c.CampaignId, campaign)
            .Add(c => c.UserId, user)
            .Add(c => c.CanWrite, canWrite)
            .Add(c => c.State, _kept));
        cut.WaitForAssertion(
            () => (cut.FindAll(".session-card").Count > 0 || cut.Markup.Contains(SessionText.Empty)).Should().BeTrue(), Wait);
        return cut;
    }

    private string Story(string rest = "#history The old mill\nThe miller was tied up.") =>
        $"#session {DateOnly.FromDateTime(_w.Now):yyyy-MM-dd} The mill\n{rest}";

    private static AngleSharp.Dom.IElement? Button(IRenderedComponent<SessionsTab> cut, string text) =>
        cut.FindAll("button").FirstOrDefault(b => b.TextContent.Trim() == text);

    private static Task PressAsync(IRenderedComponent<SessionsTab> cut, string text) =>
        cut.InvokeAsync(() => Button(cut, text)!.Click());

    private static Task TypeAsync(IRenderedComponent<SessionsTab> cut, string text) =>
        cut.InvokeAsync(() => cut.Find(".story-panel textarea").Input(text));

    private static string Box(IRenderedComponent<SessionsTab> cut) =>
        cut.Find(".story-panel textarea").GetAttribute("value") ?? "";

    private async Task ReadAsync(IRenderedComponent<SessionsTab> cut, string text)
    {
        if (cut.FindAll(".story-panel").Count == 0) await PressAsync(cut, SessionText.FromStoryAction);
        await TypeAsync(cut, text);
        await PressAsync(cut, SessionText.ReadStory);
        cut.WaitForAssertion(() => cut.Find(".story-line"), Wait);
    }

    private async Task<(int Sessions, int History)> CountsAsync()
    {
        await using var db = pg.NewContext();
        return (await db.CampaignSessions.CountAsync(Ct), await db.CampaignHistoryEntries.CountAsync(Ct));
    }

    [Fact]
    public async Task Only_a_writer_can_open_the_panel_and_losing_the_role_closes_it()
    {
        var c = await _w.CampaignAsync();
        using (pg.Session.RunAsUser(ViewerId))
        {
            var viewer = Render(c, ViewerId, canWrite: false);
            Button(viewer, SessionText.FromStoryAction).Should().BeNull();
        }

        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c);
        await PressAsync(cut, SessionText.FromStoryAction);
        await TypeAsync(cut, "pasted");

        cut.Render(p => p.Add(x => x.CanWrite, false));

        cut.FindAll(".story-panel").Should().BeEmpty();
        Button(cut, SessionText.FromStoryAction).Should().BeNull();
        _kept.Story.Should().Be("pasted");
    }

    [Fact]
    public async Task A_line_that_asks_or_an_edited_text_leaves_nothing_to_save_and_text_is_never_markup()
    {
        var c = await _w.CampaignAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c);

        await ReadAsync(cut, Story("#with <b>Nobody</b>\n#note <i>a</i>\n<script>x</script>"));

        cut.FindAll(".story-line").Should().HaveCount(3);
        cut.Find(".story-lines").TextContent.Should().Contain("<b>Nobody</b>").And.Contain("<script>x</script>");
        cut.FindAll(".story-lines b, .story-lines i, .story-lines script").Should().BeEmpty();
        Button(cut, SessionText.SaveStory).Should().BeNull();

        await ReadAsync(cut, Story());
        Button(cut, SessionText.SaveStory).Should().NotBeNull();
        await TypeAsync(cut, Story("#history Changed"));
        cut.FindAll(".story-line").Should().BeEmpty("the preview is of another text");
        Button(cut, SessionText.SaveStory).Should().BeNull();

        // Tag words don't count in the planner, so a paste the box cut off could look short enough there.
        await TypeAsync(cut, Story().PadRight(StoryPlanner.TextMax + 1));
        await PressAsync(cut, SessionText.ReadStory);
        cut.WaitForAssertion(() => cut.Find(".story-panel .error").TextContent.Should().Be(StoryPlanner.TooLong), Wait);
        Button(cut, SessionText.SaveStory).Should().BeNull();
    }

    /// <summary>Mira at 20 hit points, last changed long before the story's day.</summary>
    private async Task<long> MiraAsync(long campaign)
    {
        var mira = await StoryWorld.HeroAsync(pg, campaign, PlayerId, "Mira");
        await ChangeAsync(mira, 20, new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc));
        return mira;
    }

    private async Task ChangeAsync(long hero, int hp, DateTime at)
    {
        await using var db = pg.NewContext();
        await db.Database.ExecuteSqlAsync(
            $"""UPDATE "HeroStates" SET "CurrentHp" = {hp}, "UpdatedAt" = {at} WHERE "HeroId" = {hero}""", Ct);
    }

    private async Task<(int Hp, int Slots, int Xp)> HeroAsync(long hero)
    {
        await using var db = pg.NewContext();
        var state = await db.HeroStates.SingleAsync(s => s.HeroId == hero, Ct);
        var newest = await db.HeroSnapshots.Where(s => s.HeroId == hero).OrderByDescending(s => s.CreatedAt).FirstAsync(Ct);
        return (state.CurrentHp, state.UsedSlots[0], newest.Sheet.ExperiencePoints);
    }

    private static IReadOnlyList<bool> Ticks(IRenderedComponent<SessionsTab> cut) =>
        [.. cut.FindAll(".story-change input").Select(i => i.HasAttribute("checked"))];

    private static void Untick(IRenderedComponent<SessionsTab> cut, int change) =>
        cut.Do(() => cut.FindAll(".story-change input")[change].Change(false));

    [Fact]
    public async Task A_fights_preview_keeps_what_is_dm_only_apart_from_what_everyone_reads()
    {
        var c = await _w.CampaignAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c);

        await ReadAsync(cut, Story(
            "#fight Goblins\n#fighters Goblin x2, Assassin (hidden)\n#round 1\nGoblin 1 hits Goblin 2 for 7\n"
            + "Assassin misses Goblin 1\nThe ogre has 12 hit points left"));

        var everyone = cut.Find(".story-fight-everyone").TextContent;
        everyone.Should().Contain("Goblins").And.Contain("Goblin 1 hits Goblin 2")
            .And.NotContain("Assassin").And.NotContain("ogre").And.NotContain("for 7");
        var dm = cut.Find(".story-fight-dm").TextContent;
        dm.Should().Contain("DM only").And.Contain("Assassin misses Goblin 1").And.Contain("12 hit points");
    }

    [Fact]
    public async Task An_unticked_change_is_shown_but_not_saved()
    {
        var c = await _w.CampaignAsync();
        var mira = await MiraAsync(c);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c);
        await ReadAsync(cut, Story("#hp Mira -7\n#xp Mira 50"));
        cut.FindAll(".story-change label")[0].TextContent.Should().Contain("Mira")
            .And.Contain("20 of 30 HP").And.Contain("13 of 30 HP");
        Ticks(cut).Should().Equal(true, true);

        Untick(cut, 0);
        Ticks(cut).Should().Equal(false, true);
        await PressAsync(cut, SessionText.SaveStory);

        cut.WaitForAssertion(() => cut.FindAll(".story-panel").Should().BeEmpty(), Wait);
        (await HeroAsync(mira)).Should().Be((20, 0, 150));
    }

    [Fact]
    public async Task A_hero_changed_since_the_preview_shows_the_new_one_and_keeps_the_ticks()
    {
        var c = await _w.CampaignAsync();
        var mira = await MiraAsync(c);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c);
        await ReadAsync(cut, Story("#hp Mira -7\n#spent Mira slot 1"));
        Untick(cut, 1);
        await ChangeAsync(mira, 25, new DateTime(2026, 2, 1, 12, 0, 0, DateTimeKind.Utc));

        await PressAsync(cut, SessionText.SaveStory);

        cut.WaitForAssertion(
            () => cut.Find(".story-panel .error").TextContent.Should().Be(SessionText.StoryChanged), Wait);
        cut.Find(".story-lines").TextContent.Should().Contain("18 of 30 HP");
        Ticks(cut).Should().Equal(true, false);
        (await CountsAsync()).Should().Be((0, 0));

        await PressAsync(cut, SessionText.SaveStory);

        cut.WaitForAssertion(() => cut.FindAll(".story-panel").Should().BeEmpty(), Wait);
        (await HeroAsync(mira)).Should().Be((18, 0, 100));
    }

    [Fact]
    public async Task A_save_opens_the_journal_and_a_refused_one_keeps_the_text()
    {
        var c = await _w.CampaignAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c);
        await ReadAsync(cut, Story());

        await PressAsync(cut, SessionText.SaveStory);

        cut.WaitForAssertion(() => cut.Find(".journal-row").TextContent.Should().Contain("The old mill"), Wait);
        cut.FindAll(".story-panel").Should().BeEmpty();
        _kept.Story.Should().BeEmpty();

        await ReadAsync(cut, Story());
        await PressAsync(cut, SessionText.SaveStory);

        cut.WaitForAssertion(() => cut.Find(".story-panel .error").TextContent.Should().Be(SessionText.SameText), Wait);
        Box(cut).Should().Be(Story());
        (await CountsAsync()).Should().Be((1, 1));

        cut.Do(() => cut.Find(".story-again input").Change(true));
        await PressAsync(cut, SessionText.SaveStory);

        cut.WaitForAssertion(() => cut.FindAll(".story-panel").Should().BeEmpty(), Wait);
        (await CountsAsync()).Should().Be((2, 2));
    }

    [Fact]
    public async Task A_save_that_would_go_elsewhere_than_the_preview_said_saves_nothing()
    {
        var c = await _w.CampaignAsync();
        var open = await _w.RunAsync(c);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c);
        await ReadAsync(cut, Story());
        cut.Find(".story-target").TextContent.Should().Contain(SessionText.Title(open));
        await _w.AsAsync(OwnerId, () => _w.Sessions.EndAsync(c, open.Id, Ct));

        await PressAsync(cut, SessionText.SaveStory);

        cut.WaitForAssertion(
            () => cut.Find(".story-panel .error").TextContent.Should().Be(SessionText.StoryChanged), Wait);
        cut.Find(".story-target").TextContent.Should().NotContain(SessionText.Title(open));
        Box(cut).Should().Be(Story());
        (await CountsAsync()).Should().Be((1, 0));
    }

    [Fact]
    public async Task A_live_reload_a_failed_save_and_a_tab_switch_keep_the_pasted_text()
    {
        var c = await _w.CampaignAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c);
        await ReadAsync(cut, Story());

        await _w.RunAsync(c);
        await cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync(true, true));
        Box(cut).Should().Be(Story());
        cut.FindAll(".story-line").Should().NotBeEmpty();

        _db.Fail();
        await PressAsync(cut, SessionText.SaveStory);
        cut.WaitForAssertion(() => cut.Find(".story-panel .error"), Wait);
        Box(cut).Should().Be(Story());
        _db.Before = null;

        // Another tab and back: the page makes the tab anew with what it kept.
        var again = Render(c);
        Box(again).Should().Be(Story());
    }
}