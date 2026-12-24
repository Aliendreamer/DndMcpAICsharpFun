using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using DndMcpAICsharpFun.Infrastructure.Persistence;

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

    private Task<HeroChangeResult> AnswerAsync(long dm, long user, bool allow) =>
        AsAsync(dm, () => Places.AnswerAsync(_campaign, user, allow, Ct));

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
            UserId = user, Standing = standing, PracticeEdition = practice ? edition : null,
        };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 0, "Created", 3, DateTime.UtcNow, new CharacterSheet
        {
            Classes = [new ClassLevel { Class = "Fighter", Level = 3 }], MaxHitPoints = 20, CurrentHitPoints = 20,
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

        await using var check = pg.NewContext();
        (await check.HeroRequests.CountAsync(Ct)).Should().Be(0);
    }
}