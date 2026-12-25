using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

using Npgsql;

using NSubstitute;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>Which hero a person plays: one active hero each, a change the DM allows, and dead or alive.</summary>
[Collection("postgres")]
public sealed class HeroPlaceRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly SessionWorld _w = new(pg);
    private long _campaign;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        await _w.SeedUsersAsync();
        _campaign = await _w.CampaignAsync();
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private HeroPlaceRepository Places => new(new TestDb(pg), _w.Live);

    private HeroRepository Heroes => new(new TestDb(pg), TimeProvider.System, pg.Gate);

    private Task<T> AsAsync<T>(long user, Func<Task<T>> act) => _w.AsAsync(user, act);

    private Task<HeroPlace> PlaceAsync(long user) => AsAsync(user, () => Places.PlaceAsync(_campaign, Ct));

    private Task<HeroChangeResult> ChangeAsync(long user, long hero) =>
        AsAsync(user, () => Places.ChangeAsync(_campaign, hero, Ct));

    /// <summary>The answer to the request as it stands.</summary>
    private async Task<HeroChangeResult> AnswerAsync(long dm, long user, bool allow)
    {
        long hero;
        await using (var db = pg.NewContext())
            hero = await db.HeroRequests.Where(r => r.CampaignId == _campaign && r.UserId == user)
                .Select(r => r.HeroId).FirstOrDefaultAsync(Ct);
        return await AsAsync(dm, () => Places.AnswerAsync(_campaign, user, hero, allow, Ct));
    }

    /// <summary>
    /// Holds the campaign's or a user's lock in a transaction of its own, starts <paramref name="act"/>, waits until the
    /// database says it waits for the lock, runs <paramref name="meanwhile"/> in the holding transaction and commits.
    /// </summary>
    private async Task<T> WhileHeldAsync<T>(int kind, long id, Func<Task<T>> act, string? meanwhile = null)
    {
        await using var holder = new NpgsqlConnection(pg.OwnerConnectionString);
        await holder.OpenAsync(Ct);
        await using var tx = await holder.BeginTransactionAsync(Ct);
        await RunAsync($"SELECT pg_advisory_xact_lock({kind}, {id})");
        var waiting = Task.Run(act, Ct);
        await using var watch = new NpgsqlConnection(pg.OwnerConnectionString);
        await watch.OpenAsync(Ct);
        await using var asks = new NpgsqlCommand(
            $"""
             SELECT EXISTS (SELECT 1 FROM pg_locks WHERE locktype = 'advisory' AND NOT granted AND classid = {kind}
                 AND objid = {id} AND database = (SELECT oid FROM pg_database WHERE datname = current_database()))
             """, watch);
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        while (!(bool)(await asks.ExecuteScalarAsync(limit.Token))!)
        {
            waiting.IsCompleted.Should().BeFalse("it has to wait for the lock ({0}, {1})", kind, id);
            await Task.Yield();
        }

        if (meanwhile is not null) await RunAsync(meanwhile);
        await tx.CommitAsync(Ct);
        return await waiting;

        async Task RunAsync(string sql)
        {
            await using var command = new NpgsqlCommand(sql, holder, tx);
            await command.ExecuteNonQueryAsync(Ct);
        }
    }

    private async Task<bool> ExistsAsync(long hero)
    {
        await using var db = pg.NewContext();
        return await db.Heroes.AnyAsync(h => h.Id == hero, Ct);
    }

    private sealed class Lates : IFightLateHeroes
    {
        public List<long> Heroes { get; } = [];

        public Task AddAsync(long campaignId, IReadOnlyCollection<long> heroIds)
        {
            Heroes.AddRange(heroIds);
            return Task.CompletedTask;
        }
    }

    [Fact]
    public async Task A_dead_hero_is_not_deleted_by_its_player_during_a_fight()
    {
        var aria = await HeroAsync(PlayerId);
        await MarkAsync(aria, false);
        await RunningFightAsync();

        var result = await AsAsync(PlayerId, () => Heroes.DeleteAsync(aria, PlayerId));

        result.Should().Be(HeroDeleteResult.DeadInFight);
        (await ExistsAsync(aria)).Should().BeTrue();
        (await PlaceAsync(PlayerId)).Should().Be(HeroPlace.AfterFight);
        await using (var db = pg.NewContext())
            (await db.HeroSnapshots.CountAsync(s => s.HeroId == aria, Ct)).Should().Be(1);

        await EndFightsAsync();
        (await AsAsync(PlayerId, () => Heroes.DeleteAsync(aria, PlayerId))).Should().Be(HeroDeleteResult.Done);
        (await ExistsAsync(aria)).Should().BeFalse();
    }

    [Fact]
    public async Task Nothing_changes_who_plays_in_an_archived_campaign()
    {
        var aria = await HeroAsync(PlayerId);
        var old = await HeroAsync(PlayerId, standing: HeroStanding.Former);
        var borin = await HeroAsync(PlayerId, practice: true, name: "Borin");
        (await ChangeAsync(PlayerId, borin)).Should().Be(HeroChangeResult.Asked);
        await using (var db = pg.NewContext())
            await db.Campaigns.Where(c => c.Id == _campaign)
                .ExecuteUpdateAsync(u => u.SetProperty(c => c.ArchivedAt, DateTime.UtcNow), Ct);

        using var scope = new AssertionScope();
        (await PlaceAsync(PlayerId)).Should().Be(HeroPlace.None);
        (await ChangeAsync(PlayerId, old)).Should().Be(HeroChangeResult.NotAllowed, "change");
        (await AsAsync(PlayerId, () => Places.CancelAsync(_campaign, Ct))).Should().BeFalse("cancel");
        (await AnswerAsync(OwnerId, PlayerId, true)).Should().Be(HeroChangeResult.NotAllowed, "answer");
        (await AsAsync(OwnerId, () => Places.RequestsAsync(_campaign, Ct))).Should().BeEmpty("requests");
        (await MarkAsync(aria, false)).Should().Be(HeroChangeResult.NotAllowed, "mark");
        (await AsAsync(OwnerId, () => Places.ActivateAsync(_campaign, old, Ct)))
            .Should().Be(HeroChangeResult.NotAllowed, "activate");
        (await StandingAsync(aria)).Should().Be(HeroStanding.Active);
    }

    [Fact]
    public async Task An_answer_holds_only_for_the_hero_the_DM_was_shown()
    {
        var aria = await HeroAsync(PlayerId);
        var borin = await HeroAsync(PlayerId, practice: true, name: "Borin");
        var cora = await HeroAsync(PlayerId, practice: true, name: "Cora");
        await ChangeAsync(PlayerId, borin);
        var shown = (await AsAsync(OwnerId, () => Places.RequestsAsync(_campaign, Ct))).Single().HeroId;
        await ChangeAsync(PlayerId, cora);

        foreach (var allow in new[] { true, false })
            (await AsAsync(OwnerId, () => Places.AnswerAsync(_campaign, PlayerId, shown, allow, Ct)))
                .Should().Be(HeroChangeResult.Gone, "allow = {0}", allow);

        (await StandingAsync(aria)).Should().Be(HeroStanding.Active);
        var request = await AsAsync(PlayerId, () => Places.OwnRequestAsync(_campaign, PlayerId, Ct));
        (request!.HeroId, request.State).Should().Be((cora, HeroRequestState.Open));
    }

    [Fact]
    public async Task A_caller_who_loses_the_role_while_waiting_is_refused()
    {
        await HeroAsync(PlayerId);
        var borin = await HeroAsync(PlayerId, practice: true, name: "Borin");
        var member = $"""
            FROM "CampaignMembers" WHERE "CampaignId" = {_campaign} AND "UserId" =
            """;

        var demoted = await WhileHeldAsync(7007, _campaign, () => ChangeAsync(PlayerId, borin),
            $"""UPDATE "CampaignMembers" SET "Role" = 'Viewer' WHERE "CampaignId" = {_campaign} AND "UserId" = {PlayerId}""");
        demoted.Should().Be(HeroChangeResult.NotAllowed);
        await using (var db = pg.NewContext())
            (await db.HeroRequests.CountAsync(Ct)).Should().Be(0);

        await using (var db = pg.NewContext())
            await db.CampaignMembers.Where(m => m.CampaignId == _campaign && m.UserId == PlayerId)
                .ExecuteUpdateAsync(u => u.SetProperty(m => m.Role, CampaignRole.Player), Ct);
        (await ChangeAsync(PlayerId, borin)).Should().Be(HeroChangeResult.Asked);
        var answer = await WhileHeldAsync(7007, _campaign,
            () => AsAsync(CoDmId, () => Places.AnswerAsync(_campaign, PlayerId, borin, true, Ct)), $"DELETE {member} {CoDmId}");
        answer.Should().Be(HeroChangeResult.NotAllowed);
        (await StandingAsync(borin)).Should().Be(HeroStanding.Active, "a practice hero is always active");
        (await RowAsync(borin)).CampaignId.Should().BeNull();

        var removed = await WhileHeldAsync(7007, _campaign, () => ChangeAsync(PlayerId, borin), $"DELETE {member} {PlayerId}");
        removed.Should().Be(HeroChangeResult.NotAllowed);
    }

    [Fact]
    public async Task The_DM_cannot_put_into_the_session_a_hero_replaced_while_waiting()
    {
        var aria = await HeroAsync(PlayerId);
        var session = await _w.AsAsync(OwnerId, async () =>
            (await new SessionRepository(new TestDb(pg), TimeProvider.System, pg.Gate).RunAsync(OwnerId, _campaign, Ct))!);
        var attendance = new AttendanceRepository(new TestDb(pg));

        var result = await WhileHeldAsync(7006, PlayerId,
            () => AsAsync(OwnerId, () => attendance.SetHeroAsync(_campaign, session.Id, aria, true, Ct)),
            $"""UPDATE "Heroes" SET "Standing" = 'Former' WHERE "Id" = {aria}""");

        result.Should().Be(AttendanceResult.NotAllowed);
        await using var db = pg.NewContext();
        (await db.CampaignSessionHeroes.CountAsync(Ct)).Should().Be(0);
    }

    [Fact]
    public async Task The_DM_cannot_put_into_the_session_a_hero_returned_while_waiting()
    {
        var aria = await HeroAsync(PlayerId);
        var session = await _w.AsAsync(OwnerId, async () =>
            (await new SessionRepository(new TestDb(pg), TimeProvider.System, pg.Gate).RunAsync(OwnerId, _campaign, Ct))!);
        var attendance = new AttendanceRepository(new TestDb(pg));

        var result = await WhileHeldAsync(7006, PlayerId,
            () => AsAsync(OwnerId, () => attendance.SetHeroAsync(_campaign, session.Id, aria, true, Ct)),
            ReturnedSql(aria));

        result.Should().Be(AttendanceResult.NotAllowed);
        await using var db = pg.NewContext();
        (await db.CampaignSessionHeroes.CountAsync(Ct)).Should().Be(0);
    }

    [Fact]
    public async Task A_hero_on_its_way_home_is_not_put_into_the_session()
    {
        var session = await _w.AsAsync(OwnerId, async () =>
            (await new SessionRepository(new TestDb(pg), TimeProvider.System, pg.Gate).RunAsync(OwnerId, _campaign, Ct))!);
        var attendance = new AttendanceRepository(new TestDb(pg));
        (string Call, Func<long, Task<AttendanceResult>> Act)[] calls =
        [
            ("the DM puts the hero in",
                hero => AsAsync(OwnerId, () => attendance.SetHeroAsync(_campaign, session.Id, hero, true, Ct))),
            ("the DM puts the player in",
                _ => AsAsync(OwnerId, () => attendance.SetPlayerAsync(_campaign, session.Id, PlayerId, true, Ct))),
            ("the player joins",
                hero => AsAsync(PlayerId, () => attendance.JoinAsync(_campaign, session.Id, [hero], Ct))),
        ];

        foreach (var (call, act) in calls)
        {
            await using (var clear = pg.NewContext())
                await clear.CampaignSessionPlayers.ExecuteDeleteAsync(Ct);
            var hero = await HeroAsync(PlayerId, name: call);

            await WhileReturningAsync(hero, () => act(hero));

            await using var db = pg.NewContext();
            (await db.CampaignSessionHeroes.CountAsync(h => h.HeroId == hero, Ct)).Should().Be(0, call);
        }
    }

    /// <summary>What returning a hero to its player does, without the campaign's lock.</summary>
    private static string ReturnedSql(long hero) =>
        $"SELECT set_config('app.mode', 'system', true); SELECT app_release_hero({hero})";

    /// <summary>
    /// Takes the hero out of the campaign in a transaction of its own, starts <paramref name="act"/> before it is
    /// committed, and commits once the call waits for the hero's row or has finished without waiting.
    /// </summary>
    private async Task WhileReturningAsync(long hero, Func<Task> act)
    {
        await using var holder = new NpgsqlConnection(pg.OwnerConnectionString);
        await holder.OpenAsync(Ct);
        await using var tx = await holder.BeginTransactionAsync(Ct);
        await using (var command = new NpgsqlCommand(ReturnedSql(hero), holder, tx))
            await command.ExecuteNonQueryAsync(Ct);
        var waiting = Task.Run(act, Ct);
        await using var watch = new NpgsqlConnection(pg.OwnerConnectionString);
        await watch.OpenAsync(Ct);
        await using var asks = new NpgsqlCommand(
            """
            SELECT EXISTS (SELECT 1 FROM pg_stat_activity
                            WHERE datname = current_database() AND wait_event_type = 'Lock')
            """, watch);
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        while (!waiting.IsCompleted && !(bool)(await asks.ExecuteScalarAsync(limit.Token))!)
            await Task.Yield();

        await tx.CommitAsync(Ct);
        await waiting;
    }

    [Fact]
    public async Task A_fight_does_not_start_while_the_campaigns_heroes_are_changed()
    {
        var fight = await WhileHeldAsync(7007, _campaign, RunningFightAsync);

        fight.Should().BePositive();
    }

    [Fact]
    public async Task A_request_for_a_hero_marked_dead_is_dropped()
    {
        await HeroAsync(PlayerId);
        var old = await HeroAsync(PlayerId, standing: HeroStanding.Former, name: "Old");
        (await ChangeAsync(PlayerId, old)).Should().Be(HeroChangeResult.Asked);

        (await MarkAsync(old, false)).Should().Be(HeroChangeResult.Changed);

        (await AsAsync(PlayerId, () => Places.OwnRequestAsync(_campaign, PlayerId, Ct))).Should().BeNull();
    }

    [Fact]
    public async Task Deleting_a_practice_hero_that_was_asked_for_tells_the_campaign()
    {
        await HeroAsync(PlayerId);
        var borin = await HeroAsync(PlayerId, practice: true, name: "Borin");
        await ChangeAsync(PlayerId, borin);
        _w.Live.Campaigns.Clear();
        var heroes = new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate, _w.Live);

        await AsAsync(PlayerId, () => heroes.DeleteAsync(borin, PlayerId));

        _w.Live.Campaigns.Should().ContainSingle(c => c.CampaignId == _campaign && c.Part == CampaignPart.Party);
    }

    [Fact]
    public async Task A_hero_moved_or_copied_in_during_the_session_is_told_to_the_fight()
    {
        var session = await _w.AsAsync(OwnerId, async () =>
            (await new SessionRepository(new TestDb(pg), TimeProvider.System, pg.Gate).RunAsync(OwnerId, _campaign, Ct))!);
        await AsAsync(PlayerId, () => new AttendanceRepository(new TestDb(pg)).JoinAsync(_campaign, session.Id, [], Ct));
        var borin = await HeroAsync(PlayerId, practice: true, name: "Borin");
        var lates = new Lates();
        var heroes = new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate, late: lates);

        (await AsAsync(PlayerId, () => heroes.MoveToCampaignAsync(borin, _campaign, PlayerId))).Should().Be(MoveResult.Moved);
        lates.Heroes.Should().Equal(borin);

        // The DM's own place is free, so a copy comes in too.
        await AsAsync(OwnerId, () => new AttendanceRepository(new TestDb(pg)).JoinAsync(_campaign, session.Id, [], Ct));
        var mine = await HeroAsync(OwnerId, practice: true, name: "Mine");
        long snapshot;
        await using (var db = pg.NewContext())
            snapshot = await db.HeroSnapshots.Where(s => s.HeroId == mine).Select(s => s.Id).SingleAsync(Ct);
        var copy = await AsAsync(OwnerId, () => heroes.CopyToCampaignAsync(snapshot, _campaign, "Copy", OwnerId));
        lates.Heroes.Should().Equal(borin, copy.HeroId!.Value);
    }

    [Fact]
    public async Task A_copy_needs_a_free_place_and_a_new_hero_is_active()
    {
        var aria = await HeroAsync(PlayerId);
        long snapshot;
        await using (var db = pg.NewContext())
            snapshot = await db.HeroSnapshots.Where(s => s.HeroId == aria).Select(s => s.Id).SingleAsync(Ct);

        (await AsAsync(PlayerId, () => Heroes.CopyToCampaignAsync(snapshot, _campaign, "Copy", PlayerId))).Refusal
            .Should().Be(HeroCopyRefusal.PlaceTaken);

        var insert = () => AsAsync(CoDmId, async () =>
        {
            await using var db = new TestDb(pg).CreateDbContext();
            db.Heroes.Add(new Hero(0, _campaign, "Ghost", DateTime.UtcNow)
            {
                UserId = CoDmId,
                Standing = HeroStanding.Former,
            });
            return await db.SaveChangesAsync(Ct);
        });
        (await insert.Should().ThrowAsync<DbUpdateException>()).Which.InnerException
            .Should().BeOfType<PostgresException>().Which.SqlState.Should().Be(PostgresErrorCodes.InsufficientPrivilege);
    }

    private Task<HeroChangeResult> MarkAsync(long hero, bool alive, long dm = OwnerId) =>
        AsAsync(dm, () => Places.MarkAsync(_campaign, hero, alive, Ct));

    /// <summary>A hero of the campaign, or a practice hero of the user; seeded past row-level security.</summary>
    private async Task<long> HeroAsync(
        long user, bool practice = false, HeroStanding standing = HeroStanding.Active, string name = "Aria",
        DndVersion edition = DndVersion.Edition2014)
    {
        await using var db = pg.NewContext();
        var hero = new Hero(0, practice ? null : _campaign, name, DateTime.UtcNow)
        {
            UserId = user,
            Standing = standing,
            PracticeEdition = practice ? edition : null,
        };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 0, "Created", 3, DateTime.UtcNow, new CharacterSheet
        {
            Classes = [new ClassLevel { Class = "Fighter", Level = 3 }],
            MaxHitPoints = 20,
            CurrentHitPoints = 20,
        }));
        await db.SaveChangesAsync(Ct);
        return hero.Id;
    }

    private async Task<Hero> RowAsync(long hero)
    {
        await using var db = pg.NewContext();
        return await db.Heroes.AsNoTracking().SingleAsync(h => h.Id == hero, Ct);
    }

    private async Task<HeroStanding> StandingAsync(long hero) => (await RowAsync(hero)).Standing;

    private async Task<bool> NeedsYesAsync(long user)
    {
        await using var db = pg.NewContext();
        return (await db.CampaignMembers.SingleAsync(m => m.CampaignId == _campaign && m.UserId == user, Ct)).HeroNeedsYes;
    }

    private async Task<long> RunningFightAsync() => await _w.FightAsync(_campaign, DateTime.UtcNow);

    private async Task EndFightsAsync()
    {
        await using var db = pg.NewContext();
        await db.Database.ExecuteSqlAsync($"""UPDATE "Combats" SET "Status" = 'Ended'""", Ct);
    }

    [Fact]
    public async Task Each_role_may_do_only_what_is_theirs()
    {
        var owned = await HeroAsync(OwnerId);
        var played = await HeroAsync(PlayerId);
        var former = await HeroAsync(PlayerId, standing: HeroStanding.Former);
        var spare = await HeroAsync(PlayerId, practice: true, name: "Borin");

        (await ChangeAsync(PlayerId, spare)).Should().Be(HeroChangeResult.Asked);
        using var scope = new AssertionScope();
        foreach (var caller in new[] { PlayerId, ViewerId, StrangerId })
        {
            (await AnswerAsync(caller, PlayerId, true)).Should().Be(HeroChangeResult.NotAllowed, "answer by {0}", caller);
            (await MarkAsync(played, false, caller)).Should().Be(HeroChangeResult.NotAllowed, "mark by {0}", caller);
            (await AsAsync(caller, () => Places.ActivateAsync(_campaign, former, Ct)))
                .Should().Be(HeroChangeResult.NotAllowed, "activate by {0}", caller);
            (await AsAsync(caller, () => Places.RequestsAsync(_campaign, Ct))).Should().BeEmpty("requests read by {0}", caller);
        }

        // Somebody else's hero, and a role that brings none.
        (await ChangeAsync(OwnerId, spare)).Should().Be(HeroChangeResult.NotAllowed);
        (await ChangeAsync(ViewerId, await HeroAsync(ViewerId, practice: true))).Should().Be(HeroChangeResult.NotAllowed);
        (await ChangeAsync(StrangerId, await HeroAsync(StrangerId, practice: true))).Should().Be(HeroChangeResult.NotAllowed);
        (await ChangeAsync(PlayerId, await HeroAsync(PlayerId, practice: true, edition: DndVersion.Edition2024)))
            .Should().Be(HeroChangeResult.EditionMismatch);

        foreach (var dm in new[] { OwnerId, CoDmId })
        {
            var request = (await AsAsync(dm, () => Places.RequestsAsync(_campaign, Ct))).Should().ContainSingle().Subject;
            (request.UserId, request.HeroId, request.Name, request.Level).Should().Be((PlayerId, spare, "Borin", 3));
            request.Classes.Should().ContainSingle(c => c.Class == "Fighter" && c.Level == 3);
        }

        // The request is the caller's own row, a DM's to read, and nobody writes the table.
        (await AsAsync(PlayerId, () => Places.OwnRequestAsync(_campaign, PlayerId, Ct)))!.Name.Should().Be("Borin");
        (await AsAsync(ViewerId, () => Places.OwnRequestAsync(_campaign, PlayerId, Ct))).Should().BeNull();
        var write = () => AsAsync(PlayerId, async () =>
        {
            await using var db = new TestDb(pg).CreateDbContext();
            return await db.HeroRequests.ExecuteDeleteAsync(Ct);
        });
        await write.Should().ThrowAsync<PostgresException>();

        // A DM changes their own hero without a request.
        var second = await HeroAsync(OwnerId, practice: true);
        (await ChangeAsync(OwnerId, second)).Should().Be(HeroChangeResult.Changed);
        (await StandingAsync(owned)).Should().Be(HeroStanding.Former);
        (await StandingAsync(second)).Should().Be(HeroStanding.Active);
    }

    [Fact]
    public async Task The_place_is_free_until_a_hero_takes_it_and_after_it_dies()
    {
        using var scope = new AssertionScope();
        (await PlaceAsync(PlayerId)).Should().Be(HeroPlace.Free, "first hero");
        var aria = await HeroAsync(PlayerId);
        (await PlaceAsync(PlayerId)).Should().Be(HeroPlace.Taken);
        (await PlaceAsync(ViewerId)).Should().Be(HeroPlace.None);
        (await PlaceAsync(StrangerId)).Should().Be(HeroPlace.None);

        await MarkAsync(aria, false);
        (await PlaceAsync(PlayerId)).Should().Be(HeroPlace.Free, "the hero died");
        var fight = await RunningFightAsync();
        (await PlaceAsync(PlayerId)).Should().Be(HeroPlace.AfterFight, "dead, and a fight runs");
        var next = await HeroAsync(PlayerId, practice: true, name: "Borin");
        (await ChangeAsync(PlayerId, next)).Should().Be(HeroChangeResult.InFight);
        (await AsAsync(PlayerId, () => Heroes.MoveToCampaignAsync(next, _campaign, PlayerId)))
            .Should().Be(MoveResult.PlaceTaken);
        await EndFightsAsync();
        (await ChangeAsync(PlayerId, next)).Should().Be(HeroChangeResult.Changed, "free: nobody is asked");

        (await AsAsync(PlayerId, () => Heroes.MoveOutAsync(next, PlayerId))).Should().Be(MoveResult.Moved);
        (await PlaceAsync(PlayerId)).Should().Be(HeroPlace.NeedsYes, "taken out by the player");
        (await AsAsync(PlayerId, () => Heroes.MoveToCampaignAsync(next, _campaign, PlayerId)))
            .Should().Be(MoveResult.PlaceTaken);
        (await ChangeAsync(PlayerId, next)).Should().Be(HeroChangeResult.Asked);
        (await AnswerAsync(OwnerId, PlayerId, true)).Should().Be(HeroChangeResult.Changed);
        (await NeedsYesAsync(PlayerId)).Should().BeFalse();

        await AsAsync(PlayerId, async () => { await Heroes.DeleteAsync(next, PlayerId); return true; });
        (await PlaceAsync(PlayerId)).Should().Be(HeroPlace.NeedsYes, "deleted by the player");

        // A DM is never asked.
        var own = await HeroAsync(OwnerId);
        (await AsAsync(OwnerId, () => Heroes.MoveOutAsync(own, OwnerId))).Should().Be(MoveResult.Moved);
        (await PlaceAsync(OwnerId)).Should().Be(HeroPlace.Free);

        // But nobody swaps heroes in a running fight, not even by taking one out.
        await RunningFightAsync();
        (await PlaceAsync(OwnerId)).Should().Be(HeroPlace.AfterFight, "taken out, and a fight runs");
        (await ChangeAsync(OwnerId, own)).Should().Be(HeroChangeResult.InFight);
    }

    [Fact]
    public async Task A_request_ends_when_its_player_brings_another_hero()
    {
        var aria = await HeroAsync(PlayerId);
        var borin = await HeroAsync(PlayerId, practice: true, name: "Borin");
        var cora = await HeroAsync(PlayerId, practice: true, name: "Cora");
        (await ChangeAsync(PlayerId, borin)).Should().Be(HeroChangeResult.Asked);
        await MarkAsync(aria, false);

        (await AsAsync(PlayerId, () => Heroes.MoveToCampaignAsync(cora, _campaign, PlayerId))).Should().Be(MoveResult.Moved);

        (await AnswerAsync(OwnerId, PlayerId, true)).Should().Be(HeroChangeResult.Gone);
        (await StandingAsync(cora)).Should().Be(HeroStanding.Active);
    }

    [Fact]
    public async Task Two_heroes_brought_at_once_leave_one_in_the_campaign()
    {
        var one = await HeroAsync(PlayerId, practice: true);
        var two = await HeroAsync(PlayerId, practice: true);

        var results = await AsAsync(PlayerId, () => Task.WhenAll(
            Heroes.MoveToCampaignAsync(one, _campaign, PlayerId),
            Heroes.MoveToCampaignAsync(two, _campaign, PlayerId)));

        results.Should().BeEquivalentTo([MoveResult.Moved, MoveResult.PlaceTaken]);
    }

    [Fact]
    public async Task A_direct_write_cannot_change_who_is_active()
    {
        var aria = await HeroAsync(PlayerId);
        var former = await HeroAsync(PlayerId, standing: HeroStanding.Former);

        foreach (var (user, hero, standing) in new[]
                 {
                     (PlayerId, aria, HeroStanding.Dead), (PlayerId, former, HeroStanding.Active),
                     (OwnerId, aria, HeroStanding.Former),
                 })
        {
            var write = () => AsAsync(user, async () =>
            {
                await using var db = new TestDb(pg).CreateDbContext();
                return await db.Heroes.Where(h => h.Id == hero)
                    .ExecuteUpdateAsync(u => u.SetProperty(h => h.Standing, standing), Ct);
            });
            // Row-level security hides the row from some; the trigger refuses the others.
            try { await write(); }
            catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.InsufficientPrivilege) { }
        }

        (await StandingAsync(aria)).Should().Be(HeroStanding.Active);
        (await StandingAsync(former)).Should().Be(HeroStanding.Former);
    }

    [Fact]
    public async Task Allowing_a_change_waits_for_the_fight_and_takes_the_session_along()
    {
        var aria = await HeroAsync(PlayerId);
        var borin = await HeroAsync(PlayerId, practice: true, name: "Borin");
        var session = await _w.AsAsync(OwnerId, async () =>
            (await new SessionRepository(new TestDb(pg), TimeProvider.System, pg.Gate).RunAsync(OwnerId, _campaign, Ct))!);
        var attendance = new AttendanceRepository(new TestDb(pg));
        await AsAsync(PlayerId, () => attendance.JoinAsync(_campaign, session.Id, [aria], Ct));

        (await ChangeAsync(PlayerId, borin)).Should().Be(HeroChangeResult.Asked);
        await RunningFightAsync();
        (await AnswerAsync(CoDmId, PlayerId, true)).Should().Be(HeroChangeResult.InFight);
        (await StandingAsync(aria)).Should().Be(HeroStanding.Active);
        (await AsAsync(PlayerId, () => Places.OwnRequestAsync(_campaign, PlayerId, Ct)))!.State
            .Should().Be(HeroRequestState.Open);
        await EndFightsAsync();

        (await AnswerAsync(CoDmId, PlayerId, true)).Should().Be(HeroChangeResult.Changed);

        (await StandingAsync(aria)).Should().Be(HeroStanding.Former);
        var now = await RowAsync(borin);
        (now.CampaignId, now.PracticeEdition, now.Standing).Should().Be((_campaign, null, HeroStanding.Active));
        (await AsAsync(PlayerId, () => Places.OwnRequestAsync(_campaign, PlayerId, Ct))).Should().BeNull();
        await using var db = pg.NewContext();
        (await db.CampaignSessionHeroes.Select(h => h.HeroId).ToListAsync(Ct)).Should().BeEquivalentTo([aria, borin]);
        (await AsAsync(PlayerId, () => attendance.HeroIdsAsync(_campaign, Ct)))!.Should().Contain(borin);
    }

    [Fact]
    public async Task A_refusal_stays_until_the_player_drops_it_and_a_former_hero_can_come_back()
    {
        var aria = await HeroAsync(PlayerId);
        var old = await HeroAsync(PlayerId, standing: HeroStanding.Former, name: "Old");

        (await ChangeAsync(PlayerId, old)).Should().Be(HeroChangeResult.Asked);
        (await AnswerAsync(OwnerId, PlayerId, false)).Should().Be(HeroChangeResult.Changed);
        (await AsAsync(PlayerId, () => Places.OwnRequestAsync(_campaign, PlayerId, Ct)))!.State
            .Should().Be(HeroRequestState.Refused);
        (await AsAsync(OwnerId, () => Places.RequestsAsync(_campaign, Ct))).Should().BeEmpty();
        (await StandingAsync(aria)).Should().Be(HeroStanding.Active);
        (await AsAsync(PlayerId, () => Places.CancelAsync(_campaign, Ct))).Should().BeTrue();
        (await AsAsync(PlayerId, () => Places.CancelAsync(_campaign, Ct))).Should().BeFalse();

        (await ChangeAsync(PlayerId, old)).Should().Be(HeroChangeResult.Asked);
        (await AnswerAsync(OwnerId, PlayerId, true)).Should().Be(HeroChangeResult.Changed);
        (await StandingAsync(old)).Should().Be(HeroStanding.Active);
        (await StandingAsync(aria)).Should().Be(HeroStanding.Former);

        // The DM may bring a former hero back only while the place is empty.
        (await AsAsync(OwnerId, () => Places.ActivateAsync(_campaign, aria, Ct))).Should().Be(HeroChangeResult.NotAllowed);
        await MarkAsync(old, false);
        (await AsAsync(OwnerId, () => Places.ActivateAsync(_campaign, aria, Ct))).Should().Be(HeroChangeResult.Changed);
        (await StandingAsync(aria)).Should().Be(HeroStanding.Active);
    }

    [Fact]
    public async Task A_request_for_a_hero_that_is_gone_is_dropped()
    {
        await HeroAsync(PlayerId);
        var borin = await HeroAsync(PlayerId, practice: true, name: "Borin");
        var elsewhere = await pg.CampaignAsync(PlayerId, "Elsewhere");
        (await ChangeAsync(PlayerId, borin)).Should().Be(HeroChangeResult.Asked);
        (await AsAsync(PlayerId, () => Heroes.MoveToCampaignAsync(borin, elsewhere, PlayerId))).Should().Be(MoveResult.Moved);

        (await AsAsync(OwnerId, () => Places.RequestsAsync(_campaign, Ct))).Should().BeEmpty();
        (await AnswerAsync(OwnerId, PlayerId, true)).Should().Be(HeroChangeResult.Gone);
        (await AsAsync(PlayerId, () => Places.OwnRequestAsync(_campaign, PlayerId, Ct))).Should().BeNull();
    }

    [Fact]
    public async Task A_dead_hero_is_not_changed_by_play_and_is_raised_by_the_dm()
    {
        var aria = await HeroAsync(PlayerId);
        await using (var db = pg.NewContext())
            await db.HeroStates.Where(s => s.HeroId == aria).ExecuteUpdateAsync(u => u
                .SetProperty(s => s.CurrentHp, 0).SetProperty(s => s.TempHp, 4).SetProperty(s => s.Exhaustion, 6)
                .SetProperty(s => s.ShortRest, new OpenShortRest(DateTime.UtcNow, [], null)), Ct);
        var classes = Substitute.For<IClassDataSource>();
        var states = new HeroStateRepository(
            new TestDb(pg), classes, new FixedFeatureUses(), new CryptoRandomSource(), TimeProvider.System);
        var rests = new RestRepository(
            new TestDb(pg), classes, new FixedFeatureUses(), new CryptoRandomSource(), TimeProvider.System);

        await RunningFightAsync();
        (await MarkAsync(aria, false)).Should().Be(HeroChangeResult.InFight);
        await EndFightsAsync();
        (await MarkAsync(aria, false, CoDmId)).Should().Be(HeroChangeResult.Changed);

        var dead = await pg.HeroStateAsync(aria);
        (await StandingAsync(aria)).Should().Be(HeroStanding.Dead);
        (dead.TempHp, dead.ShortRest).Should().Be((0, null));
        (await NeedsYesAsync(PlayerId)).Should().BeFalse();
        foreach (var user in new[] { PlayerId, OwnerId })
        {
            (await AsAsync(user, () => states.StepAsync(aria, new HeroStep.Heal(5), Ct))).Refusal.Should().Be(StepRefusal.Dead);
            (await AsAsync(user, () => rests.StartShortAsync(aria, Ct))).Refusal.Should().Be(RestRefusal.MarkedDead);
        }

        // The sheet can still be saved, and the hit points stay.
        await AsAsync(PlayerId, async () =>
        {
            await Heroes.SaveSnapshotAsync(PlayerId, aria, 1, "after", new CharacterSheet { MaxHitPoints = 30 });
            return true;
        });
        (await pg.HeroStateAsync(aria)).CurrentHp.Should().Be(0);

        // Nobody takes a dead hero out by hand.
        (await AsAsync(PlayerId, () => Heroes.MoveOutAsync(aria, PlayerId))).Should().Be(MoveResult.NotFound);

        (await MarkAsync(aria, true)).Should().Be(HeroChangeResult.Changed);
        var raised = await pg.HeroStateAsync(aria);
        (raised.CurrentHp, raised.Exhaustion).Should().Be((1, 5));
        (await StandingAsync(aria)).Should().Be(HeroStanding.Active);

        // Raised after a new one came: former.
        await MarkAsync(aria, false);
        var borin = await HeroAsync(PlayerId, practice: true, name: "Borin");
        (await ChangeAsync(PlayerId, borin)).Should().Be(HeroChangeResult.Changed);
        await MarkAsync(aria, true);
        (await StandingAsync(aria)).Should().Be(HeroStanding.Former);
        (await StandingAsync(borin)).Should().Be(HeroStanding.Active);

        // A former hero can die too, and that asks nothing of the player.
        (await MarkAsync(aria, false)).Should().Be(HeroChangeResult.Changed);
        (await StandingAsync(aria)).Should().Be(HeroStanding.Dead);
    }

    [Fact]
    public async Task A_replaced_hero_has_its_open_short_rest_closed()
    {
        var aria = await HeroAsync(PlayerId);
        var borin = await HeroAsync(PlayerId, practice: true, name: "Borin");
        await using (var db = pg.NewContext())
            await db.HeroStates.Where(s => s.HeroId == aria).ExecuteUpdateAsync(u => u
                .SetProperty(s => s.ShortRest, new OpenShortRest(DateTime.UtcNow, [], null)), Ct);
        var before = await pg.HeroStateAsync(aria);

        (await ChangeAsync(PlayerId, borin)).Should().Be(HeroChangeResult.Asked);
        (await pg.HeroStateAsync(aria)).ShortRest.Should().NotBeNull("asking changes nothing");
        (await AnswerAsync(OwnerId, PlayerId, true)).Should().Be(HeroChangeResult.Changed);

        (await StandingAsync(aria)).Should().Be(HeroStanding.Former);
        var after = await pg.HeroStateAsync(aria);
        after.ShortRest.Should().BeNull();
        after.UpdatedAt.Should().BeAfter(before.UpdatedAt, "a page that showed the rest must not act on it");
    }

    [Fact]
    public async Task The_migration_keeps_the_hero_saved_last_active_and_makes_the_others_former()
    {
        var name = $"test_migration_{Guid.NewGuid():N}";
        await using var server = new NpgsqlConnection(pg.OwnerConnectionString);
        await server.OpenAsync(Ct);
        await using (var create = new NpgsqlCommand($"CREATE DATABASE {name}", server))
            await create.ExecuteNonQueryAsync(Ct);
        try
        {
            var connection = new NpgsqlConnectionStringBuilder(pg.OwnerConnectionString) { Database = name, Pooling = false };
            await using var db = new AppDbContext(
                new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(connection.ConnectionString).Options);
            var migrator = db.GetService<IMigrator>();
            await migrator.MigrateAsync("20261224220446_IngestionWaitingAction", Ct);
            await db.Database.ExecuteSqlRawAsync("""
                INSERT INTO "Users" ("Id", "Username", "CreatedAt") OVERRIDING SYSTEM VALUE
                    VALUES (1, 'dm', now()), (2, 'player', now());
                INSERT INTO "Campaigns" ("Id", "UserId", "Name", "Description", "CreatedAt", "Edition", "AllowedBookKeys",
                        "IsPublic", "UsesBastions")
                    OVERRIDING SYSTEM VALUE VALUES (1, 1, 'Old', '', now(), 0, '[]', false, false);
                INSERT INTO "Heroes" ("Id", "CampaignId", "Name", "CreatedAt", "UserId") OVERRIDING SYSTEM VALUE VALUES
                    (1, 1, 'saved last', now(), 2), (2, 1, 'saved before', now(), 2), (3, 1, 'never saved', now(), 2),
                    (4, 1, 'only one', now(), 1);
                INSERT INTO "HeroSnapshots" ("HeroId", "SessionNumber", "SessionLabel", "Level", "CreatedAt", "CharacterJson")
                    VALUES (1, 0, 'a', 1, now(), '{{}}'), (2, 0, 'b', 1, now() - interval '1 day', '{{}}');
                """, Ct);

            await migrator.MigrateAsync(cancellationToken: Ct);

            var standings = await db.Heroes.OrderBy(h => h.Id).Select(h => h.Standing).ToListAsync(Ct);
            standings.Should().Equal(HeroStanding.Active, HeroStanding.Former, HeroStanding.Former, HeroStanding.Active);
        }
        finally
        {
            await using var drop = new NpgsqlCommand($"DROP DATABASE IF EXISTS {name} WITH (FORCE)", server);
            await drop.ExecuteNonQueryAsync(CancellationToken.None);
        }
    }

    [Fact]
    public async Task A_member_who_leaves_gets_every_hero_back_alive_and_loses_the_request()
    {
        var aria = await HeroAsync(PlayerId);
        var dead = await HeroAsync(PlayerId, standing: HeroStanding.Dead);
        var borin = await HeroAsync(PlayerId, practice: true, name: "Borin");
        (await ChangeAsync(PlayerId, borin)).Should().Be(HeroChangeResult.Asked);
        await using (var db = pg.NewContext())
            await db.HeroStates.Where(s => s.HeroId == dead)
                .ExecuteUpdateAsync(u => u.SetProperty(s => s.Exhaustion, 6), Ct);

        await AsAsync(OwnerId, async () =>
        {
            await using var db = new TestDb(pg).CreateDbContext();
            return await db.Database.SqlQuery<bool>(
                $"SELECT app_change_member_role({_campaign}, {PlayerId}, 'Viewer') AS \"Value\"").SingleAsync(Ct);
        });

        foreach (var hero in new[] { aria, dead })
        {
            var row = await RowAsync(hero);
            (row.CampaignId, row.Standing).Should().Be((null, HeroStanding.Active));
        }

        // Alive again, so exhaustion 6 (dead) is 5.
        (await pg.HeroStateAsync(dead)).Exhaustion.Should().Be(5);
        await using var check = pg.NewContext();
        (await check.HeroRequests.CountAsync(Ct)).Should().Be(0);
    }
}