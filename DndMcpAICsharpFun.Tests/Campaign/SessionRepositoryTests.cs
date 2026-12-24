using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using Npgsql;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

[Collection("postgres")]
public sealed class SessionRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly SessionWorld _w = new(pg);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => await _w.SeedUsersAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private Task<SessionView?> TryRunAsync(long campaign, long user) =>
        _w.AsAsync(user, () => _w.Sessions.RunAsync(user, campaign, Ct));

    private Task<SessionPage> PageAsync(long campaign, long user = OwnerId, SessionCursor? before = null) =>
        _w.AsAsync(user, () => _w.Sessions.ListPageAsync(campaign, before, Ct));

    private Task<long?> PastAsync(long campaign, string title, DateTime startedAt, long user = OwnerId) =>
        _w.AsAsync(user, () => _w.Sessions.AddPastAsync(user, campaign, title, startedAt, Ct));

    private Task<bool> DmAsync(Func<SessionRepository, Task<bool>> act, long user = OwnerId) =>
        _w.AsAsync(user, () => act(_w.Sessions));

    private async Task<long?> SessionOfHistoryAsync(long id)
    {
        await using var db = pg.NewContext();
        return (await db.CampaignHistoryEntries.SingleAsync(x => x.Id == id, Ct)).SessionId;
    }

    private async Task<long?> SessionOfNoteAsync(long id)
    {
        await using var db = pg.NewContext();
        return (await db.Notes.SingleAsync(x => x.Id == id, Ct)).SessionId;
    }

    private async Task<long?> SessionOfLogAsync(long id)
    {
        await using var db = pg.NewContext();
        return (await db.CampaignLogEntries.SingleAsync(x => x.Id == id, Ct)).SessionId;
    }

    private async Task<int> LinksAsync()
    {
        await using var db = pg.NewContext();
        return await db.CampaignSessionEncounters.CountAsync(Ct);
    }

    private IEnumerable<CampaignPart> Announced => _w.Live.Campaigns.Select(c => c.Part);

    // ---- running and ending ----

    [Fact]
    public async Task Running_starts_session_1_and_running_again_continues_it_quietly()
    {
        var c = await _w.CampaignAsync();

        var first = await _w.RunAsync(c);
        var again = await _w.RunAsync(c, CoDmId);

        first.Number.Should().Be(1);
        first.Title.Should().BeEmpty();
        first.StartedAt.Should().Be(_w.Now);
        first.EndedAt.Should().BeNull();
        again.Should().Be(first);
        Announced.Should().Equal(CampaignPart.Sessions);
        (await _w.AsAsync(ViewerId, () => _w.Sessions.OpenAsync(c, Ct))).Should().Be(first);
    }

    [Fact]
    public async Task Two_runs_at_the_same_moment_get_the_same_new_session()
    {
        var c = await _w.CampaignAsync();
        await using var holder = new NpgsqlConnection(pg.OwnerConnectionString);
        await holder.OpenAsync(Ct);
        await using var tx = await holder.BeginTransactionAsync(Ct);
        await using (var hold = new NpgsqlCommand($"SELECT pg_advisory_xact_lock(7005, {c})", holder, tx))
            await hold.ExecuteNonQueryAsync(Ct);

        var owner = Task.Run(() => TryRunAsync(c, OwnerId), Ct);
        var coDm = Task.Run(() => TryRunAsync(c, CoDmId), Ct);
        await using var watcher = new NpgsqlConnection(pg.OwnerConnectionString);
        await watcher.OpenAsync(Ct);
        await using var waiting = new NpgsqlCommand(
            """
            SELECT count(*) FROM pg_locks WHERE locktype = 'advisory' AND classid = 7005 AND NOT granted
               AND database = (SELECT oid FROM pg_database WHERE datname = current_database())
            """, watcher);
        while ((long)(await waiting.ExecuteScalarAsync(Ct))! < 2)
        {
            owner.IsCompleted.Should().BeFalse();
            coDm.IsCompleted.Should().BeFalse();
            await Task.Delay(10, Ct);
        }

        await tx.CommitAsync(Ct);
        var both = await Task.WhenAll(owner, coDm);

        both[0].Should().NotBeNull();
        both[1].Should().Be(both[0]);
        (await PageAsync(c)).Sessions.Should().ContainSingle();
        Announced.Should().Equal(CampaignPart.Sessions);
    }

    [Theory]
    [InlineData(PlayerId)]
    [InlineData(ViewerId)]
    [InlineData(StrangerId)]
    [InlineData(AdminId)]
    public async Task Others_may_not_run_end_or_change_a_session(long user)
    {
        var c = await _w.CampaignAsync();
        (await TryRunAsync(c, user)).Should().BeNull();
        var open = await _w.RunAsync(c);
        var history = await _w.HistoryAsync(c);
        var encounter = await _w.EncounterAsync(c);
        _w.Live.Campaigns.Clear();

        (await TryRunAsync(c, user)).Should().BeNull("an open session is not theirs to continue either");
        (await PastAsync(c, "x", _w.Now, user)).Should().BeNull();
        (await DmAsync(s => s.EndAsync(c, open.Id, Ct), user)).Should().BeFalse();
        (await DmAsync(s => s.RenameAsync(c, open.Id, "x", Ct), user)).Should().BeFalse();
        (await DmAsync(s => s.DeleteAsync(c, open.Id, Ct), user)).Should().BeFalse();
        (await DmAsync(s => s.LinkHistoryAsync(c, history, null, Ct), user)).Should().BeFalse();
        (await DmAsync(s => s.LinkEncounterAsync(c, encounter, open.Id, Ct), user)).Should().BeFalse();
        (await DmAsync(s => s.UnlinkEncounterAsync(c, encounter, open.Id, Ct), user)).Should().BeFalse();

        _w.Live.Campaigns.Should().BeEmpty();
        (await PageAsync(c)).Sessions.Should().ContainSingle().Which.Should().Be(open);
        (await SessionOfHistoryAsync(history)).Should().Be(open.Id);
    }

    [Fact]
    public async Task In_an_archived_campaign_nothing_starts_or_changes()
    {
        var c = await _w.CampaignAsync();
        var open = await _w.RunAsync(c);
        await using (var db = pg.NewContext())
            await db.Campaigns.Where(x => x.Id == c)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.ArchivedAt, _w.Now), Ct);
        _w.Live.Campaigns.Clear();
        _w.Clock.Advance(TimeSpan.FromDays(2));

        (await TryRunAsync(c, OwnerId)).Should().BeNull();
        (await PastAsync(c, "x", _w.Now)).Should().BeNull();
        (await DmAsync(s => s.EndAsync(c, open.Id, Ct))).Should().BeFalse();
        (await DmAsync(s => s.RenameAsync(c, open.Id, "x", Ct))).Should().BeFalse();
        (await DmAsync(s => s.DeleteAsync(c, open.Id, Ct))).Should().BeFalse();

        _w.Live.Campaigns.Should().BeEmpty();
        (await PageAsync(c)).Sessions.Should().ContainSingle().Which.Should().Be(open);
    }

    [Fact]
    public async Task Ending_sets_the_end_once_and_the_next_run_starts_session_2()
    {
        var c = await _w.CampaignAsync();
        var first = await _w.RunAsync(c);
        _w.Clock.Advance(TimeSpan.FromHours(3));
        var end = _w.Now;

        (await DmAsync(s => s.EndAsync(c, first.Id, Ct), CoDmId)).Should().BeTrue();
        _w.Clock.Advance(TimeSpan.FromMinutes(1));
        (await DmAsync(s => s.EndAsync(c, first.Id, Ct))).Should().BeFalse();
        var second = await _w.RunAsync(c);

        second.Number.Should().Be(2);
        (await PageAsync(c)).Sessions.Should().Equal(second, first with { EndedAt = end });
    }

    // ---- the forgotten session ----

    [Fact]
    public async Task An_empty_session_quiet_for_12_hours_ends_at_its_start()
    {
        var c = await _w.CampaignAsync();
        var first = await _w.RunAsync(c);
        _w.Clock.Advance(TimeSpan.FromHours(12));

        var second = await _w.RunAsync(c);

        second.Id.Should().NotBe(first.Id);
        (await PageAsync(c)).Sessions[1].EndedAt.Should().Be(first.StartedAt);
    }

    [Fact]
    public async Task A_quiet_session_ends_at_its_last_entry()
    {
        var c = await _w.CampaignAsync();
        var first = await _w.RunAsync(c);
        _w.Clock.Advance(TimeSpan.FromHours(1));
        await _w.RollAsync(c);
        var last = _w.Now;
        _w.Clock.Advance(TimeSpan.FromHours(12));

        var second = await _w.RunAsync(c);

        second.Number.Should().Be(2);
        (await PageAsync(c)).Sessions[1].EndedAt.Should().Be(last);
    }

    public enum Sign { Roll, History, OthersNote, FightBegan, FightEnded, Encounter }

    [Theory]
    [InlineData(Sign.Roll)]
    [InlineData(Sign.History)]
    [InlineData(Sign.OthersNote)]
    [InlineData(Sign.FightBegan)]
    [InlineData(Sign.FightEnded)]
    [InlineData(Sign.Encounter)]
    public async Task Anything_that_happened_in_the_last_12_hours_keeps_the_session(Sign sign)
    {
        var c = await _w.CampaignAsync();
        var before = _w.Now.AddDays(-3);
        var first = await _w.RunAsync(c);
        _w.Clock.Advance(TimeSpan.FromHours(10));
        switch (sign)
        {
            case Sign.Roll: await _w.RollAsync(c); break;
            case Sign.History: await _w.HistoryAsync(c); break;
            // The Owner cannot read it; it counts all the same.
            case Sign.OthersNote: await _w.NoteAsync(c); break;
            case Sign.FightBegan: await _w.FightAsync(c, _w.Now); break;
            case Sign.FightEnded: await _w.FightAsync(c, before, _w.Now); break;
            default:
                var encounter = await _w.EncounterAsync(c);
                (await DmAsync(s => s.LinkEncounterAsync(c, encounter, first.Id, Ct))).Should().BeTrue();
                break;
        }

        _w.Clock.Advance(TimeSpan.FromHours(11));

        (await _w.RunAsync(c)).Id.Should().Be(first.Id);
    }

    [Fact]
    public async Task A_fight_from_before_the_session_does_not_keep_it()
    {
        var c = await _w.CampaignAsync();
        await _w.FightAsync(c, _w.Now.AddHours(-2), _w.Now.AddHours(-1));
        var first = await _w.RunAsync(c);
        _w.Clock.Advance(TimeSpan.FromHours(13));

        (await _w.RunAsync(c)).Id.Should().NotBe(first.Id);
        (await PageAsync(c)).Sessions[1].EndedAt.Should().Be(first.StartedAt);
    }

    /// <summary>The trigger's own 12 hours, held against <see cref="SessionRepository.QuietTime"/> to the second.</summary>
    [Theory]
    [InlineData(-1, true)]
    [InlineData(0, false)]
    public async Task A_row_is_linked_only_while_the_open_session_is_not_quiet(int secondsFromQuietTime, bool linked)
    {
        var c = await _w.CampaignAsync();
        var open = await _w.RunAsync(c);
        _w.Clock.Advance(SessionRepository.QuietTime + TimeSpan.FromSeconds(secondsFromQuietTime));

        var roll = await _w.RollAsync(c);
        var history = await _w.HistoryAsync(c);
        var note = await _w.NoteAsync(c);

        var expected = linked ? open.Id : (long?)null;
        (await SessionOfLogAsync(roll)).Should().Be(expected);
        (await SessionOfHistoryAsync(history)).Should().Be(expected);
        (await SessionOfNoteAsync(note)).Should().Be(expected);
    }

    [Fact]
    public async Task A_roll_a_day_later_does_not_wake_a_forgotten_session()
    {
        var c = await _w.CampaignAsync();
        var first = await _w.RunAsync(c);
        _w.Clock.Advance(TimeSpan.FromHours(1));
        await _w.RollAsync(c);
        var last = _w.Now;
        _w.Clock.Advance(TimeSpan.FromHours(13));

        var late = await _w.RollAsync(c);
        var second = await _w.RunAsync(c);

        (await SessionOfLogAsync(late)).Should().BeNull();
        second.Id.Should().NotBe(first.Id);
        (await PageAsync(c)).Sessions[1].EndedAt.Should().Be(last);
    }

    /// <summary>A fight begun on the table, and a row put into the session by hand, come after the quiet too.</summary>
    [Fact]
    public async Task Nothing_after_the_quiet_wakes_a_forgotten_session()
    {
        var c = await _w.CampaignAsync();
        var first = await _w.RunAsync(c);
        var encounter = await _w.EncounterAsync(c);
        var entry = await _w.HistoryAsync(c);
        var last = _w.Now;
        _w.Clock.Advance(TimeSpan.FromHours(13));

        await _w.FightAsync(c, _w.Now);
        (await DmAsync(s => s.LinkEncounterAsync(c, encounter, first.Id, Ct))).Should().BeTrue();
        var late = await _w.HistoryAsync(c);
        (await DmAsync(s => s.LinkHistoryAsync(c, late, first.Id, Ct))).Should().BeTrue();
        var roll = await _w.RollAsync(c);
        var second = await _w.RunAsync(c);

        (await SessionOfHistoryAsync(entry)).Should().Be(first.Id);
        (await SessionOfLogAsync(roll)).Should().BeNull();
        second.Id.Should().NotBe(first.Id);
        (await PageAsync(c)).Sessions[1].EndedAt.Should().Be(last);
    }

    [Fact]
    public async Task The_app_cannot_ask_for_a_sessions_activity_past_the_role_check()
    {
        var c = await _w.CampaignAsync();
        var open = await _w.RunAsync(c);

        var ask = () => _w.AsAsync(OwnerId, async () =>
        {
            await using var db = new TestDb(pg).CreateDbContext();
            return await db.Database
                .SqlQuery<DateTime?>($"SELECT app_session_activity({c}, {open.Id}) AS \"Value\"")
                .SingleAsync(Ct);
        });

        (await ask.Should().ThrowAsync<PostgresException>()).Which.SqlState.Should().Be("42501");
    }

    // ---- picking a session with the text ----

    [Fact]
    public async Task The_session_picked_on_adding_wins_over_the_open_one()
    {
        var c = await _w.CampaignAsync();
        var past = (await PastAsync(c, "x", _w.Now.AddDays(-1)))!.Value;
        await _w.RunAsync(c);
        _w.Live.Campaigns.Clear();
        var date = DateOnly.FromDateTime(_w.Now);

        var history = await _w.AsAsync(OwnerId, () => new HistoryRepository(new TestDb(pg), _w.Clock, _w.Live)
            .AddAsync(OwnerId, c, "t", date, "b", new SessionPick(past)));
        var none = await _w.AsAsync(OwnerId, () => new HistoryRepository(new TestDb(pg), _w.Clock, _w.Live)
            .AddAsync(OwnerId, c, "t", date, "b", new SessionPick(null)));
        var note = await _w.AsAsync(PlayerId, () => new NoteRepository(new TestDb(pg), _w.Clock, _w.Live)
            .CreateAsync(PlayerId, c, "t", "b", new SessionPick(null)));

        (await SessionOfHistoryAsync(history!.Value)).Should().Be(past);
        (await SessionOfHistoryAsync(none!.Value)).Should().BeNull();
        (await SessionOfNoteAsync(note!.Value)).Should().BeNull();
        Announced.Should().Equal(CampaignPart.History, CampaignPart.Sessions, CampaignPart.History, CampaignPart.Notes);
    }

    [Fact]
    public async Task Saving_an_edit_changes_text_and_session_together()
    {
        var c = await _w.CampaignAsync();
        var past = (await PastAsync(c, "x", _w.Now.AddDays(-1)))!.Value;
        var other = await _w.CampaignAsync();
        var theirs = (await _w.RunAsync(other)).Id;
        var history = await _w.HistoryAsync(c);
        var note = await _w.NoteAsync(c);
        var date = DateOnly.FromDateTime(_w.Now);
        var histories = new HistoryRepository(new TestDb(pg), _w.Clock, _w.Live);
        var notes = new NoteRepository(new TestDb(pg), _w.Clock, _w.Live);
        _w.Live.Campaigns.Clear();

        (await _w.AsAsync(OwnerId, () => histories.UpdateAsync(history, c, "New", date, "n", new SessionPick(theirs))))
            .Should().BeFalse("another campaign's session");
        (await _w.AsAsync(OwnerId, () => histories.UpdateAsync(history, c, "New", date, "n", new SessionPick(past))))
            .Should().BeTrue();
        (await _w.AsAsync(PlayerId, () => notes.UpdateAsync(note, c, PlayerId, "New", "n", new SessionPick(past))))
            .Should().BeTrue();
        (await _w.AsAsync(PlayerId, () => notes.UpdateAsync(note, c, PlayerId, "Newer", "n", new SessionPick(past))))
            .Should().BeTrue("the same session again");

        (await SessionOfHistoryAsync(history)).Should().Be(past);
        (await SessionOfNoteAsync(note)).Should().Be(past);
        Announced.Should().Equal(
            CampaignPart.History, CampaignPart.Sessions, CampaignPart.Notes, CampaignPart.Sessions, CampaignPart.Notes);
    }

    [Fact]
    public async Task The_taking_session_is_the_open_one_until_it_is_forgotten_and_is_for_dms_only()
    {
        var c = await _w.CampaignAsync();
        var open = await _w.RunAsync(c);
        Task<SessionView?> TakingAsync(long user) => _w.AsAsync(user, () => _w.Sessions.TakingAsync(c, Ct));

        (await TakingAsync(CoDmId)).Should().Be(open);
        (await TakingAsync(PlayerId)).Should().BeNull();
        _w.Clock.Advance(SessionRepository.QuietTime);
        (await TakingAsync(OwnerId)).Should().BeNull();
        (await _w.AsAsync(ViewerId, () => _w.Sessions.GetAsync(c, open.Id, Ct))).Should().Be(open);
        (await _w.AsAsync(StrangerId, () => _w.Sessions.GetAsync(c, open.Id, Ct))).Should().BeNull();
    }

    // ---- past sessions, names, numbers ----

    [Fact]
    public async Task A_past_session_is_ended_at_once_and_takes_its_place_in_the_numbers()
    {
        var c = await _w.CampaignAsync();
        var tonight = await _w.RunAsync(c);
        var lastWeek = _w.Now.AddDays(-7);

        var past = await PastAsync(c, "  The broken bridge  ", lastWeek, CoDmId);

        var page = await PageAsync(c);
        page.Sessions.Should().Equal(
            tonight with { Number = 2 }, new SessionView(past!.Value, 1, "The broken bridge", lastWeek, lastWeek));

        (await DmAsync(s => s.DeleteAsync(c, past.Value, Ct))).Should().BeTrue();
        (await PageAsync(c)).Sessions.Should().Equal(tonight);
    }

    [Fact]
    public async Task A_past_session_cannot_be_in_the_future_and_a_title_has_at_most_120_characters()
    {
        var c = await _w.CampaignAsync();
        var open = await _w.RunAsync(c);
        var tooLong = new string('a', SessionRepository.TitleMax + 1);
        _w.Live.Campaigns.Clear();

        (await PastAsync(c, "x", _w.Now.AddMinutes(1))).Should().BeNull();
        (await PastAsync(c, tooLong, _w.Now)).Should().BeNull();
        (await DmAsync(s => s.RenameAsync(c, open.Id, tooLong, Ct))).Should().BeFalse();
        _w.Live.Campaigns.Should().BeEmpty();

        var longest = new string('a', SessionRepository.TitleMax);
        (await DmAsync(s => s.RenameAsync(c, open.Id, longest, Ct))).Should().BeTrue();
        (await PageAsync(c)).Sessions.Should().ContainSingle().Which.Title.Should().Be(longest);
        Announced.Should().Equal(CampaignPart.Sessions);
    }

    [Fact]
    public async Task A_page_holds_20_sessions_newest_first()
    {
        var c = await _w.CampaignAsync();
        for (var i = 25; i >= 1; i--) await PastAsync(c, $"S{26 - i}", _w.Now.AddDays(-i));

        var first = await PageAsync(c, ViewerId);
        var last = first.Sessions[^1];
        var second = await PageAsync(c, ViewerId, new SessionCursor(last.StartedAt, last.Id));

        first.HasOlder.Should().BeTrue();
        first.Sessions.Select(s => s.Number).Should().Equal(Enumerable.Range(6, 20).Reverse());
        first.Sessions[0].Title.Should().Be("S25");
        second.HasOlder.Should().BeFalse();
        second.Sessions.Select(s => s.Number).Should().Equal(5, 4, 3, 2, 1);
        (await PageAsync(c, StrangerId)).Sessions.Should().BeEmpty();
    }

    // ---- links ----

    [Fact]
    public async Task Rows_added_while_a_session_is_open_are_linked_to_it()
    {
        var c = await _w.CampaignAsync();
        var quiet = await _w.HistoryAsync(c);
        var open = await _w.RunAsync(c);

        var tableRoll = await _w.RollAsync(c);
        var ownRoll = await _w.AsAsync(PlayerId, async () =>
        {
            await using var db = new TestDb(pg).CreateDbContext();
            var entry = new CampaignLogEntry
            {
                CampaignId = c, UserId = PlayerId, Kind = CampaignLogKind.Roll, CreatedAt = _w.Now, PayloadJson = "{}",
            };
            db.CampaignLogEntries.Add(entry);
            await db.SaveChangesAsync(Ct);
            return entry.Id;
        });
        var history = await _w.HistoryAsync(c);
        var note = await _w.NoteAsync(c);

        (await SessionOfLogAsync(tableRoll)).Should().Be(open.Id);
        (await SessionOfLogAsync(ownRoll)).Should().Be(open.Id);
        (await SessionOfHistoryAsync(history)).Should().Be(open.Id);
        (await SessionOfNoteAsync(note)).Should().Be(open.Id);
        (await SessionOfHistoryAsync(quiet)).Should().BeNull("it was there before");

        (await DmAsync(s => s.EndAsync(c, open.Id, Ct))).Should().BeTrue();
        (await SessionOfLogAsync(await _w.RollAsync(c))).Should().BeNull();
        (await SessionOfNoteAsync(await _w.NoteAsync(c))).Should().BeNull();
    }

    [Fact]
    public async Task Editing_the_text_keeps_the_session()
    {
        var c = await _w.CampaignAsync();
        var open = await _w.RunAsync(c);
        var history = await _w.HistoryAsync(c);
        var note = await _w.NoteAsync(c);
        (await DmAsync(s => s.EndAsync(c, open.Id, Ct))).Should().BeTrue();

        (await _w.AsAsync(OwnerId, () => _w.History.UpdateAsync(history, c, "New", new DateOnly(2026, 1, 1), "new")))
            .Should().BeTrue();
        (await _w.AsAsync(PlayerId, () => _w.Notes.UpdateAsync(note, c, PlayerId, "New", "new"))).Should().BeTrue();

        (await SessionOfHistoryAsync(history)).Should().Be(open.Id);
        (await SessionOfNoteAsync(note)).Should().Be(open.Id);
    }

    [Fact]
    public async Task A_history_entry_is_linked_and_unlinked_by_hand()
    {
        var c = await _w.CampaignAsync();
        var entry = await _w.HistoryAsync(c);
        var past = (await PastAsync(c, "x", _w.Now.AddDays(-1)))!.Value;
        _w.Live.Campaigns.Clear();

        (await DmAsync(s => s.LinkHistoryAsync(c, entry, past, Ct), CoDmId)).Should().BeTrue();
        (await SessionOfHistoryAsync(entry)).Should().Be(past);
        (await DmAsync(s => s.LinkHistoryAsync(c, entry, null, Ct))).Should().BeTrue();
        (await SessionOfHistoryAsync(entry)).Should().BeNull();
        Announced.Should().Equal(CampaignPart.Sessions, CampaignPart.Sessions);
    }

    [Fact]
    public async Task A_note_is_linked_by_its_writer_only()
    {
        var c = await _w.CampaignAsync();
        var note = await _w.NoteAsync(c);
        var past = (await PastAsync(c, "x", _w.Now.AddDays(-1)))!.Value;

        (await DmAsync(s => s.LinkNoteAsync(OwnerId, c, note, past, Ct))).Should().BeFalse();
        (await DmAsync(s => s.LinkNoteAsync(PlayerId, c, note, past, Ct))).Should().BeFalse("the caller is the Owner");
        (await SessionOfNoteAsync(note)).Should().BeNull();

        (await _w.AsAsync(PlayerId, () => _w.Sessions.LinkNoteAsync(PlayerId, c, note, past, Ct))).Should().BeTrue();
        (await SessionOfNoteAsync(note)).Should().Be(past);
    }

    [Fact]
    public async Task Nothing_is_linked_to_another_campaigns_session()
    {
        var c = await _w.CampaignAsync();
        var other = await _w.CampaignAsync();
        var theirs = (await _w.RunAsync(other)).Id;
        var mine = (await PastAsync(c, "x", _w.Now.AddDays(-1)))!.Value;
        var history = await _w.HistoryAsync(c);
        var note = await _w.NoteAsync(c, OwnerId);
        var encounter = await _w.EncounterAsync(c);
        var theirEncounter = await _w.EncounterAsync(other);
        _w.Live.Campaigns.Clear();

        (await DmAsync(s => s.LinkHistoryAsync(c, history, theirs, Ct))).Should().BeFalse();
        (await DmAsync(s => s.LinkNoteAsync(OwnerId, c, note, theirs, Ct))).Should().BeFalse();
        (await DmAsync(s => s.LinkEncounterAsync(c, encounter, theirs, Ct))).Should().BeFalse();
        (await DmAsync(s => s.LinkEncounterAsync(c, theirEncounter, mine, Ct))).Should().BeFalse();
        (await DmAsync(s => s.LinkEncounterAsync(other, encounter, theirs, Ct))).Should().BeFalse();
        var insert = () => _w.AsAsync(OwnerId, async () =>
        {
            await using var db = new TestDb(pg).CreateDbContext();
            db.Notes.Add(new Note
            {
                UserId = OwnerId, CampaignId = c, Title = "x", Content = "x", CreatedAt = _w.Now, UpdatedAt = _w.Now,
                SessionId = theirs,
            });
            return await db.SaveChangesAsync(Ct);
        });
        await insert.Should().ThrowAsync<DbUpdateException>();

        _w.Live.Campaigns.Should().BeEmpty();
        (await SessionOfHistoryAsync(history)).Should().BeNull();
        (await SessionOfNoteAsync(note)).Should().BeNull();
        (await LinksAsync()).Should().Be(0);
    }

    [Fact]
    public async Task An_encounter_is_linked_once_and_can_be_in_several_sessions()
    {
        var c = await _w.CampaignAsync();
        var one = (await PastAsync(c, "1", _w.Now.AddDays(-2)))!.Value;
        var two = (await PastAsync(c, "2", _w.Now.AddDays(-1)))!.Value;
        var encounter = await _w.EncounterAsync(c);
        _w.Live.Campaigns.Clear();

        (await DmAsync(s => s.LinkEncounterAsync(c, encounter, one, Ct))).Should().BeTrue();
        (await DmAsync(s => s.LinkEncounterAsync(c, encounter, one, Ct), CoDmId)).Should().BeTrue("again is fine");
        (await DmAsync(s => s.LinkEncounterAsync(c, encounter, two, Ct))).Should().BeTrue();
        (await LinksAsync()).Should().Be(2);
        (await DmAsync(s => s.LinkEncounterAsync(c, encounter, one, Ct), PlayerId)).Should().BeFalse();
        (await DmAsync(s => s.UnlinkEncounterAsync(c, encounter, one, Ct))).Should().BeTrue();
        (await DmAsync(s => s.UnlinkEncounterAsync(c, encounter, one, Ct))).Should().BeFalse();

        (await LinksAsync()).Should().Be(1);
        Announced.Should().Equal(CampaignPart.Sessions, CampaignPart.Sessions, CampaignPart.Sessions);
    }

    [Fact]
    public async Task Deleting_a_session_deletes_only_the_session_and_its_links()
    {
        var c = await _w.CampaignAsync();
        var open = await _w.RunAsync(c);
        var history = await _w.HistoryAsync(c);
        var first = await _w.NoteAsync(c);
        var second = await _w.NoteAsync(c, CoDmId);
        var roll = await _w.RollAsync(c);
        var encounter = await _w.EncounterAsync(c);
        (await DmAsync(s => s.LinkEncounterAsync(c, encounter, open.Id, Ct))).Should().BeTrue();

        (await DmAsync(s => s.DeleteAsync(c, open.Id, Ct))).Should().BeTrue();

        (await SessionOfHistoryAsync(history)).Should().BeNull();
        (await SessionOfNoteAsync(first)).Should().BeNull();
        (await SessionOfNoteAsync(second)).Should().BeNull();
        (await SessionOfLogAsync(roll)).Should().BeNull();
        (await LinksAsync()).Should().Be(0);
        await using var db = pg.NewContext();
        (await db.CampaignEncounters.CountAsync(Ct)).Should().Be(1);
    }

    [Fact]
    public async Task A_campaign_with_sessions_and_linked_rows_can_be_deleted()
    {
        var c = await _w.CampaignAsync();
        var open = await _w.RunAsync(c);
        await _w.HistoryAsync(c);
        await _w.NoteAsync(c);
        await _w.RollAsync(c);
        var encounter = await _w.EncounterAsync(c);
        (await DmAsync(s => s.LinkEncounterAsync(c, encounter, open.Id, Ct))).Should().BeTrue();

        using (pg.Session.RunAsUser(OwnerId))
        {
            await using var db = new TestDb(pg).CreateDbContext();
            (await db.Database.SqlQuery<bool>($"SELECT app_delete_campaign({c}) AS \"Value\"").SingleAsync(Ct))
                .Should().BeTrue();
        }

        await using var owner = pg.NewContext();
        (await owner.CampaignSessions.CountAsync(Ct)).Should().Be(0);
        (await owner.CampaignSessionEncounters.CountAsync(Ct)).Should().Be(0);
    }

    [Theory]
    [InlineData(PlayerId)]
    [InlineData(StrangerId)]
    public async Task The_time_of_the_last_activity_is_told_to_the_dms_only(long user)
    {
        var c = await _w.CampaignAsync();
        var open = await _w.RunAsync(c);

        var asOther = await _w.AsAsync(user, async () =>
        {
            await using var db = new TestDb(pg).CreateDbContext();
            return await db.Database
                .SqlQuery<DateTime?>($"SELECT app_session_last_activity({c}, {open.Id}) AS \"Value\"").SingleAsync(Ct);
        });

        asOther.Should().BeNull();
    }
}
