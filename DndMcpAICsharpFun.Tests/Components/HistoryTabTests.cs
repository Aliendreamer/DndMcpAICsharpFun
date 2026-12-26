using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The History tab over the real repository and row-level security: who sees which controls, paging, live reloads.</summary>
[Collection("postgres")]
public sealed class HistoryTabTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly BunitContext _ctx = new();
    private readonly RecordingAnnouncer _live = new();
    private GatedDbFactory _db = null!; // the page's own reads and writes; seeding goes around it

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _db = new GatedDbFactory(new TestDb(pg));
        // the entries name their writer, so the owner's account has to exist
        await using var db = pg.NewContext();
        db.Users.Add(new DndMcpAICsharpFun.Domain.User(OwnerId, "Gale"));
        await db.SaveChangesAsync(Xunit.TestContext.Current.CancellationToken);
    }

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    private HistoryRepository Repo() => new(new TestDb(pg), TimeProvider.System, _live);

    [Fact]
    public async Task An_automatic_entry_has_no_buttons_and_names_its_writer_to_members_only()
    {
        var campaign = await SeedCampaignAsync(pg, isPublic: true, archived: false);
        await using (var db = pg.NewContext())
        {
            db.CampaignHistoryEntries.Add(new DndMcpAICsharpFun.Domain.CampaignHistoryEntry
            {
                CampaignId = campaign, Title = "Correction: Aria", CreatedByUserId = OwnerId,
                Kind = DndMcpAICsharpFun.Domain.HistoryKind.Correction,
                CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow,
            });
            await db.SaveChangesAsync(Xunit.TestContext.Current.CancellationToken);
        }

        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(campaign, OwnerId, canWrite: true);
        cut.FindAll(".history-card button").Should().BeEmpty();
        cut.Find(".history-head").TextContent.Should().NotContain("Gale");

        cut.Render(p => p.Add(c => c.ShowWriters, true));
        await cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync());
        cut.WaitForAssertion(() => cut.Find(".history-head").TextContent.Should().Contain("Automatic · Gale"));
    }

    private IRenderedComponent<HistoryTab> RenderNow(long campaign, long user, bool canWrite)
    {
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(new HistoryRepository(_db, TimeProvider.System, _live));
        _ctx.Services.AddSingleton(new SessionRepository(new TestDb(pg), TimeProvider.System, pg.Gate, _live));
        _ctx.Services.AddSingleton(TimeProvider.System);
        return _ctx.Render<HistoryTab>(p => p
            .Add(c => c.CampaignId, campaign)
            .Add(c => c.UserId, user)
            .Add(c => c.CanWrite, canWrite));
    }

    private IRenderedComponent<HistoryTab> Render(long campaign, long user, bool canWrite)
    {
        var cut = RenderNow(campaign, user, canWrite);
        cut.WaitForAssertion(
            () => (cut.FindAll(".history-card").Count > 0 || cut.Markup.Contains(CampaignDetailModel.HistoryEmptyText)).Should().BeTrue(),
            TimeSpan.FromSeconds(10));
        return cut;
    }

    private async Task<long> SeedAsync(long campaign, string title, DateOnly date, string body = "text")
    {
        using var user = pg.Session.RunAsUser(OwnerId);
        return (await Repo().AddAsync(OwnerId, campaign, title, date, body))!.Value;
    }

    private static string[] Titles(IRenderedComponent<HistoryTab> cut) =>
        [.. cut.FindAll(".history-card .history-head strong").Select(t => t.TextContent.Trim())];

    // A button is off while the last press still runs; bUnit would press it all the same and the press would be ignored.
    private static void Click(IRenderedComponent<HistoryTab> cut, string selector, string text)
    {
        AngleSharp.Dom.IElement Button() => cut.FindAll(selector).Single(b => b.TextContent.Trim() == text);
        cut.WaitForAssertion(() => Button().HasAttribute("disabled").Should().BeFalse(), TimeSpan.FromSeconds(10));
        cut.Do(() => Button().Click());
    }

    // The second press of an impatient user: also on a button that is off.
    private static void ClickAgain(IRenderedComponent<HistoryTab> cut, string selector, string text) =>
        cut.Do(() => cut.FindAll(selector).Single(b => b.TextContent.Trim() == text).Click());

    // The form opens only after the page has asked the browser for its date, so it may not be there right after the click.
    private static void OpenAddForm(IRenderedComponent<HistoryTab> cut)
    {
        Click(cut, "button", CampaignDetailModel.AddHistoryText);
        cut.WaitForElement(".add-history-form", TimeSpan.FromSeconds(10));
    }

    // ---- the session select ----

    private SessionRepository Sessions() => new(new TestDb(pg), TimeProvider.System, pg.Gate);

    private async Task<long> PastSessionAsync(long campaign, int daysAgo, string title = "")
    {
        using var user = pg.Session.RunAsUser(OwnerId);
        return (await Sessions().AddPastAsync(
            OwnerId, campaign, title, DateTime.UtcNow.AddDays(-daysAgo), Xunit.TestContext.Current.CancellationToken))!.Value;
    }

    private async Task<long> OpenSessionAsync(long campaign)
    {
        using var user = pg.Session.RunAsUser(OwnerId);
        return (await Sessions().RunAsync(OwnerId, campaign, Xunit.TestContext.Current.CancellationToken))!.Id;
    }

    private async Task<long?[]> SessionsOfEntriesAsync()
    {
        await using var db = pg.NewContext();
        return [.. await db.CampaignHistoryEntries.OrderBy(e => e.Id).Select(e => e.SessionId)
            .ToListAsync(Xunit.TestContext.Current.CancellationToken)];
    }

    private static string Picked(IRenderedComponent<HistoryTab> cut) =>
        cut.Find(".session-select select").GetAttribute("value") ?? "";

    private static string[] Options(IRenderedComponent<HistoryTab> cut) =>
        [.. cut.FindAll(".session-select option").Select(o => o.TextContent)];

    [Fact]
    public async Task The_add_form_preselects_the_open_session_and_none_can_be_picked()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await PastSessionAsync(c, 7, "Before");
        var open = await OpenSessionAsync(c);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId, canWrite: true);

        OpenAddForm(cut);
        cut.WaitForAssertion(() => Options(cut).Should().Equal(SessionText.None, "Session 2", "1 · Before"), TimeSpan.FromSeconds(10));
        Picked(cut).Should().Be($"{open}");
        cut.Do(() => cut.Find(".add-history-form input[placeholder=Title]").Input("Linked"));
        Click(cut, ".add-history-form button", "Save");
        cut.WaitForAssertion(() => Titles(cut).Should().Equal("Linked"), TimeSpan.FromSeconds(10));

        OpenAddForm(cut);
        cut.Do(() => cut.Find(".session-select select").Change(""));
        cut.Do(() => cut.Find(".add-history-form input[placeholder=Title]").Input("Loose"));
        Click(cut, ".add-history-form button", "Save");
        cut.WaitForAssertion(() => Titles(cut).Should().HaveCount(2), TimeSpan.FromSeconds(10));

        (await SessionsOfEntriesAsync()).Should().Equal(open, null);
    }

    [Fact]
    public async Task The_edit_form_shows_the_entrys_session_however_old_and_saves_both_together()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var old = await PastSessionAsync(c, 100, "Long ago");
        for (var i = 20; i >= 1; i--) await PastSessionAsync(c, i);
        var id = await SeedAsync(c, "Entry", new DateOnly(2024, 5, 1));
        using (pg.Session.RunAsUser(OwnerId))
            await Sessions().LinkHistoryAsync(c, id, old, Xunit.TestContext.Current.CancellationToken);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId, canWrite: true);

        cut.Do(() => cut.Find(".history-card button.note-edit").Click());
        cut.WaitForAssertion(() => Options(cut).Should().HaveCount(22).And.EndWith("1 · Long ago"), TimeSpan.FromSeconds(10));
        Picked(cut).Should().Be($"{old}");
        cut.Do(() => cut.Find(".session-select select").Change(""));
        cut.Do(() => cut.Find(".history-card input[placeholder=Title]").Input("Changed"));
        Click(cut, ".history-card button", "Save");

        cut.WaitForAssertion(() => Titles(cut).Should().Equal("Changed"), TimeSpan.FromSeconds(10));
        (await SessionsOfEntriesAsync()).Should().Equal([null]);
    }

    [Fact]
    public async Task A_picked_session_deleted_elsewhere_is_said_and_the_text_stays()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var past = await PastSessionAsync(c, 1);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId, canWrite: true);
        OpenAddForm(cut);
        cut.WaitForElement(".session-select select", TimeSpan.FromSeconds(10)); // the sessions are read after the form shows
        cut.Do(() => cut.Find(".session-select select").Change($"{past}"));
        cut.Do(() => cut.Find(".add-history-form input[placeholder=Title]").Input("Kept"));
        await Sessions().DeleteAsync(c, past, Xunit.TestContext.Current.CancellationToken);

        Click(cut, ".add-history-form button", "Save");

        cut.WaitForAssertion(() => cut.Find("p.error").TextContent.Should().Be(SessionText.PickDeleted), TimeSpan.FromSeconds(10));
        cut.Find(".add-history-form input[placeholder=Title]").GetAttribute("value").Should().Be("Kept");
        (await SessionsOfEntriesAsync()).Should().BeEmpty();
    }

    [Fact]
    public async Task A_reader_who_cannot_write_reads_entries_and_has_no_buttons()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await SeedAsync(c, "Shown", new DateOnly(2024, 5, 1));
        using var user = pg.Session.RunAsUser(ViewerId);

        var cut = Render(c, ViewerId, canWrite: false);

        Titles(cut).Should().Equal("Shown");
        cut.FindAll("button").Should().BeEmpty();
    }

    [Fact]
    public async Task Deleting_asks_first_and_then_removes_the_entry()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await SeedAsync(c, "Doomed", new DateOnly(2024, 5, 1));
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId, canWrite: true);

        cut.Do(() => cut.Find("button.note-del").Click());
        cut.Markup.Should().Contain(CampaignDetailModel.DeleteHistoryConfirmText);
        Titles(cut).Should().Equal("Doomed");

        Click(cut, "button", "Confirm delete");

        cut.WaitForAssertion(() => cut.FindAll(".history-card").Should().BeEmpty(), TimeSpan.FromSeconds(10));
        cut.Markup.Should().Contain(CampaignDetailModel.HistoryEmptyText);
    }

    [Fact]
    public async Task A_live_change_keeps_the_text_in_the_add_form_and_refreshes_the_list()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId, canWrite: true);
        OpenAddForm(cut);
        cut.Do(() => cut.Find(".add-history-form input[placeholder=Title]").Input("Half written"));
        cut.Do(() => cut.Find(".add-history-form textarea").Input("still typing"));

        await SeedAsync(c, "From the other DM", new DateOnly(2024, 6, 1));
        await cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync());

        Titles(cut).Should().Equal("From the other DM");
        cut.Find(".add-history-form input[placeholder=Title]").GetAttribute("value").Should().Be("Half written");
        cut.Find(".add-history-form textarea").GetAttribute("value").Should().Be("still typing");
    }

    [Fact]
    public async Task A_live_change_keeps_an_entry_being_edited()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await SeedAsync(c, "Mine", new DateOnly(2024, 5, 1));
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId, canWrite: true);
        cut.Do(() => cut.Find("button.note-edit").Click());
        cut.Do(() => cut.Find(".history-card input[placeholder=Title]").Input("Mine, edited"));

        await SeedAsync(c, "Other", new DateOnly(2024, 6, 1));
        await cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync());

        cut.FindAll(".history-card").Should().HaveCount(2);
        cut.Find(".history-card input[placeholder=Title]").GetAttribute("value").Should().Be("Mine, edited");
    }

    [Fact]
    public async Task Saving_an_entry_deleted_elsewhere_says_so()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var id = await SeedAsync(c, "Gone soon", new DateOnly(2024, 5, 1));
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId, canWrite: true);
        cut.Do(() => cut.Find("button.note-edit").Click());
        (await Repo().DeleteAsync(id, c)).Should().BeTrue();

        await cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync());
        cut.FindAll(".history-card input[placeholder=Title]").Should().ContainSingle("the open edit stays");
        Click(cut, ".history-card button", "Save");

        cut.WaitForAssertion(() => cut.Markup.Should().Contain(CampaignDetailModel.HistoryGoneText), TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task An_entry_saved_elsewhere_is_not_overwritten_until_the_writer_chooses()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var id = await SeedAsync(c, "Shared", new DateOnly(2024, 5, 1));
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId, canWrite: true);
        cut.Do(() => cut.Find("button.note-edit").Click());
        cut.Do(() => cut.Find(".history-card textarea").Input("mine"));

        async Task SaveElsewhereAsync(string body)
        {
            var opened = (await Repo().GetAsync(id, c))!.UpdatedAt;
            (await Repo().UpdateAsync(id, c, opened, "Shared", new DateOnly(2024, 5, 1), body)).Should().Be(HistorySave.Saved);
        }

        async Task<string> StoredAsync() => (await Repo().GetAsync(id, c))!.Body;

        string Typed() => cut.Find(".history-card textarea").GetAttribute("value") ?? "";

        void SaveIntoNotice()
        {
            Click(cut, ".history-card button", "Save");
            cut.WaitForElement(".edit-notice", TimeSpan.FromSeconds(10));
        }

        await SaveElsewhereAsync("theirs");
        SaveIntoNotice();
        Typed().Should().Be("mine");
        (await StoredAsync()).Should().Be("theirs");

        Click(cut, ".edit-notice button", EditNotice.LoadLabel);
        cut.WaitForAssertion(() => Typed().Should().Be("theirs"), TimeSpan.FromSeconds(10));
        cut.FindAll(".edit-notice").Should().BeEmpty();

        cut.Do(() => cut.Find(".history-card textarea").Input("mine again"));
        await SaveElsewhereAsync("theirs again");
        SaveIntoNotice();
        Click(cut, ".edit-notice button", EditNotice.KeepLabel);
        Typed().Should().Be("mine again");
        Click(cut, ".history-card button", "Save");

        cut.WaitForAssertion(() => cut.FindAll(".history-card textarea").Should().BeEmpty(), TimeSpan.FromSeconds(10));
        (await StoredAsync()).Should().Be("mine again");
    }

    private async Task<int> RowsAsync()
    {
        await using var db = pg.NewContext();
        return await db.CampaignHistoryEntries.CountAsync(Xunit.TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task A_second_click_on_save_while_the_first_runs_adds_one_entry()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId, canWrite: true);
        OpenAddForm(cut);
        cut.Do(() => cut.Find(".add-history-form input[placeholder=Title]").Input("Once"));

        var gate = _db.Hold();
        Click(cut, ".add-history-form button", "Save");
        ClickAgain(cut, ".add-history-form button", "Save");
        _db.Before = null;
        gate.SetResult();

        cut.WaitForAssertion(() => cut.FindAll(".add-history-form").Should().BeEmpty(), TimeSpan.FromSeconds(10));
        (await RowsAsync()).Should().Be(1);
    }

    [Fact]
    public async Task A_second_click_on_confirm_delete_runs_one_delete_and_shows_no_error()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await SeedAsync(c, "Doomed", new DateOnly(2024, 5, 1));
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId, canWrite: true);
        cut.Do(() => cut.Find("button.note-del").Click());

        var gate = _db.Hold();
        var before = _db.Calls;
        Click(cut, "button", "Confirm delete");
        await cut.InvokeAsync(() => { }); // a click can still be queued behind a render
        cut.FindAll("button").Single(b => b.TextContent.Trim() == "Confirm delete").HasAttribute("disabled").Should().BeTrue();
        ClickAgain(cut, "button", "Confirm delete");
        await cut.InvokeAsync(() => { });
        (_db.Calls - before).Should().Be(1);
        _db.Before = null;
        gate.SetResult();

        cut.WaitForAssertion(() => cut.Markup.Should().Contain(CampaignDetailModel.HistoryEmptyText), TimeSpan.FromSeconds(10));
        cut.FindAll(".error").Should().BeEmpty();
        cut.Markup.Should().NotContain(CampaignDetailModel.DeleteHistoryConfirmText);
    }

    [Fact]
    public async Task A_change_in_a_look_only_view_says_so_and_keeps_what_was_typed()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId, readOnly: true);
        var cut = Render(c, OwnerId, canWrite: true);
        OpenAddForm(cut);
        cut.Do(() => cut.Find(".add-history-form input[placeholder=Title]").Input("Typed"));

        Click(cut, ".add-history-form button", "Save");

        cut.WaitForAssertion(() => cut.Find("p.error[role=alert]").TextContent.Should().Be(LookOnlyException.Text), TimeSpan.FromSeconds(10));
        cut.Find(".add-history-form input[placeholder=Title]").GetAttribute("value").Should().Be("Typed");
        (await RowsAsync()).Should().Be(0);
    }

    [Fact]
    public async Task A_live_reload_while_older_entries_are_read_leaves_no_gap()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        for (var i = 0; i < 25; i++) await SeedAsync(c, $"E{i:00}", new DateOnly(2024, 1, 1).AddDays(i));
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, OwnerId, canWrite: true);

        var gate = _db.Hold();
        Click(cut, "button", CampaignDetailModel.ShowOlderText);
        _db.Before = null;
        await SeedAsync(c, "New", new DateOnly(2025, 1, 1));
        await cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync());
        gate.SetResult();

        string[] all = ["New", .. Enumerable.Range(0, 25).Reverse().Select(i => $"E{i:00}")];
        cut.WaitForAssertion(() => Titles(cut).Should().Equal(all), TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task A_failed_read_does_not_say_there_is_no_history_and_a_later_good_read_clears_the_error()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId);
        _db.Fail();
        var cut = RenderNow(c, OwnerId, canWrite: true);

        cut.WaitForAssertion(() => cut.Find(".error").TextContent.Should().Be(CampaignDetailModel.FailureNotice), TimeSpan.FromSeconds(10));
        cut.Markup.Should().NotContain(CampaignDetailModel.HistoryEmptyText);

        _db.Before = null;
        await cut.InvokeAsync(() => cut.Instance.ReloadFromLiveAsync());

        cut.FindAll(".error").Should().BeEmpty();
        cut.Markup.Should().Contain(CampaignDetailModel.HistoryEmptyText);
    }
}
