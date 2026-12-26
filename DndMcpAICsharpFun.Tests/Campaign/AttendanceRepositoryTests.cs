using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Members;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using Npgsql;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

[Collection("postgres")]
public sealed class AttendanceRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly SessionWorld _w = new(pg);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        await _w.SeedUsersAsync();
        // The database itself says whether a session was forgotten, so these sessions run at the real time.
        _w.Clock.SetUtcNow(TimeProvider.System.GetUtcNow());
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private AttendanceRepository Repo => new(new TestDb(pg), _w.Live);

    private Task<T> As<T>(long user, Func<AttendanceRepository, Task<T>> act, bool admin = false) =>
        _w.AsAsync(user, () => act(Repo), admin);

    private Task<Attendance?> ReadAsync(long campaign, long user = OwnerId) => As(user, r => r.ReadAsync(campaign, Ct));

    private Task<AttendanceResult> JoinAsync(long campaign, long session, long user, params long[] heroes) =>
        As(user, r => r.JoinAsync(campaign, session, heroes, Ct));

    private Task<AttendanceResult> PlayerAsync(long campaign, long session, long user, bool isIn, long by = OwnerId) =>
        As(by, r => r.SetPlayerAsync(campaign, session, user, isIn, Ct));

    private Task<AttendanceResult> HeroSwitchAsync(long campaign, long session, long hero, bool isIn, long by = OwnerId) =>
        As(by, r => r.SetHeroAsync(campaign, session, hero, isIn, Ct));

    private Task<IReadOnlySet<long>?> HeroIdsAsync(long campaign) => As(OwnerId, r => r.HeroIdsAsync(campaign, Ct));

    private async Task<long> HeroAsync(
        long campaign, long user, string name, HeroStanding standing = HeroStanding.Active)
    {
        await using var db = pg.NewContext();
        var hero = new Hero(0, campaign, name, _w.Now) { UserId = user, Standing = standing };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        return hero.Id;
    }

    private async Task<AttendingPerson> PersonAsync(long campaign, long user) =>
        (await ReadAsync(campaign))!.People.Single(p => p.UserId == user);

    private async Task<(int Players, int Heroes)> RowsAsync(long campaign)
    {
        await using var db = pg.NewContext();
        return (await db.CampaignSessionPlayers.CountAsync(x => x.CampaignId == campaign, Ct),
            await db.CampaignSessionHeroes.CountAsync(x => x.CampaignId == campaign, Ct));
    }

    private IEnumerable<long> Told() =>
        _w.Live.Campaigns.Where(x => x.Part == CampaignPart.Attendance).Select(x => x.CampaignId);

    [Fact]
    public async Task Only_members_and_admins_read_and_only_who_plays_writes()
    {
        var open = await _w.CampaignAsync(isPublic: true);
        var session = (await _w.RunAsync(open)).Id;
        (long User, bool Admin, bool Reads, AttendanceResult Join, AttendanceResult Set)[] rows =
        [
            (OwnerId, false, true, AttendanceResult.Saved, AttendanceResult.Saved),
            (CoDmId, false, true, AttendanceResult.Saved, AttendanceResult.Saved),
            (PlayerId, false, true, AttendanceResult.Saved, AttendanceResult.NotAllowed),
            (ViewerId, false, true, AttendanceResult.NotAllowed, AttendanceResult.NotAllowed),
            (StrangerId, false, false, AttendanceResult.NotAllowed, AttendanceResult.NotAllowed),
            (AdminId, true, true, AttendanceResult.NotAllowed, AttendanceResult.NotAllowed),
        ];

        using (new AssertionScope())
        {
            foreach (var row in rows)
            {
                var why = $"user {row.User}";
                (await As(row.User, r => r.ReadAsync(open, Ct), row.Admin) is not null).Should().Be(row.Reads, why);
                (await As(row.User, r => r.JoinAsync(open, session, [], Ct), row.Admin)).Should().Be(row.Join, why);
                (await As(row.User, r => r.SetPlayerAsync(open, session, PlayerId, true, Ct), row.Admin))
                    .Should().Be(row.Set, why);
                var seen = await _w.AsAsync(row.User, async () =>
                {
                    await using var db = new TestDb(pg).CreateDbContext();
                    return await db.CampaignSessionPlayers.CountAsync(x => x.CampaignId == open, Ct);
                }, row.Admin);
                (seen > 0).Should().Be(row.Reads, why);
            }
        }

        // Nobody writes the rows past the functions.
        var write = () => _w.AsAsync(OwnerId, async () =>
        {
            await using var db = new TestDb(pg).CreateDbContext();
            return await db.CampaignSessionPlayers.ExecuteDeleteAsync(Ct);
        });
        (await write.Should().ThrowAsync<PostgresException>()).Which.SqlState.Should().Be("42501");

        await using (var db = pg.NewContext())
            await db.Campaigns.Where(x => x.Id == open)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.ArchivedAt, _w.Now), Ct);
        (await ReadAsync(open)).Should().BeNull();
        (await JoinAsync(open, session, PlayerId)).Should().Be(AttendanceResult.NotAllowed);
        (await PlayerAsync(open, session, PlayerId, false)).Should().Be(AttendanceResult.NotAllowed);
    }

    [Fact]
    public async Task A_player_joins_only_with_their_own_active_hero()
    {
        var c = await _w.CampaignAsync();
        var elsewhere = await _w.CampaignAsync();
        var aria = await HeroAsync(c, PlayerId, "Aria");
        var bryn = await HeroAsync(c, PlayerId, "Bryn", HeroStanding.Former);
        var theirs = await HeroAsync(c, CoDmId, "Cade");
        var away = await HeroAsync(elsewhere, PlayerId, "Dara");
        var session = (await _w.RunAsync(c)).Id;
        _w.Live.Campaigns.Clear();

        (await JoinAsync(c, session, PlayerId, aria, theirs)).Should().Be(AttendanceResult.NotAllowed);
        (await JoinAsync(c, session, PlayerId, away)).Should().Be(AttendanceResult.NotAllowed);
        (await JoinAsync(c, session, PlayerId, bryn)).Should().Be(AttendanceResult.NotAllowed, "a former hero");
        (await PersonAsync(c, PlayerId)).State.Should().BeNull();
        Told().Should().BeEmpty();

        (await JoinAsync(c, session, PlayerId, aria)).Should().Be(AttendanceResult.Saved);
        (await JoinAsync(c, session, PlayerId, aria)).Should().Be(AttendanceResult.Saved);

        var player = await PersonAsync(c, PlayerId);
        player.State.Should().Be(AttendanceState.Joined);
        player.Heroes.Should().Equal(new AttendingHero(aria, "Aria", true));
        (await HeroIdsAsync(c)).Should().BeEquivalentTo([aria]);
        Told().Should().Equal(c);
        (await ReadAsync(c, PlayerId))!.People.Select(p => p.UserId).Should().Equal(OwnerId, CoDmId, PlayerId);

        (await As(PlayerId, r => r.NotTodayAsync(c, session, Ct))).Should().Be(AttendanceResult.Saved);
        (await HeroIdsAsync(c)).Should().BeEmpty();
        // Joining without the hero leaves it out.
        (await JoinAsync(c, session, PlayerId)).Should().Be(AttendanceResult.Saved);
        (await HeroIdsAsync(c)).Should().BeEmpty();
        (await JoinAsync(c, session, PlayerId, aria)).Should().Be(AttendanceResult.Saved);
        (await HeroIdsAsync(c)).Should().BeEquivalentTo([aria]);
    }

    [Fact]
    public async Task A_hero_that_died_in_the_session_is_out_of_it_until_it_is_raised()
    {
        var c = await _w.CampaignAsync();
        var aria = await HeroAsync(c, PlayerId, "Aria");
        var session = (await _w.RunAsync(c)).Id;
        (await JoinAsync(c, session, PlayerId, aria)).Should().Be(AttendanceResult.Saved);
        var places = new HeroPlaceRepository(new TestDb(pg), _w.Live);
        (await HeroIdsAsync(c)).Should().BeEquivalentTo([aria]);

        await _w.AsAsync(OwnerId, () => places.MarkAsync(c, aria, false, Ct));
        (await HeroIdsAsync(c)).Should().BeEmpty();
        (await PersonAsync(c, PlayerId)).Heroes.Should().BeEmpty();
        (await RowsAsync(c)).Heroes.Should().Be(1, "the session keeps who took part");

        await _w.AsAsync(OwnerId, () => places.MarkAsync(c, aria, true, Ct));
        (await HeroIdsAsync(c)).Should().BeEquivalentTo([aria]);
    }

    [Fact]
    public async Task Only_the_DM_brings_back_a_player_the_DM_took_out()
    {
        var c = await _w.CampaignAsync();
        var aria = await HeroAsync(c, PlayerId, "Aria");
        var session = (await _w.RunAsync(c)).Id;
        await JoinAsync(c, session, PlayerId, aria);

        (await PlayerAsync(c, session, PlayerId, false, CoDmId)).Should().Be(AttendanceResult.Saved);
        (await JoinAsync(c, session, PlayerId, aria)).Should().Be(AttendanceResult.TakenOut);
        (await As(PlayerId, r => r.NotTodayAsync(c, session, Ct))).Should().Be(AttendanceResult.TakenOut);
        (await HeroIdsAsync(c)).Should().BeEmpty();

        (await PlayerAsync(c, session, PlayerId, true)).Should().Be(AttendanceResult.Saved);
        (await HeroIdsAsync(c)).Should().BeEquivalentTo([aria]);
        (await JoinAsync(c, session, PlayerId, aria)).Should().Be(AttendanceResult.Saved);
    }

    [Fact]
    public async Task The_DM_puts_in_a_person_with_their_heroes_or_one_hero_with_its_owner()
    {
        var c = await _w.CampaignAsync();
        var aria = await HeroAsync(c, PlayerId, "Aria");
        var bryn = await HeroAsync(c, PlayerId, "Bryn", HeroStanding.Former);
        var session = (await _w.RunAsync(c)).Id;

        (await PlayerAsync(c, session, ViewerId, true)).Should().Be(AttendanceResult.NotAllowed);
        (await PlayerAsync(c, session, PlayerId, true)).Should().Be(AttendanceResult.Saved);
        (await HeroIdsAsync(c)).Should().BeEquivalentTo([aria]);
        (await HeroSwitchAsync(c, session, bryn, true)).Should().Be(AttendanceResult.NotAllowed, "a former hero");

        // A hero switched off stays off when the person is put in again.
        (await HeroSwitchAsync(c, session, aria, false)).Should().Be(AttendanceResult.Saved);
        _w.Live.Campaigns.Clear();
        (await PlayerAsync(c, session, PlayerId, true)).Should().Be(AttendanceResult.Saved);
        (await HeroSwitchAsync(c, session, aria, false)).Should().Be(AttendanceResult.Saved);
        (await HeroIdsAsync(c)).Should().BeEmpty();
        Told().Should().BeEmpty();

        await PlayerAsync(c, session, PlayerId, false);
        (await HeroSwitchAsync(c, session, aria, true, PlayerId)).Should().Be(AttendanceResult.NotAllowed);
        (await HeroSwitchAsync(c, session, aria, true)).Should().Be(AttendanceResult.Saved);
        (await PersonAsync(c, PlayerId)).State.Should().Be(AttendanceState.Joined);
        (await HeroIdsAsync(c)).Should().BeEquivalentTo([aria]);
    }

    [Fact]
    public async Task Joining_another_campaign_leaves_the_first_and_tells_both()
    {
        var first = await _w.CampaignAsync();
        var second = await _w.CampaignAsync();
        var aria = await HeroAsync(first, PlayerId, "Aria");
        var one = (await _w.RunAsync(first)).Id;
        var two = (await _w.RunAsync(second, CoDmId)).Id;
        // The Owner ran the first, the Co-DM the second.
        (await PersonAsync(first, OwnerId)).State.Should().Be(AttendanceState.Joined);
        await JoinAsync(first, one, PlayerId, aria);
        _w.Live.Campaigns.Clear();

        (await JoinAsync(second, two, PlayerId)).Should().Be(AttendanceResult.Saved);

        Told().Should().BeEquivalentTo([first, second]);
        (await PersonAsync(first, PlayerId)).State.Should().Be(AttendanceState.Left);
        (await HeroIdsAsync(first)).Should().BeEmpty();

        // The DM too is in one campaign only.
        _w.Live.Campaigns.Clear();
        await _w.RunAsync(second);
        Told().Should().BeEquivalentTo([first, second]);
        (await PersonAsync(first, OwnerId)).State.Should().Be(AttendanceState.Left);
    }

    [Fact]
    public async Task Running_puts_the_DM_in_with_their_heroes_and_keeps_their_choice_when_run_again()
    {
        var c = await _w.CampaignAsync();
        var mine = await HeroAsync(c, OwnerId, "Mine");
        await HeroAsync(c, OwnerId, "Other", HeroStanding.Former);
        var session = (await _w.RunAsync(c)).Id;

        (await HeroIdsAsync(c)).Should().BeEquivalentTo([mine]);
        await HeroSwitchAsync(c, session, mine, false);
        _w.Live.Campaigns.Clear();
        await _w.RunAsync(c);

        (await HeroIdsAsync(c)).Should().BeEmpty();
        Told().Should().BeEmpty();
        (await PersonAsync(c, CoDmId)).State.Should().BeNull();
    }

    [Fact]
    public async Task The_next_session_starts_empty_and_a_forgotten_one_takes_nobody()
    {
        var c = await _w.CampaignAsync();
        var aria = await HeroAsync(c, PlayerId, "Aria");
        var first = (await _w.RunAsync(c)).Id;
        await JoinAsync(c, first, PlayerId, aria);
        await _w.AsAsync(OwnerId, () => _w.Sessions.EndAsync(c, first, 0, 0, Ct));

        (await ReadAsync(c)).Should().BeNull();
        (await HeroIdsAsync(c)).Should().BeNull("without a session all heroes play");

        var second = (await _w.RunAsync(c)).Id;
        (await PersonAsync(c, PlayerId)).State.Should().BeNull();
        (await JoinAsync(c, first, PlayerId, aria)).Should().Be(AttendanceResult.SessionGone);

        await using (var db = pg.NewContext())
            await db.CampaignSessions.Where(x => x.Id == second)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.StartedAt, _w.Now.AddHours(-13)), Ct);

        (await ReadAsync(c, PlayerId)).Should().BeNull();
        (await HeroIdsAsync(c)).Should().BeNull();
        (await JoinAsync(c, second, PlayerId, aria)).Should().Be(AttendanceResult.SessionGone);
        (await PlayerAsync(c, second, PlayerId, true)).Should().Be(AttendanceResult.SessionGone);
        (await HeroSwitchAsync(c, second, aria, true)).Should().Be(AttendanceResult.SessionGone);
    }

    [Fact]
    public async Task A_hero_that_moves_and_a_member_who_goes_leave_the_session()
    {
        var c = await _w.CampaignAsync();
        var moved = await HeroAsync(c, CoDmId, "Moved");
        var given = await HeroAsync(c, OwnerId, "Given");
        await HeroAsync(c, PlayerId, "Aria");
        var session = (await _w.RunAsync(c)).Id;
        await PlayerAsync(c, session, CoDmId, true);
        await PlayerAsync(c, session, PlayerId, true);

        var heroes = new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate);
        (await _w.AsAsync(CoDmId, () => heroes.MoveOutAsync(moved, CoDmId))).Should().Be(MoveResult.Moved);
        using (pg.Session.EnterSystemMode("test: a hero changes hands"))
        {
            await using var db = new TestDb(pg).CreateDbContext();
            await db.Heroes.Where(x => x.Id == given).ExecuteUpdateAsync(s => s.SetProperty(x => x.UserId, CoDmId), Ct);
        }

        (await RowsAsync(c)).Should().Be((3, 1));

        var members = new CampaignMemberService(new TestDb(pg), pg.Gate);
        (await _w.AsAsync(OwnerId, () => members.ChangeRoleAsync(c, OwnerId, PlayerId, CampaignRole.Viewer, Ct)))
            .Should().BeTrue();
        (await RowsAsync(c)).Should().Be((2, 0));
        (await _w.AsAsync(OwnerId, () => members.RemoveAsync(c, OwnerId, CoDmId, Ct))).Should().BeTrue();
        (await RowsAsync(c)).Should().Be((1, 0));

        // An ended session keeps who took part.
        await _w.AsAsync(OwnerId, () => _w.Sessions.EndAsync(c, session, 0, 0, Ct));
        var aria = await HeroAsync(c, OwnerId, "Late");
        var next = (await _w.RunAsync(c)).Id;
        await _w.AsAsync(OwnerId, () => _w.Sessions.EndAsync(c, next, 0, 0, Ct));
        await _w.AsAsync(OwnerId, () => heroes.MoveOutAsync(aria, OwnerId));
        await using var after = pg.NewContext();
        (await after.CampaignSessionHeroes.CountAsync(x => x.HeroId == aria, Ct)).Should().Be(1);
    }
}