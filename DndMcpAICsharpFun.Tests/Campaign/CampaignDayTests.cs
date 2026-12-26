using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Days;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

[Collection("postgres")]
public sealed class CampaignDayTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly SessionWorld _w = new(pg);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => await _w.SeedUsersAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private Task<DayResult> MoveAsync(long campaign, int expected, int days, long user = OwnerId, bool admin = false) =>
        _w.AsAsync(user, () => new CampaignDayRepository(new TestDb(pg), _w.Live).MoveAsync(campaign, expected, days, Ct),
            admin);

    private Task<EndResult> EndAsync(long campaign, long session, int days, int expected) =>
        _w.AsAsync(OwnerId, () => _w.Sessions.EndAsync(campaign, session, days, expected, Ct));

    private async Task<int> DayAsync(long campaign)
    {
        await using var db = pg.NewContext();
        return (await db.Campaigns.SingleAsync(c => c.Id == campaign, Ct)).Day;
    }

    private async Task<CampaignSession> SessionAsync(long id)
    {
        await using var db = pg.NewContext();
        return await db.CampaignSessions.SingleAsync(s => s.Id == id, Ct);
    }

    [Fact]
    public async Task Only_the_owner_and_co_dms_of_a_live_campaign_move_the_day()
    {
        var live = await _w.CampaignAsync(isPublic: true);
        var archived = await _w.CampaignAsync(archived: true);

        using var scope = new AssertionScope();
        foreach (var (user, admin, campaign, expected) in new[]
                 {
                     (PlayerId, false, live, DayResult.NotAllowed), (ViewerId, false, live, DayResult.NotAllowed),
                     (StrangerId, false, live, DayResult.NotAllowed), (AdminId, true, live, DayResult.NotAllowed),
                     (OwnerId, false, archived, DayResult.NotAllowed), (CoDmId, false, archived, DayResult.NotAllowed),
                     (OwnerId, false, live, DayResult.Moved),
                 })
            (await MoveAsync(campaign, 1, 1, user, admin)).Should().Be(expected, "user {0} in campaign {1}", user, campaign);

        (await MoveAsync(live, 2, 1, CoDmId)).Should().Be(DayResult.Moved);
        (await DayAsync(live)).Should().Be(3);
        (await DayAsync(archived)).Should().Be(1);
    }

    [Fact]
    public async Task A_second_press_is_stale_and_the_day_never_goes_below_1()
    {
        var c = await _w.CampaignAsync();

        (await MoveAsync(c, 1, 11)).Should().Be(DayResult.Moved);
        (await MoveAsync(c, 1, 1, CoDmId)).Should().Be(DayResult.Stale);
        (await MoveAsync(c, 12, -12)).Should().Be(DayResult.OutOfRange);
        (await MoveAsync(c, 12, -11)).Should().Be(DayResult.Moved);

        (await DayAsync(c)).Should().Be(1);
        _w.Live.Campaigns.Select(x => x.Part).Should().Equal(CampaignPart.Day, CampaignPart.Day);
        await using var db = pg.NewContext();
        (await db.CampaignLogEntries.CountAsync(e => e.CampaignId == c && e.Kind == CampaignLogKind.Day, Ct))
            .Should().Be(2);
    }

    [Fact]
    public async Task Ending_with_days_is_all_or_nothing_and_the_session_keeps_its_days()
    {
        var c = await _w.CampaignAsync();
        await MoveAsync(c, 1, 11);
        var session = await _w.RunAsync(c);

        (await EndAsync(c, session.Id, days: 4, expected: 9)).Should().Be(EndResult.Stale);
        (await SessionAsync(session.Id)).EndedAt.Should().BeNull();

        (await EndAsync(c, session.Id, days: 3, expected: 12)).Should().Be(EndResult.Ended);
        // Ended already, as by a second press: the day must not move again.
        (await EndAsync(c, session.Id, days: 3, expected: 15)).Should().Be(EndResult.NotEnded);
        await MoveAsync(c, 15, 5); // a correction after the end

        (await DayAsync(c)).Should().Be(20);
        var ended = await SessionAsync(session.Id);
        (ended.FirstDay, ended.LastDay).Should().Be((12, 15));
    }

    [Fact]
    public async Task A_forgotten_session_ends_on_the_day_of_its_last_move()
    {
        var c = await _w.CampaignAsync();
        // The database stamps and files the log with its own clock, so the test's clock starts from the real one.
        _w.Clock.SetUtcNow(DateTimeOffset.UtcNow);
        var first = await _w.RunAsync(c);
        await MoveAsync(c, 1, 2);
        var open = await _w.AsAsync(OwnerId, () => _w.Sessions.OpenAsync(c, Ct));
        (open!.FirstDay, open.LastDay).Should().Be((1, 3), "the last day of an open session is the campaign's");

        // A week later the day is another one, without a line in the forgotten session.
        _w.Clock.Advance(TimeSpan.FromDays(7));
        await using (var db = pg.NewContext())
            await db.Campaigns.Where(x => x.Id == c).ExecuteUpdateAsync(s => s.SetProperty(x => x.Day, 7), Ct);
        var next = await _w.RunAsync(c);

        next.Id.Should().NotBe(first.Id);
        (await SessionAsync(first.Id)).LastDay.Should().Be(3);
    }

    [Fact]
    public async Task The_journal_says_who_moved_the_day_but_not_to_a_watcher()
    {
        var c = await _w.CampaignAsync(isPublic: true);
        _w.Clock.SetUtcNow(DateTimeOffset.UtcNow);
        var session = await _w.RunAsync(c);
        await MoveAsync(c, 1, 3, CoDmId);
        var journal = new SessionJournal(new TestDb(pg), pg.Gate);

        async Task<string?> LineAsync(long user) =>
            (await _w.AsAsync(user, () => journal.ReadAsync(user, c, session.Id, Ct)))!
            .Single(i => i.Kind == JournalKind.Day).Detail;

        (await LineAsync(PlayerId)).Should().Be($"user{CoDmId} moved it from 1 to 4");
        (await LineAsync(StrangerId)).Should().Be("Moved from 1 to 4");
        using var scope = new AssertionScope();
        DayText.Days(null, 4).Should().BeNull();
        DayText.Days(12, 12).Should().Be("Day 12");
        DayText.Days(12, 15).Should().Be("Days 12 to 15");
    }
}