using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The Sessions tab and its journal over the real repositories and row-level security.</summary>
[Collection("postgres")]
public sealed class SessionsTabTests(PostgresFixture pg) : IAsyncLifetime
{
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(10);
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private readonly BunitContext _ctx = new();
    private readonly SessionWorld _w = new(pg);
    private readonly List<string> _opened = [];
    private GatedDbFactory _db = null!; // the page's own reads and writes; seeding goes around it

    public async ValueTask InitializeAsync()
    {
        await _w.SeedUsersAsync();
        _db = new GatedDbFactory(new TestDb(pg));
    }

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    private IRenderedComponent<SessionsTab> RenderNow(long campaign, long user, bool canWrite)
    {
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(new SessionRepository(_db, _w.Clock, pg.Gate, _w.Live));
        _ctx.Services.AddSingleton(new SessionJournal(_db, pg.Gate));
        _ctx.Services.AddSingleton<TimeProvider>(_w.Clock);
        return _ctx.Render<SessionsTab>(p => p
            .Add(c => c.CampaignId, campaign)
            .Add(c => c.UserId, user)
            .Add(c => c.CanWrite, canWrite)
            .Add(c => c.OnOpenTab, (string tab) => _opened.Add(tab)));
    }

    private IRenderedComponent<SessionsTab> Render(long campaign, long user = OwnerId, bool canWrite = true)
    {
        var cut = RenderNow(campaign, user, canWrite);
        cut.WaitForAssertion(
            () => (cut.FindAll(".session-card").Count > 0 || cut.Markup.Contains(SessionText.Empty)).Should().BeTrue(), Wait);
        return cut;
    }

    private Task<long> PastAsync(long campaign, string title, int daysAgo) => _w.AsAsync(OwnerId,
        async () => (await _w.Sessions.AddPastAsync(OwnerId, campaign, title, _w.Now.AddDays(-daysAgo), Ct))!.Value);

    private static string[] Titles(IRenderedComponent<SessionsTab> cut) =>
        [.. cut.FindAll(".session-card .session-open").Select(t => t.TextContent.Trim())];

    private static Task PressAsync(IRenderedComponent<SessionsTab> cut, string text, string selector = "button") =>
        cut.InvokeAsync(() => cut.FindAll(selector).First(b => b.TextContent.Trim() == text).Click());

    private static async Task OpenAsync(IRenderedComponent<SessionsTab> cut, string title)
    {
        await PressAsync(cut, title, ".session-open");
        cut.WaitForAssertion(() => cut.Find(".journal-row, .journal-empty"), Wait);
    }

