using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

[Collection("postgres")]
public sealed class SessionJournalTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly SessionWorld _w = new(pg);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => await _w.SeedUsersAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private Task<IReadOnlyList<JournalItem>?> ReadAsync(long user, long campaign, long session, bool admin = false) =>
        _w.AsAsync(user, () => new SessionJournal(new TestDb(pg), pg.Gate).ReadAsync(user, campaign, session, Ct), admin);

    private sealed record Evening(
        long Campaign, long Session, long Encounter, long HiddenRoll, long Roll, long PlayerNote, long DmNote, long Fight,
        long Rating, long History);

    /// <summary>One of everything, a minute apart, in the order of the record's members.</summary>
    private async Task<Evening> EveningAsync()
    {
        var c = await _w.CampaignAsync();
        var session = (await _w.RunAsync(c)).Id;
        void Later() => _w.Clock.Advance(TimeSpan.FromMinutes(1));

        Later();
        var encounter = await _w.EncounterAsync(c);
        await _w.AsAsync(OwnerId, () => _w.Sessions.LinkEncounterAsync(c, encounter, session, Ct));
        Later();
        var hidden = await _w.RollAsync(c, hidden: true, label: "Secret");
        Later();
        var roll = await _w.RollAsync(c, face: 17);
        Later();
        var playerNote = await _w.NoteAsync(c, PlayerId, "The innkeeper lies");
        Later();
        var dmNote = await _w.NoteAsync(c, OwnerId, "He is the lich");
        Later();
        var fight = await _w.AsAsync(OwnerId, () => _w.Log.AddCombatAsync(
            OwnerId, c, new CombatLogPayload("Bridge", "2024", 2, [new("Aria", true, 10, 5, 9)]), null));
        Later();
        var rating = await _w.AsAsync(OwnerId, () => _w.Log.AddEncounterAsync(
            OwnerId, c, new EncounterLogPayload("Deadly", 100, 200, [3], [new("mm.wolf", "Wolf", 0.25, 50)], true, null),
            "Wolves", hidden: false));
        Later();
        var history = await _w.HistoryAsync(c, "The broken bridge");
        return new Evening(c, session, encounter, hidden, roll, playerNote, dmNote, fight, rating, history);
    }

    private static IEnumerable<(JournalKind, long)> Keys(IReadOnlyList<JournalItem>? items) =>
        items!.Select(i => (i.Kind, i.Id));

    [Fact]
    public async Task The_dm_reads_everything_but_others_notes_in_the_order_it_happened()
    {
        var e = await EveningAsync();
        var start = (await _w.AsAsync(OwnerId, () => _w.Sessions.OpenAsync(e.Campaign, Ct)))!.StartedAt;
        DateTime At(int minute) => start.AddMinutes(minute);

        var items = await ReadAsync(OwnerId, e.Campaign, e.Session);

        items.Should().Equal(
            new JournalItem(JournalKind.Encounter, e.Encounter, At(1), "Ambush", "Hard · 3× Goblin"),
            new JournalItem(JournalKind.Roll, e.HiddenRoll, At(2), "Secret", "d20 → [12] = 12"),
            new JournalItem(JournalKind.Roll, e.Roll, At(3), "Aria", "d20 → [17] = 17"),
            new JournalItem(JournalKind.Note, e.DmNote, At(5), "He is the lich", null),
            new JournalItem(JournalKind.Fight, e.Fight, At(6), "Bridge", "2 rounds · 1 combatant"),
            new JournalItem(JournalKind.SavedEncounterRating, e.Rating, At(7), "Wolves", "Deadly · Wolf"),
            new JournalItem(JournalKind.History, e.History, At(8), "The broken bridge", null));
    }

    [Fact]
    public async Task Players_and_viewers_get_no_hidden_entry_no_others_note_and_no_encounter()
    {
        var e = await EveningAsync();

        foreach (var user in new[] { PlayerId, ViewerId })
        {
            var items = await ReadAsync(user, e.Campaign, e.Session);

            var expected = new List<(JournalKind, long)> { (JournalKind.Roll, e.Roll) };
            if (user == PlayerId) expected.Add((JournalKind.Note, e.PlayerNote));
            expected.AddRange(
            [
                (JournalKind.Fight, e.Fight), (JournalKind.SavedEncounterRating, e.Rating), (JournalKind.History, e.History),
            ]);
            Keys(items).Should().Equal(expected, $"that is what user {user} reads");
        }
    }

    [Fact]
    public async Task An_admin_reads_no_note_and_no_encounter()
    {
        var e = await EveningAsync();

        var items = await ReadAsync(AdminId, e.Campaign, e.Session, admin: true);

        items!.Select(i => i.Kind).Should().NotContain([JournalKind.Note, JournalKind.Encounter]);
        items!.Select(i => i.Id).Should().Contain(e.HiddenRoll);
    }

    [Fact]
    public async Task A_session_that_is_gone_or_not_readable_reads_as_null()
    {
        var e = await EveningAsync();
        var other = await _w.CampaignAsync();

        (await ReadAsync(StrangerId, e.Campaign, e.Session)).Should().BeNull();
        (await ReadAsync(OwnerId, other, e.Session)).Should().BeNull("it is another campaign's");
        (await _w.AsAsync(OwnerId, () => _w.Sessions.DeleteAsync(e.Campaign, e.Session, Ct))).Should().BeTrue();
        (await ReadAsync(OwnerId, e.Campaign, e.Session)).Should().BeNull();
    }

    [Fact]
    public async Task Rows_of_the_same_moment_are_ordered_by_kind_then_id_and_a_broken_log_entry_is_left_out()
    {
        var c = await _w.CampaignAsync();
        var session = (await _w.RunAsync(c)).Id;
        var second = await _w.RollAsync(c);
        var third = await _w.RollAsync(c);
        var history = await _w.HistoryAsync(c);
        await using (var db = pg.NewContext())
        {
            db.CampaignLogEntries.Add(new CampaignLogEntry
            {
                CampaignId = c,
                UserId = OwnerId,
                Kind = CampaignLogKind.Roll,
                CreatedAt = _w.Now,
                PayloadJson = "{broken",
                SessionId = session,
            });
            await db.SaveChangesAsync(Ct);
        }

        var items = await ReadAsync(OwnerId, c, session);

        Keys(items).Should().Equal((JournalKind.History, history), (JournalKind.Roll, second), (JournalKind.Roll, third));
    }

    [Fact]
    public async Task A_rest_is_a_row_of_the_session_it_was_taken_in()
    {
        var c = await _w.CampaignAsync();
        var session = (await _w.RunAsync(c)).Id;
        long id;
        await using (var db = pg.NewContext())
        {
            var entry = new CampaignLogEntry
            {
                CampaignId = c,
                UserId = OwnerId,
                Kind = CampaignLogKind.Rest,
                CreatedAt = _w.Now,
                PayloadJson = RestLog.Write(new RestLogPayload(RestKind.Long, [new(1, "Alda", null)])),
            };
            db.CampaignLogEntries.Add(entry);
            await db.SaveChangesAsync(Ct);
            id = entry.Id;
        }

        var items = await ReadAsync(ViewerId, c, session);

        items.Should().Equal(new JournalItem(JournalKind.Rest, id, _w.Now, "Long rest", "Alda"));
    }

    [Fact]
    public async Task A_2024_encounter_in_the_journal_shows_todays_rating()
    {
        var c = await _w.CampaignAsync();
        var session = (await _w.RunAsync(c)).Id;
        var encounter = await _w.EncounterAsync(c);
        // 150 XP for four level 3 heroes is within the Low budget (600), whatever the row says.
        await using (var db = pg.NewContext())
            await db.CampaignEncounters.Where(e => e.Id == encounter).ExecuteUpdateAsync(
                s => s.SetProperty(e => e.Edition, DndVersion.Edition2024)
                    .SetProperty(e => e.PartyLevels, new List<int> { 3, 3, 3, 3 })
                    .SetProperty(e => e.TotalXp, 150), Ct);
        await _w.AsAsync(OwnerId, () => _w.Sessions.LinkEncounterAsync(c, encounter, session, Ct));

        var item = (await ReadAsync(OwnerId, c, session))!.Single(i => i.Kind == JournalKind.Encounter);

        item.Detail.Should().StartWith("Low");
    }
}