    private static Task LiveAsync(IRenderedComponent<SessionsTab> cut, bool list = true, bool journal = true) =>
        cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync(list, journal));

    private static string Text(AngleSharp.Dom.IElement row, string part) =>
        row.QuerySelector(part)?.TextContent.Trim() ?? "";

    private static (string Kind, string Title)[] Rows(IRenderedComponent<SessionsTab> cut) =>
        [.. cut.FindAll(".journal-row").Select(r => (Text(r, ".journal-kind"), Text(r, ".journal-title")))];

    // ---- the list ----

    [Fact]
    public async Task Sessions_are_listed_newest_first_with_number_date_title_and_open_mark()
    {
        var c = await _w.CampaignAsync();
        await PastAsync(c, "The broken bridge", 7);
        await _w.RunAsync(c);
        using var user = pg.Session.RunAsUser(OwnerId);

        var cut = Render(c);

        Titles(cut).Should().Equal("Session 2", "1 · The broken bridge");
        cut.FindAll(".session-card .history-date").Select(d => d.TextContent).Should().Equal(
            _w.Now.ToLocalTime().ToString("yyyy-MM-dd"), _w.Now.AddDays(-7).ToLocalTime().ToString("yyyy-MM-dd"));
        cut.FindAll(".session-card .badge").Should().ContainSingle();
        cut.FindAll(".session-card")[0].QuerySelector(".badge")!.TextContent.Should().Be("open");
    }

    [Fact]
    public async Task A_viewer_reads_the_sessions_and_has_nothing_to_change_them_with()
    {
        var c = await _w.CampaignAsync();
        await PastAsync(c, "x", 1);
        using var user = pg.Session.RunAsUser(ViewerId);

        var cut = Render(c, ViewerId, canWrite: false);
        await OpenAsync(cut, "1 · x");

        cut.FindAll("button").Select(b => b.ClassName).Should().Equal("session-open");
    }

    [Fact]
    public async Task Show_older_appends_the_next_page()
    {
        var c = await _w.CampaignAsync();
        for (var i = 21; i >= 1; i--) await PastAsync(c, "", i);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c);
        Titles(cut).Should().HaveCount(SessionRepository.PageSize);

        await PressAsync(cut, CampaignDetailModel.ShowOlderText);

        cut.WaitForAssertion(() => Titles(cut).Should().HaveCount(21), Wait);
        Titles(cut)[^1].Should().Be("Session 1");
    }

    // ---- the journal ----

    [Fact]
    public async Task A_journal_lists_what_happened_in_order_with_links_and_only_one_is_open()
    {
        var c = await _w.CampaignAsync();
        await PastAsync(c, "before", 1);
        var open = await _w.RunAsync(c);
        await _w.HistoryAsync(c, "Met the duke");
        _w.Clock.Advance(TimeSpan.FromMinutes(1));
        await _w.NoteAsync(c, OwnerId, "");
        _w.Clock.Advance(TimeSpan.FromMinutes(1));
        var encounter = await _w.EncounterAsync(c);
        await _w.AsAsync(OwnerId, () => _w.Sessions.LinkEncounterAsync(c, encounter, open.Id, Ct));
        _w.Clock.Advance(TimeSpan.FromMinutes(1));
        await _w.RollAsync(c, label: "Aria");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c);

        await OpenAsync(cut, "1 · before");
        cut.Find(".journal-empty").TextContent.Should().Be(SessionText.NothingEnded);
        await OpenAsync(cut, "Session 2");

        cut.WaitForAssertion(() => Rows(cut).Should().Equal(
            ("History", "Met the duke"), ("Note", ""), ("Encounter", "Ambush"), ("Roll", "Aria")), Wait);
        cut.FindAll(".session-journal").Should().ContainSingle();
        var first = cut.FindAll(".journal-row")[0];
        Text(first, ".journal-time").Should().Be(open.StartedAt.ToLocalTime().ToString("HH:mm"));
        cut.FindAll(".journal-link").Select(a => a.GetAttribute("href")).Should().Equal(
            CampaignDetailModel.TabHref(c, CampaignDetailModel.HistoryTab),
            CampaignDetailModel.TabHref(c, CampaignDetailModel.NotesTab),
            CampaignDetailModel.TabHref(c, CampaignDetailModel.EncountersTab), $"/campaigns/{c}/table");

        await cut.InvokeAsync(() => cut.FindAll(".journal-link")[1].Click());
        _opened.Should().Equal(CampaignDetailModel.NotesTab);

        await PressAsync(cut, "Session 2", ".session-open");
        cut.FindAll(".session-journal").Should().BeEmpty("pressing the open one closes it");
    }

    [Fact]
    public async Task An_open_session_with_nothing_says_what_will_appear()
    {
        var c = await _w.CampaignAsync();
        await _w.RunAsync(c);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c);

        await OpenAsync(cut, "Session 1");

        cut.Find(".journal-empty").TextContent.Should().Be(SessionText.NothingOpen);
    }

    [Fact]
    public async Task Rolls_that_follow_each_other_fold_into_one_line_that_opens()
    {
        var c = await _w.CampaignAsync();
        await _w.RunAsync(c);
        for (var i = 0; i < 3; i++)
        {
            await _w.RollAsync(c, label: $"r{i}");
            _w.Clock.Advance(TimeSpan.FromSeconds(1));
        }

        await _w.HistoryAsync(c, "then");
        _w.Clock.Advance(TimeSpan.FromSeconds(1));
        await _w.RollAsync(c, label: "alone");
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c);

        await OpenAsync(cut, "Session 1");

        Rows(cut).Should().Equal(("Roll", ""), ("History", "then"), ("Roll", "alone"));
        cut.Find(".journal-fold-open").TextContent.Trim().Should().Be("3 rolls");

        await PressAsync(cut, "3 rolls");
        Rows(cut).Select(r => r.Title).Should().Equal("", "r0", "r1", "r2", "then", "alone");

        // More rolls arrive: the line stays open.
        await LiveAsync(cut);
        Rows(cut).Should().HaveCount(6);
    }

    [Fact]
    public async Task An_encounter_is_taken_out_of_the_session_by_a_dm()
    {
        var c = await _w.CampaignAsync();
        var open = await _w.RunAsync(c);
        var encounter = await _w.EncounterAsync(c);
        await _w.AsAsync(CoDmId, () => _w.Sessions.LinkEncounterAsync(c, encounter, open.Id, Ct));
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c);
        await OpenAsync(cut, "Session 1");

        await PressAsync(cut, "Remove");

        cut.WaitForAssertion(() => cut.Find(".journal-empty"), Wait);
        await using var db = pg.NewContext();
        (await db.CampaignSessionEncounters.CountAsync(Ct)).Should().Be(0);
        (await db.CampaignEncounters.CountAsync(Ct)).Should().Be(1);
    }

    [Fact]
    public async Task A_journal_that_arrives_late_for_another_session_is_dropped()
    {
        var c = await _w.CampaignAsync();
        await PastAsync(c, "a", 2);
        await PastAsync(c, "b", 1);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c);

        var gate = _db.Hold();
        await PressAsync(cut, "1 · a", ".session-open");
        await PressAsync(cut, "2 · b", ".session-open");
        _db.Before = null;
        await cut.InvokeAsync(() => gate.SetResult());

        cut.WaitForAssertion(() => cut.Find(".journal-empty"), Wait);
        cut.FindAll(".session-journal").Should().ContainSingle();
        cut.FindAll(".session-card")[0].QuerySelector(".session-journal").Should().NotBeNull();
    }

    // ---- past sessions, names, deleting ----

    private static async Task OpenAddFormAsync(IRenderedComponent<SessionsTab> cut)
    {
        await PressAsync(cut, SessionText.AddPast);
        cut.WaitForElement(".add-session-form", Wait);
    }

    private async Task<DateTime[]> StartsAsync()
    {
        await using var db = pg.NewContext();
        return [.. (await db.CampaignSessions.OrderBy(s => s.Id).Select(s => s.StartedAt).ToListAsync(Ct))];
    }

    [Fact]
    public async Task A_past_session_is_added_with_today_preselected_and_never_in_the_future()
    {
        var c = await _w.CampaignAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c);
        var today = DateOnly.FromDateTime(_w.Now);

        await OpenAddFormAsync(cut);
        var date = () => cut.Find(".add-session-form input[type=date]");
        date().GetAttribute("value").Should().Be(today.ToString("yyyy-MM-dd"));
        date().Change(today.AddDays(1).ToString("yyyy-MM-dd"));
        await PressAsync(cut, "Save");
        cut.WaitForAssertion(() => cut.Find("p.error").TextContent.Should().Be(SessionText.FutureDate), Wait);
        (await StartsAsync()).Should().BeEmpty();

        cut.Do(() => cut.Find(".add-session-form input[placeholder=Title]").Input("Tonight"));
        date().Change(today.ToString("yyyy-MM-dd"));
        await PressAsync(cut, "Save");
        cut.WaitForAssertion(() => Titles(cut).Should().Equal("1 · Tonight"), Wait);
        cut.FindAll(".add-session-form").Should().BeEmpty();

        await OpenAddFormAsync(cut);
        date().Change(today.AddDays(-3).ToString("yyyy-MM-dd"));
        await PressAsync(cut, "Save");
        cut.WaitForAssertion(() => Titles(cut).Should().Equal("2 · Tonight", "Session 1"), Wait);

        (await StartsAsync()).Should().Equal(
            _w.Now, new DateTime(today.AddDays(-3), new TimeOnly(12, 0), DateTimeKind.Utc));
    }

    [Fact]
    public async Task A_dm_renames_a_session_and_deletes_it_after_a_question()
    {
        var c = await _w.CampaignAsync();
        await _w.RunAsync(c);
        var entry = await _w.HistoryAsync(c);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c);

        await cut.InvokeAsync(() => cut.Find(".session-head .note-edit").Click());
        cut.Do(() => cut.Find(".session-card input[placeholder=Title]").Input("Named"));
        await PressAsync(cut, "Save");
        cut.WaitForAssertion(() => Titles(cut).Should().Equal("1 · Named"), Wait);

        await cut.InvokeAsync(() => cut.Find(".session-head .note-del").Click());
        cut.Find(".session-head").TextContent.Should().Contain(SessionText.DeleteConfirm);
        await PressAsync(cut, "Confirm delete");

        cut.WaitForAssertion(() => cut.Markup.Should().Contain(SessionText.Empty), Wait);
        cut.Markup.Should().NotContain(SessionText.Deleted, "it was this reader's own delete");
        await using var db = pg.NewContext();
        (await db.CampaignHistoryEntries.SingleAsync(e => e.Id == entry, Ct)).SessionId.Should().BeNull();
    }

    // ---- live ----

    [Fact]
    public async Task A_reload_keeps_the_open_journal_the_forms_and_what_was_typed()
    {
        var c = await _w.CampaignAsync();
        await PastAsync(c, "old", 2);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c);
        await OpenAsync(cut, "1 · old");
        await cut.InvokeAsync(() => cut.Find(".session-head .note-edit").Click());
        cut.Do(() => cut.Find(".session-card input[placeholder=Title]").Input("half typed"));
        await OpenAddFormAsync(cut);
        cut.Do(() => cut.Find(".add-session-form input[placeholder=Title]").Input("also typed"));

        await _w.RunAsync(c);
        await _w.AsAsync(OwnerId, async () => await _w.Sessions.RenameAsync(
            c, (await _w.Sessions.ListPageAsync(c, null, Ct)).Sessions[^1].Id, "renamed elsewhere", Ct));
        await LiveAsync(cut);

        cut.FindAll(".session-card").Should().HaveCount(2);
        cut.Find(".session-card input[placeholder=Title]").GetAttribute("value").Should().Be("half typed");
        cut.Find(".add-session-form input[placeholder=Title]").GetAttribute("value").Should().Be("also typed");
        cut.FindAll(".session-journal").Should().ContainSingle();
    }

    [Fact]
    public async Task Losing_the_role_closes_the_forms_and_questions()
    {
        var c = await _w.CampaignAsync();
        await PastAsync(c, "a", 2);
        await PastAsync(c, "b", 1);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c);
        await cut.InvokeAsync(() => cut.FindAll(".session-head .note-edit")[0].Click());
        await cut.InvokeAsync(() => cut.FindAll(".session-head .note-del")[0].Click());
        await OpenAddFormAsync(cut);

        cut.Render(p => p.Add(x => x.CanWrite, false));

        cut.FindAll("input").Should().BeEmpty();
        cut.FindAll("button").Select(b => b.ClassName).Should().Equal("session-open", "session-open");

        cut.Render(p => p.Add(x => x.CanWrite, true));
        cut.FindAll("input").Should().BeEmpty("what was open does not come back");
        cut.Markup.Should().NotContain(SessionText.DeleteConfirm);
    }

    [Fact]
    public async Task A_session_deleted_elsewhere_closes_its_journal_with_a_sentence()
    {
        var c = await _w.CampaignAsync();
        var id = await PastAsync(c, "gone", 2);
        await PastAsync(c, "stays", 1);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c);
        await OpenAsync(cut, "1 · gone");

        await _w.AsAsync(OwnerId, () => _w.Sessions.DeleteAsync(c, id, Ct));
        await LiveAsync(cut);

        Titles(cut).Should().Equal("1 · stays");
        cut.FindAll(".session-journal").Should().BeEmpty();
        cut.Find(".session-deleted").TextContent.Should().Be(SessionText.Deleted);

        await OpenAsync(cut, "1 · stays");
        cut.FindAll(".session-deleted").Should().BeEmpty();
    }

    /// <summary>The journal can learn of the delete before the list does.</summary>
    [Fact]
    public async Task A_journal_read_that_finds_no_session_closes_it_too()
    {
        var c = await _w.CampaignAsync();
        var id = await PastAsync(c, "gone", 2);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c);
        await OpenAsync(cut, "1 · gone");

        await _w.AsAsync(OwnerId, () => _w.Sessions.DeleteAsync(c, id, Ct));
        await LiveAsync(cut, list: false);

        cut.WaitForAssertion(() => cut.Find(".session-deleted"), Wait);
        cut.FindAll(".session-card").Should().BeEmpty();
    }
}
