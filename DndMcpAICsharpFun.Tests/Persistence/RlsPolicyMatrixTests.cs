using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Tests.Maps;

using Microsoft.EntityFrameworkCore;

using Npgsql;

using Xunit;

using CombatEntity = DndMcpAICsharpFun.Features.Combat.Combat;

namespace DndMcpAICsharpFun.Tests.Persistence;

public enum MatrixViewer { Owner, CoDm, Player, ViewerMember, PublicWatcher, Stranger, Admin, ViewerMemberOfPublic }

/// <summary>
/// Every role x table x action x archived against the live row-level security policies, compared with the
/// <see cref="CampaignPermissions"/> oracle. One world is seeded once: campaigns P (private), PA (private, archived),
/// Q (public) and QA (public, archived), each with Owner, Co-DM, Player and Viewer members. Each action runs inside a
/// transaction that is rolled back, so cases do not disturb one another.
/// </summary>
[Collection("postgres")]
public sealed class RlsPolicyMatrixTests(PostgresFixture pg) : IAsyncLifetime
{
    private const long OwnerId = 1, CoDmId = 2, PlayerId = 3, ViewerId = 4, StrangerId = 5, AdminId = 6, InviteeId = 7;
    private static readonly long[] MemberIds = [OwnerId, CoDmId, PlayerId, ViewerId];

    private static readonly SemaphoreSlim Gate = new(1, 1);
    private static World? _world;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        await Gate.WaitAsync(Ct);
        try
        {
            _world ??= await SeedAsync(pg);
        }
        finally
        {
            Gate.Release();
        }
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    // ---- coordinates ----

    private static CampaignViewer ViewerOf(MatrixViewer w) => w switch
    {
        MatrixViewer.Owner => new(CampaignRole.Owner, false),
        MatrixViewer.CoDm => new(CampaignRole.CoDm, false),
        MatrixViewer.Player => new(CampaignRole.Player, false),
        MatrixViewer.ViewerMember or MatrixViewer.PublicWatcher or MatrixViewer.ViewerMemberOfPublic => new(CampaignRole.Viewer, false),
        MatrixViewer.Stranger => new(null, false),
        _ => new(null, true),
    };

    private static long UserOf(MatrixViewer w) => w switch
    {
        MatrixViewer.Owner => OwnerId,
        MatrixViewer.CoDm => CoDmId,
        MatrixViewer.Player => PlayerId,
        MatrixViewer.ViewerMember or MatrixViewer.ViewerMemberOfPublic => ViewerId,
        MatrixViewer.PublicWatcher or MatrixViewer.Stranger => StrangerId,
        _ => AdminId,
    };

    private static bool IsMember(MatrixViewer w) =>
        w is <= MatrixViewer.ViewerMember or MatrixViewer.ViewerMemberOfPublic;

    private static long Target(MatrixViewer w, RowOwner r) => r switch
    {
        RowOwner.Self => UserOf(w),
        RowOwner.CampaignOwner => OwnerId,
        _ => w == MatrixViewer.Player ? CoDmId : PlayerId,
    };

    private long CampaignOf(MatrixViewer w, bool archived) => _world!.Campaigns[(w is MatrixViewer.PublicWatcher or MatrixViewer.ViewerMemberOfPublic, archived)];

    // A row coordinate that cannot exist for this viewer (no own row for a non-member; the Owner's own row is Self).
    private static bool Possible(MatrixViewer w, RowOwner r) => r switch
    {
        RowOwner.Self => IsMember(w),
        RowOwner.CampaignOwner => w != MatrixViewer.Owner,
        _ => true,
    };

    private static readonly RowOwner[] AllRows = [RowOwner.Self, RowOwner.CampaignOwner, RowOwner.OtherMember];

    private static IEnumerable<RowOwner> RowsFor(CampaignTable t, CampaignAction a) => t switch
    {
        CampaignTable.Campaign or CampaignTable.Combats => [RowOwner.CampaignOwner],
        // Member rows change only through the definer functions (CampaignMemberServiceTests); direct writes are refused.
        CampaignTable.Members when a != CampaignAction.Read => [],
        _ => AllRows,
    };

    // ---- the execution harness ----

    public static TheoryData<MatrixViewer> Viewers() => [.. Enum.GetValues<MatrixViewer>()];

    /// <summary>One test per viewer goes through all of that viewer's cells and names every wrong one, not only the first.</summary>
    private static async Task EachCellAsync<T>(IEnumerable<T> cells, Func<T, Task> check)
    {
        var all = cells.ToList();
        all.Should().NotBeEmpty();
        using var scope = new AssertionScope();
        foreach (var cell in all) await check(cell);
    }

    private async Task<bool> RunAsync(MatrixViewer who, Func<AppDbContext, Task<int>> action)
    {
        using var _ = pg.Session.RunAsUser(UserOf(who), isAdmin: who == MatrixViewer.Admin);
        await using var db = new TestDb(pg).CreateDbContext();
        var strategy = db.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            await using var tx = await db.Database.BeginTransactionAsync(Ct);
            try
            {
                return await action(db) > 0;
            }
            catch (DbUpdateException e) when (e.InnerException is PostgresException { SqlState: "42501" })
            {
                return false;
            }
            catch (PostgresException e) when (e.SqlState == "42501")
            {
                return false;
            }
            finally
            {
                await tx.RollbackAsync(Ct);
            }
        });
    }

    private async Task StandAsync(long heroId, HeroStanding standing)
    {
        await using var db = pg.NewContext();
        await db.Database.ExecuteSqlAsync(
            $"""UPDATE "Heroes" SET "Standing" = {standing.ToString()} WHERE "Id" = {heroId}""", Ct);
    }

    private static DateTime Now => TimeProvider.System.GetUtcNow().UtcDateTime;

    // ---- the six tables ----

    private static List<(MatrixViewer who, CampaignTable, CampaignAction, RowOwner, bool)> Cases()
    {
        var data = new List<(MatrixViewer who, CampaignTable, CampaignAction, RowOwner, bool)>();
        foreach (var who in Enum.GetValues<MatrixViewer>())
            foreach (var table in Enum.GetValues<CampaignTable>())
                foreach (var action in Enum.GetValues<CampaignAction>())
                    foreach (var archived in new[] { false, true })
                    {
                        // Creating a campaign of one's own is not scoped to an existing campaign.
                        if (table == CampaignTable.Campaign && action == CampaignAction.Create) continue;
                        foreach (var row in RowsFor(table, action))
                            if (table == CampaignTable.Campaign || Possible(who, row))
                                data.Add((who, table, action, row, archived));
                    }

        return data;
    }

    [Theory]
    [MemberData(nameof(Viewers))]
    public Task Policy_matches_oracle(MatrixViewer who) => EachCellAsync(Cases().Where(x => x.who == who), Policy_cell);

    private async Task Policy_cell((MatrixViewer, CampaignTable, CampaignAction, RowOwner, bool) cell)
    {
        var (who, table, action, row, archived) = cell;
        var w = _world!;
        var c = CampaignOf(who, archived);
        var t = Target(who, row);
        var now = Now;
        var me = UserOf(who);
        var heroId = w.Heroes.GetValueOrDefault((c, t));
        var bastionId = w.Bastions.GetValueOrDefault((c, t));
        var turnId = w.Turns.GetValueOrDefault((c, t));
        var combatId = w.Combats[c];

        Func<AppDbContext, Task<int>> run = (table, action) switch
        {
            (CampaignTable.Campaign, CampaignAction.Read) => async db => await db.Campaigns.AnyAsync(x => x.Id == c, Ct) ? 1 : 0,
            (CampaignTable.Campaign, CampaignAction.Change) => db => db.Campaigns.Where(x => x.Id == c)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.Name, "Renamed"), Ct),
            (CampaignTable.Campaign, CampaignAction.Remove) => db => db.Campaigns.Where(x => x.Id == c).ExecuteDeleteAsync(Ct),

            (CampaignTable.Members, CampaignAction.Read) => async db =>
                await db.CampaignMembers.AnyAsync(x => x.CampaignId == c && x.UserId == t, Ct) ? 1 : 0,
            (CampaignTable.Members, CampaignAction.Create) => async db =>
            {
                db.CampaignMembers.Add(new CampaignMember
                {
                    CampaignId = c,
                    UserId = InviteeId,
                    Role = CampaignRole.Player,
                    Status = MembershipStatus.Invited,
                    InvitedAt = now,
                });
                return await db.SaveChangesAsync(Ct);
            }
            ,
            (CampaignTable.Members, CampaignAction.Change) => db => db.CampaignMembers.Where(x => x.CampaignId == c && x.UserId == t)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.InvitedAt, now), Ct),
            (CampaignTable.Members, CampaignAction.Remove) => db => db.CampaignMembers.Where(x => x.CampaignId == c && x.UserId == t)
                .ExecuteDeleteAsync(Ct),

            (CampaignTable.Heroes, CampaignAction.Read) => async db =>
                await db.Heroes.AnyAsync(x => x.Id == heroId, Ct) ? 1 : 0,
            (CampaignTable.Heroes, CampaignAction.Create) => async db =>
            {
                db.Heroes.Add(new Hero(0, c, "New hero", now) { UserId = t });
                return await db.SaveChangesAsync(Ct);
            }
            ,
            (CampaignTable.Heroes, CampaignAction.Change) => db => db.Heroes.Where(x => x.Id == heroId)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.Name, "Renamed"), Ct),
            (CampaignTable.Heroes, CampaignAction.Remove) => db => db.Heroes.Where(x => x.Id == heroId).ExecuteDeleteAsync(Ct),

            (CampaignTable.Bastions, CampaignAction.Read) => async db =>
                await db.Bastions.AnyAsync(x => x.Id == bastionId, Ct) ? 1 : 0,
            (CampaignTable.Bastions, CampaignAction.Create) => async db =>
            {
                db.Bastions.Add(new Bastion { UserId = t, CampaignId = c, Name = "New bastion", CreatedAt = now });
                return await db.SaveChangesAsync(Ct);
            }
            ,
            (CampaignTable.Bastions, CampaignAction.Change) => db => db.Bastions.Where(x => x.Id == bastionId)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.Name, "Renamed"), Ct),
            (CampaignTable.Bastions, CampaignAction.Remove) => db => db.Bastions.Where(x => x.Id == bastionId).ExecuteDeleteAsync(Ct),

            (CampaignTable.BastionTurns, CampaignAction.Read) => async db =>
                await db.BastionTurns.AnyAsync(x => x.Id == turnId, Ct) ? 1 : 0,
            (CampaignTable.BastionTurns, CampaignAction.Create) => async db =>
            {
                db.BastionTurns.Add(new BastionTurn { BastionId = bastionId, Number = 99, Day = 1, CreatedAt = now });
                return await db.SaveChangesAsync(Ct);
            }
            ,
            (CampaignTable.BastionTurns, CampaignAction.Change) => db => db.BastionTurns.Where(x => x.Id == turnId)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.Day, 5), Ct),
            (CampaignTable.BastionTurns, CampaignAction.Remove) => db => db.BastionTurns.Where(x => x.Id == turnId).ExecuteDeleteAsync(Ct),

            (CampaignTable.Combats, CampaignAction.Read) => async db => await db.Combats.AnyAsync(x => x.Id == combatId, Ct) ? 1 : 0,
            (CampaignTable.Combats, CampaignAction.Create) => async db =>
            {
                db.Combats.Add(new CombatEntity { CampaignId = c, UserId = me, Name = "New", Edition = DndVersion.Edition2014, CreatedAt = now });
                return await db.SaveChangesAsync(Ct);
            }
            ,
            (CampaignTable.Combats, CampaignAction.Change) => db => db.Combats.Where(x => x.Id == combatId)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.Name, "Renamed"), Ct),
            _ => db => db.Combats.Where(x => x.Id == combatId).ExecuteDeleteAsync(Ct),
        };

        // A new hero needs a free place (HeroPlaceRepositoryTests), so the one there steps aside while one is made.
        var makesHero = (table, action) == (CampaignTable.Heroes, CampaignAction.Create);
        if (makesHero) await StandAsync(heroId, HeroStanding.Former);
        var actual = await RunAsync(who, run);
        if (makesHero) await StandAsync(heroId, HeroStanding.Active);

        actual.Should().Be(
            CampaignPermissions.Allows(ViewerOf(who), table, action, row, archived),
            $"{who} {action} {table} on {row} row, archived={archived}");
    }

    // ---- notes ----

    private static List<(MatrixViewer who, RowOwner, CampaignAction, bool)> NoteCases()
    {
        var data = new List<(MatrixViewer who, RowOwner, CampaignAction, bool)>();
        foreach (var who in Enum.GetValues<MatrixViewer>())
            foreach (var author in AllRows)
                foreach (var action in Enum.GetValues<CampaignAction>())
                    foreach (var archived in new[] { false, true })
                        if (Possible(who, author))
                            data.Add((who, author, action, archived));

        return data;
    }

    [Theory]
    [MemberData(nameof(Viewers))]
    public Task Note_policy_matches_oracle(MatrixViewer who) => EachCellAsync(NoteCases().Where(x => x.who == who), Note_policy_cell);

    private async Task Note_policy_cell((MatrixViewer, RowOwner, CampaignAction, bool) cell)
    {
        var (who, author, action, archived) = cell;
        var w = _world!;
        var c = CampaignOf(who, archived);
        var t = Target(who, author);
        var now = Now;
        var noteId = w.Notes.GetValueOrDefault((c, t));

        Func<AppDbContext, Task<int>> run = action switch
        {
            CampaignAction.Read => async db => await db.Notes.AnyAsync(x => x.Id == noteId, Ct) ? 1 : 0,
            CampaignAction.Create => async db =>
            {
                db.Notes.Add(new Note { UserId = t, CampaignId = c, Title = "n", Content = "n", CreatedAt = now, UpdatedAt = now });
                return await db.SaveChangesAsync(Ct);
            }
            ,
            CampaignAction.Change => db => db.Notes.Where(x => x.Id == noteId)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.Title, "Renamed"), Ct),
            _ => db => db.Notes.Where(x => x.Id == noteId).ExecuteDeleteAsync(Ct),
        };

        var v = ViewerOf(who);
        var expected = action == CampaignAction.Read
            ? CampaignPermissions.CanReadNote(v, author)
            : CampaignPermissions.CanWriteNote(v, author, archived);

        (await RunAsync(who, run)).Should().Be(expected, $"{who} {action} note by {author}, archived={archived}");
    }

    // ---- campaign log ----

    private static List<(MatrixViewer who, CampaignAction, CampaignLogKind, bool, RowOwner, bool)> LogCases()
    {
        var data = new List<(MatrixViewer who, CampaignAction, CampaignLogKind, bool, RowOwner, bool)>();
        foreach (var who in Enum.GetValues<MatrixViewer>())
            foreach (var action in Enum.GetValues<CampaignAction>())
                foreach (var hidden in new[] { false, true })
                    foreach (var archived in new[] { false, true })
                    {
                        if (action != CampaignAction.Create)
                        {
                            // Existing entries are the Owner's Roll entries; only the hidden flag varies.
                            data.Add((who, action, CampaignLogKind.Roll, hidden, RowOwner.CampaignOwner, archived));
                            continue;
                        }

                        foreach (var kind in new[] { CampaignLogKind.Roll, CampaignLogKind.Encounter, CampaignLogKind.Rest, CampaignLogKind.Gift, CampaignLogKind.Reward })
                            foreach (var author in new[] { RowOwner.Self, RowOwner.OtherMember })
                                if (Possible(who, author))
                                    data.Add((who, action, kind, hidden, author, archived));
                    }

        return data;
    }

    [Theory]
    [MemberData(nameof(Viewers))]
    public Task Log_policy_matches_oracle(MatrixViewer who) => EachCellAsync(LogCases().Where(x => x.who == who), Log_policy_cell);

    private async Task Log_policy_cell((MatrixViewer, CampaignAction, CampaignLogKind, bool, RowOwner, bool) cell)
    {
        var (who, action, kind, hidden, author, archived) = cell;
        var w = _world!;
        var c = CampaignOf(who, archived);
        var t = Target(who, author);
        var now = Now;
        var logId = w.Logs[(c, hidden)];

        Func<AppDbContext, Task<int>> run = action switch
        {
            CampaignAction.Read => async db => await db.CampaignLogEntries.AnyAsync(x => x.Id == logId, Ct) ? 1 : 0,
            CampaignAction.Create => async db =>
            {
                db.CampaignLogEntries.Add(new CampaignLogEntry
                {
                    CampaignId = c,
                    UserId = t,
                    Kind = kind,
                    Hidden = hidden,
                    CreatedAt = now,
                    PayloadJson = "{}",
                });
                return await db.SaveChangesAsync(Ct);
            }
            ,
            CampaignAction.Change => db => db.CampaignLogEntries.Where(x => x.Id == logId)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.Hidden, !hidden), Ct),
            _ => db => db.CampaignLogEntries.Where(x => x.Id == logId).ExecuteDeleteAsync(Ct),
        };

        var v = ViewerOf(who);
        var expected = action switch
        {
            CampaignAction.Read => CampaignPermissions.CanReadLogEntry(v, hidden),
            CampaignAction.Create => CampaignPermissions.CanAddLogEntry(v, kind, hidden, author, archived),
            _ => CampaignPermissions.CanChangeLogEntry(v, archived),
        };

        (await RunAsync(who, run)).Should().Be(expected, $"{who} {action} {kind} hidden={hidden} by {author}, archived={archived}");
    }

    // ---- campaign maps: the links ----

    private static List<(MatrixViewer who, CampaignAction, bool, bool)> MapCases()
    {
        var data = new List<(MatrixViewer who, CampaignAction, bool, bool)>();
        foreach (var who in Enum.GetValues<MatrixViewer>())
            foreach (var action in Enum.GetValues<CampaignAction>())
                foreach (var shown in new[] { false, true })
                    foreach (var archived in new[] { false, true })
                        data.Add((who, action, shown, archived));

        return data;
    }

    [Theory]
    [MemberData(nameof(Viewers))]
    public Task Map_policy_matches_oracle(MatrixViewer who) => EachCellAsync(MapCases().Where(x => x.who == who), Map_policy_cell);

    private async Task Map_policy_cell((MatrixViewer, CampaignAction, bool, bool) cell)
    {
        var (who, action, shown, archived) = cell;
        var w = _world!;
        var c = CampaignOf(who, archived);
        var now = Now;
        var me = UserOf(who);
        var mapId = w.Maps[(c, shown)];

        Func<AppDbContext, Task<int>> run = action switch
        {
            CampaignAction.Read => async db => await db.CampaignMaps.AnyAsync(x => x.MapId == mapId, Ct) ? 1 : 0,
            // A map of the viewer's own, so that only the campaign decides.
            CampaignAction.Create => async db =>
            {
                var own = MapWorld.NewRow(me);
                db.LibraryMaps.Add(own);
                await db.SaveChangesAsync(Ct);
                db.CampaignMaps.Add(new CampaignMap
                {
                    CampaignId = c,
                    MapId = own.Id,
                    ShownToPlayers = shown,
                    AddedByUserId = me,
                    AddedAt = now,
                    UpdatedAt = now,
                });
                return await db.SaveChangesAsync(Ct);
            }
            ,
            CampaignAction.Change => db => db.CampaignMaps.Where(x => x.MapId == mapId)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.ShownToPlayers, shown), Ct),
            _ => db => db.CampaignMaps.Where(x => x.MapId == mapId).ExecuteDeleteAsync(Ct),
        };

        var v = ViewerOf(who);
        var expected = action == CampaignAction.Read
            ? CampaignPermissions.CanReadMap(v, shown)
            : CampaignPermissions.CanWriteMaps(v, archived);

        (await RunAsync(who, run)).Should().Be(expected, $"{who} {action} map shown={shown}, archived={archived}");
    }

    [Theory]
    [InlineData(MatrixViewer.Owner)]
    [InlineData(MatrixViewer.CoDm)]
    public async Task A_link_needs_an_own_map_and_an_own_name(MatrixViewer who)
    {
        var c = CampaignOf(who, false);
        var now = Now;
        var theirs = (await MapWorld.LibraryAsync(pg, PlayerId)).Single().Id;
        var mine = (await MapWorld.LibraryAsync(pg, UserOf(who))).Single().Id;

        Func<long, long, Func<AppDbContext, Task<int>>> link = (map, by) => async db =>
        {
            db.CampaignMaps.Add(new CampaignMap { CampaignId = c, MapId = map, AddedByUserId = by, AddedAt = now, UpdatedAt = now });
            return await db.SaveChangesAsync(Ct);
        };

        (await RunAsync(who, link(theirs, UserOf(who)))).Should().BeFalse("the map is another user's");
        (await RunAsync(who, link(mine, PlayerId))).Should().BeFalse("the adder is the caller");
        (await RunAsync(who, link(mine, UserOf(who)))).Should().BeTrue();
    }

    // ---- library maps ----

    /// <summary>The map is the Owner's and linked to one campaign; others read it through that link only.</summary>
    [Theory]
    [MemberData(nameof(Viewers))]
    public Task Library_map_policy_matches_oracle(MatrixViewer who) => EachCellAsync(MapCases().Where(x => x.who == who), Library_map_policy_cell);

    private async Task Library_map_policy_cell((MatrixViewer, CampaignAction, bool, bool) cell)
    {
        var (who, action, shown, archived) = cell;
        var c = CampaignOf(who, archived);
        var now = Now;
        var mapId = _world!.Maps[(c, shown)];
        var owns = UserOf(who) == OwnerId;

        Func<AppDbContext, Task<int>> run = action switch
        {
            CampaignAction.Read => async db => await db.LibraryMaps.AnyAsync(x => x.Id == mapId, Ct) ? 1 : 0,
            // In the Owner's name: only the Owner may.
            CampaignAction.Create => async db =>
            {
                db.LibraryMaps.Add(MapWorld.NewRow(OwnerId));
                return await db.SaveChangesAsync(Ct);
            }
            ,
            CampaignAction.Change => db => db.LibraryMaps.Where(x => x.Id == mapId)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.Name, "Renamed").SetProperty(x => x.UpdatedAt, now), Ct),
            _ => db => db.LibraryMaps.Where(x => x.Id == mapId).ExecuteDeleteAsync(Ct),
        };

        var expected = action == CampaignAction.Read
            ? owns || CampaignPermissions.CanReadMap(ViewerOf(who), shown)
            : owns;

        (await RunAsync(who, run)).Should().Be(expected, $"{who} {action} library map shown={shown}, archived={archived}");
    }

    [Fact]
    public async Task A_map_that_no_campaign_uses_is_read_by_its_owner_only()
    {
        var map = (await MapWorld.LibraryAsync(pg, OwnerId)).Single().Id;

        foreach (var who in Enum.GetValues<MatrixViewer>())
            (await RunAsync(who, async db => await db.LibraryMaps.AnyAsync(x => x.Id == map, Ct) ? 1 : 0))
                .Should().Be(who == MatrixViewer.Owner, $"{who}");
    }

    // ---- campaign sessions and their encounter links ----

    private static List<(MatrixViewer who, CampaignAction, bool)> SessionCases()
    {
        var data = new List<(MatrixViewer who, CampaignAction, bool)>();
        foreach (var who in Enum.GetValues<MatrixViewer>())
            foreach (var action in Enum.GetValues<CampaignAction>())
                foreach (var archived in new[] { false, true })
                    data.Add((who, action, archived));

        return data;
    }

    [Theory]
    [MemberData(nameof(Viewers))]
    public Task Session_policy_matches_oracle(MatrixViewer who) => EachCellAsync(SessionCases().Where(x => x.who == who), Session_policy_cell);

    private async Task Session_policy_cell((MatrixViewer, CampaignAction, bool) cell)
    {
        var (who, action, archived) = cell;
        var c = CampaignOf(who, archived);
        var now = Now;
        var me = UserOf(who);
        var id = _world!.Sessions[c];

        Func<AppDbContext, Task<int>> run = action switch
        {
            CampaignAction.Read => async db => await db.CampaignSessions.AnyAsync(x => x.Id == id, Ct) ? 1 : 0,
            CampaignAction.Create => async db =>
            {
                db.CampaignSessions.Add(new CampaignSession
                {
                    CampaignId = c,
                    StartedAt = now,
                    EndedAt = now,
                    CreatedByUserId = me,
                    CreatedAt = now,
                    UpdatedAt = now,
                });
                return await db.SaveChangesAsync(Ct);
            }
            ,
            CampaignAction.Change => db => db.CampaignSessions.Where(x => x.Id == id)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.Title, "Renamed"), Ct),
            _ => db => db.CampaignSessions.Where(x => x.Id == id).ExecuteDeleteAsync(Ct),
        };

        var expected = action == CampaignAction.Read
            ? CampaignPermissions.CanReadSessions(ViewerOf(who))
            : CampaignPermissions.CanWriteSessions(ViewerOf(who), archived);

        (await RunAsync(who, run)).Should().Be(expected, $"{who} {action} session, archived={archived}");
    }

    private static List<(MatrixViewer who, CampaignAction, bool)> SessionLinkCases()
    {
        var data = new List<(MatrixViewer who, CampaignAction, bool)>();
        foreach (var who in Enum.GetValues<MatrixViewer>())
            foreach (var action in new[] { CampaignAction.Read, CampaignAction.Create, CampaignAction.Remove })
                foreach (var archived in new[] { false, true })
                    data.Add((who, action, archived));

        return data;
    }

    [Theory]
    [MemberData(nameof(Viewers))]
    public Task Session_encounter_policy_matches_oracle(MatrixViewer who) => EachCellAsync(SessionLinkCases().Where(x => x.who == who), Session_encounter_policy_cell);

    private async Task Session_encounter_policy_cell((MatrixViewer, CampaignAction, bool) cell)
    {
        var (who, action, archived) = cell;
        var c = CampaignOf(who, archived);
        var now = Now;
        var session = _world!.Sessions[c];
        var (linked, free) = _world.SessionEncounters[c];

        Func<AppDbContext, Task<int>> run = action switch
        {
            CampaignAction.Read => async db =>
                await db.CampaignSessionEncounters.AnyAsync(x => x.SessionId == session, Ct) ? 1 : 0,
            CampaignAction.Create => async db =>
            {
                db.CampaignSessionEncounters.Add(new CampaignSessionEncounter
                {
                    CampaignId = c,
                    SessionId = session,
                    CampaignEncounterId = free,
                    AddedAt = now,
                });
                return await db.SaveChangesAsync(Ct);
            }
            ,
            _ => db => db.CampaignSessionEncounters.Where(x => x.SessionId == session && x.CampaignEncounterId == linked)
                .ExecuteDeleteAsync(Ct),
        };

        var expected = action == CampaignAction.Read
            ? CampaignPermissions.CanReadSessionEncounters(ViewerOf(who))
            : CampaignPermissions.CanWriteSessionEncounters(ViewerOf(who), archived);

        (await RunAsync(who, run)).Should().Be(expected, $"{who} {action} session encounter, archived={archived}");
    }

    [Theory]
    [MemberData(nameof(Viewers))]
    public Task Story_paste_policy_matches_oracle(MatrixViewer who) => EachCellAsync(SessionCases().Where(x => x.who == who), Story_paste_policy_cell);

    /// <summary>Which texts were pasted is the DMs' alone, and a row is never changed or taken away.</summary>
    private async Task Story_paste_policy_cell((MatrixViewer, CampaignAction, bool) cell)
    {
        var (who, action, archived) = cell;
        var c = CampaignOf(who, archived);
        var now = Now;

        Func<AppDbContext, Task<int>> run = action switch
        {
            CampaignAction.Read => async db => await db.CampaignStoryPastes.AnyAsync(x => x.CampaignId == c, Ct) ? 1 : 0,
            CampaignAction.Create => async db =>
            {
                db.CampaignStoryPastes.Add(new CampaignStoryPaste { CampaignId = c, Hash = "new", PastedAt = now });
                return await db.SaveChangesAsync(Ct);
            }
            ,
            CampaignAction.Change => db => db.CampaignStoryPastes.Where(x => x.CampaignId == c)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.PastedAt, now), Ct),
            _ => db => db.CampaignStoryPastes.Where(x => x.CampaignId == c).ExecuteDeleteAsync(Ct),
        };

        var v = ViewerOf(who);
        var expected = action switch
        {
            CampaignAction.Read => v.Role is CampaignRole.Owner or CampaignRole.CoDm,
            CampaignAction.Create => CampaignPermissions.CanWriteSessions(v, archived),
            _ => false,
        };

        (await RunAsync(who, run)).Should().Be(expected, $"{who} {action} story paste, archived={archived}");
    }

    [Theory]
    [InlineData(MatrixViewer.Owner)]
    [InlineData(MatrixViewer.CoDm)]
    public async Task A_session_is_added_in_the_callers_own_name(MatrixViewer who)
    {
        var c = CampaignOf(who, false);
        var now = Now;

        (await RunAsync(who, async db =>
        {
            db.CampaignSessions.Add(new CampaignSession
            {
                CampaignId = c,
                StartedAt = now,
                EndedAt = now,
                CreatedByUserId = PlayerId,
                CreatedAt = now,
                UpdatedAt = now,
            });
            return await db.SaveChangesAsync(Ct);
        })).Should().BeFalse();
    }

    // ---- moves (WITH CHECK paths), reassignment and session rows ----

    private World W => _world!;

    // System-mode counterpart of RunAsync: same rolled-back transaction, no user.
    private async Task<bool> RunSystemAsync(Func<AppDbContext, Task<int>> action)
    {
        using var _ = pg.Session.EnterSystemMode("test");
        await using var db = new TestDb(pg).CreateDbContext();
        return await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            await using var tx = await db.Database.BeginTransactionAsync(Ct);
            try
            {
                return await action(db) > 0;
            }
            finally
            {
                await tx.RollbackAsync(Ct);
            }
        });
    }

    public static TheoryData<string, MatrixViewer, bool> MoveCases() => new()
    {
        { "Player hero out of an archived campaign", MatrixViewer.Player, false },
        { "Player bastion out of an archived campaign", MatrixViewer.Player, false },
        { "Player hero into a campaign where they are a Viewer", MatrixViewer.Player, false },
        { "Player hero into an archived campaign", MatrixViewer.Player, false },
        { "Player hero into a campaign where they play", MatrixViewer.Player, true },
        { "Player bastion into a campaign where they are a Viewer", MatrixViewer.Player, false },
        { "Player bastion into a campaign where they play", MatrixViewer.Player, true },
        { "Player note into a campaign where they are a Viewer", MatrixViewer.Player, false },
        { "Player note into an archived campaign", MatrixViewer.Player, false },
        { "Player note into a campaign where they play", MatrixViewer.Player, true },
        { "Co-DM takes the Owner's hero by setting UserId", MatrixViewer.CoDm, false },
        { "Owner reassigns a Player's bastion to themselves", MatrixViewer.Owner, false },
        { "Owner reassigns their own hero to the Player", MatrixViewer.Owner, false },
        { "Player reassigns their own hero to the Co-DM", MatrixViewer.Player, false },
        { "Player reassigns their own bastion to the Co-DM", MatrixViewer.Player, false },
    };

    [Theory]
    [MemberData(nameof(MoveCases))]
    public async Task Move_and_reassign_cells(string what, MatrixViewer who, bool allowed)
    {
        var w = W;
        long p = w.Campaigns[(false, false)], pa = w.Campaigns[(false, true)], q = w.Campaigns[(true, false)], v = w.ViewerCampaign;
        long heroPA = w.Heroes[(pa, PlayerId)], bastionPA = w.Bastions[(pa, PlayerId)];
        long heroP = w.Heroes[(p, PlayerId)], bastionP = w.Bastions[(p, PlayerId)], ownerHeroP = w.Heroes[(p, OwnerId)];
        long noteP = w.Notes[(p, PlayerId)];

        Func<AppDbContext, Task<int>> run = what switch
        {
            "Player hero out of an archived campaign" => db => db.Heroes.Where(x => x.Id == heroPA)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.CampaignId, (long?)p), Ct),
            "Player bastion out of an archived campaign" => db => db.Bastions.Where(x => x.Id == bastionPA)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.CampaignId, (long?)p), Ct),
            "Player hero into a campaign where they are a Viewer" => db => db.Heroes.Where(x => x.Id == heroP)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.CampaignId, (long?)v), Ct),
            "Player hero into an archived campaign" => db => db.Heroes.Where(x => x.Id == heroP)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.CampaignId, (long?)pa), Ct),
            "Player hero into a campaign where they play" => db => db.Heroes.Where(x => x.Id == heroP)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.CampaignId, (long?)q), Ct),
            "Player bastion into a campaign where they are a Viewer" => db => db.Bastions.Where(x => x.Id == bastionP)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.CampaignId, (long?)v), Ct),
            "Player bastion into a campaign where they play" => db => db.Bastions.Where(x => x.Id == bastionP)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.CampaignId, (long?)q), Ct),
            "Player note into a campaign where they are a Viewer" => db => db.Notes.Where(x => x.Id == noteP)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.CampaignId, v), Ct),
            "Player note into an archived campaign" => db => db.Notes.Where(x => x.Id == noteP)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.CampaignId, pa), Ct),
            "Player note into a campaign where they play" => db => db.Notes.Where(x => x.Id == noteP)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.CampaignId, q), Ct),
            "Co-DM takes the Owner's hero by setting UserId" => db => db.Heroes.Where(x => x.Id == ownerHeroP)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.UserId, CoDmId), Ct),
            "Owner reassigns a Player's bastion to themselves" => db => db.Bastions.Where(x => x.Id == bastionP)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.UserId, OwnerId), Ct),
            "Owner reassigns their own hero to the Player" => db => db.Heroes.Where(x => x.Id == ownerHeroP)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.UserId, PlayerId), Ct),
            "Player reassigns their own hero to the Co-DM" => db => db.Heroes.Where(x => x.Id == heroP)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.UserId, CoDmId), Ct),
            _ => db => db.Bastions.Where(x => x.Id == bastionP)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.UserId, CoDmId), Ct),
        };

        // The player's place in the other campaign is free for the hero that moves in.
        var movesIn = what == "Player hero into a campaign where they play";
        if (movesIn) await StandAsync(w.Heroes[(q, PlayerId)], HeroStanding.Former);
        var actual = await RunAsync(who, run);
        if (movesIn) await StandAsync(w.Heroes[(q, PlayerId)], HeroStanding.Active);

        actual.Should().Be(allowed, what);
    }

    [Fact]
    public async Task System_mode_may_reassign_user_ids()
    {
        var w = W;
        long p = w.Campaigns[(false, false)];
        long hero = w.Heroes[(p, OwnerId)], bastion = w.Bastions[(p, PlayerId)];

        (await RunSystemAsync(db => db.Heroes.Where(x => x.Id == hero)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.UserId, StrangerId), Ct))).Should().BeTrue();
        (await RunSystemAsync(db => db.Bastions.Where(x => x.Id == bastion)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.UserId, OwnerId), Ct))).Should().BeTrue();
    }

    [Fact]
    public async Task Unscoped_session_sees_and_writes_nothing()
    {
        var w = W;
        long p = w.Campaigns[(false, false)];
        long hero = w.Heroes[(p, OwnerId)];
        await using var db = new TestDb(pg).CreateDbContext();

        (await db.Campaigns.CountAsync(Ct)).Should().Be(0);
        (await db.Heroes.CountAsync(Ct)).Should().Be(0);
        (await db.Notes.CountAsync(Ct)).Should().Be(0);
        (await db.CampaignMaps.CountAsync(Ct)).Should().Be(0);
        (await db.LibraryMaps.CountAsync(Ct)).Should().Be(0);
        (await db.CampaignSessions.CountAsync(Ct)).Should().Be(0);
        (await db.CampaignSessionEncounters.CountAsync(Ct)).Should().Be(0);
        (await db.CampaignSessionPlayers.CountAsync(Ct)).Should().Be(0);
        (await db.CampaignSessionHeroes.CountAsync(Ct)).Should().Be(0);
        (await db.Heroes.ExecuteUpdateAsync(s => s.SetProperty(x => x.Name, "x"), Ct)).Should().Be(0);
        (await db.Heroes.Where(x => x.Id == hero).ExecuteDeleteAsync(Ct)).Should().Be(0);
        db.Heroes.Add(new Hero(0, p, "Ghost", Now) { UserId = OwnerId });
        var insert = () => db.SaveChangesAsync(Ct);
        await insert.Should().ThrowAsync<DbUpdateException>();
    }

    /// <summary>Members and admins read the party's stash, a watcher of a public campaign does not; the Owner and Co-DMs of a
    /// live campaign write it, and its row of coins is never taken away.</summary>
    [Fact]
    public async Task Stash_policies_match_the_oracle()
    {
        using var scope = new AssertionScope();
        var now = Now;
        foreach (var who in Enum.GetValues<MatrixViewer>())
            foreach (var archived in new[] { false, true })
            {
                var c = CampaignOf(who, archived);
                var reads = IsMember(who) || who == MatrixViewer.Admin;
                var writes = !archived && who is MatrixViewer.Owner or MatrixViewer.CoDm;
                (string What, bool Expected, Func<AppDbContext, Task<int>> Run)[] cells =
                [
                    ("read the coins", reads,
                        async db => await db.CampaignStashes.AnyAsync(x => x.CampaignId == c, Ct) ? 1 : 0),
                    ("change the coins", writes, db => db.CampaignStashes.Where(x => x.CampaignId == c)
                        .ExecuteUpdateAsync(s => s.SetProperty(x => x.UpdatedAt, now), Ct)),
                    ("remove the coins", false,
                        db => db.CampaignStashes.Where(x => x.CampaignId == c).ExecuteDeleteAsync(Ct)),
                    ("read the items", reads,
                        async db => await db.CampaignStashItems.AnyAsync(x => x.CampaignId == c, Ct) ? 1 : 0),
                    ("read what the log tells of it", reads, async db => await db.CampaignLogEntries
                        .AnyAsync(x => x.CampaignId == c && x.Kind == CampaignLogKind.Stash, Ct) ? 1 : 0),
                    ("add an item", writes, async db =>
                    {
                        db.CampaignStashItems.Add(
                            new CampaignStashItem { CampaignId = c, Name = "Rope", Quantity = 1, AddedAt = now });
                        return await db.SaveChangesAsync(Ct);
                    }),
                    ("change an item", writes, db => db.CampaignStashItems.Where(x => x.CampaignId == c)
                        .ExecuteUpdateAsync(s => s.SetProperty(x => x.Quantity, 2), Ct)),
                    ("remove an item", writes,
                        db => db.CampaignStashItems.Where(x => x.CampaignId == c).ExecuteDeleteAsync(Ct)),
                ];
                foreach (var (what, expected, run) in cells)
                    (await RunAsync(who, run)).Should().Be(expected, $"{who} {what}, archived={archived}");
            }
    }

    [Fact]
    public async Task System_mode_reads_and_writes_everything()
    {
        var w = W;
        long p = w.Campaigns[(false, false)];
        var campaigns = 0;
        var notes = 0;
        await RunSystemAsync(async d =>
        {
            campaigns = await d.Campaigns.CountAsync(Ct);
            notes = await d.Notes.CountAsync(Ct);
            return 0;
        });

        campaigns.Should().Be(5);
        notes.Should().Be(4 * 4);
        (await RunSystemAsync(d => d.Heroes.Where(x => x.CampaignId == p)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Name, "x"), Ct))).Should().BeTrue();
    }

    /// <summary>A hidden entry that names a hero, for every viewer: their own hero's and another player's.</summary>
    [Theory]
    [MemberData(nameof(Viewers))]
    public async Task A_secret_log_entry_is_read_as_the_oracle_says(MatrixViewer who)
    {
        using var scope = new AssertionScope();
        foreach (var archived in new[] { false, true })
        {
            var c = CampaignOf(who, archived);
            foreach (var own in new[] { true, false })
            {
                // Only a member has a hero of their own here.
                if (own && !_world!.Heroes.ContainsKey((c, UserOf(who)))) continue;
                var owner = own ? UserOf(who) : who == MatrixViewer.Player ? CoDmId : PlayerId;
                var entry = new CampaignLogEntry
                {
                    CampaignId = c,
                    UserId = OwnerId,
                    Kind = CampaignLogKind.Gift,
                    Hidden = true,
                    ForHeroId = _world!.Heroes[(c, owner)],
                    CreatedAt = Now,
                    PayloadJson = "{}",
                };
                await using (var db = pg.NewContext())
                {
                    db.CampaignLogEntries.Add(entry);
                    await db.SaveChangesAsync(Ct);
                }

                (await RunAsync(who, async db => await db.CampaignLogEntries.AnyAsync(x => x.Id == entry.Id, Ct) ? 1 : 0))
                    .Should().Be(CampaignPermissions.CanReadLogEntry(ViewerOf(who), hidden: true, own),
                        $"{who} own={own} archived={archived}");

                await using var clean = pg.NewContext();
                await clean.CampaignLogEntries.Where(x => x.Id == entry.Id).ExecuteDeleteAsync(Ct);
            }
        }
    }

    // ---- the seeded world ----

    private sealed class World
    {
        public Dictionary<(bool Public, bool Archived), long> Campaigns { get; } = [];
        public Dictionary<(long Campaign, long User), long> Heroes { get; } = [];
        public Dictionary<(long Campaign, long User), long> Bastions { get; } = [];
        public Dictionary<(long Campaign, long User), long> Turns { get; } = [];
        public Dictionary<(long Campaign, long User), long> Notes { get; } = [];
        public Dictionary<(long Campaign, bool Hidden), long> Logs { get; } = [];
        public Dictionary<(long Campaign, bool Shown), long> Maps { get; } = [];
        public Dictionary<long, long> Combats { get; } = [];
        public Dictionary<long, long> Sessions { get; } = [];
        public Dictionary<long, (long Linked, long Free)> SessionEncounters { get; } = [];
        public long ViewerCampaign { get; set; }
    }

    private static async Task<World> SeedAsync(PostgresFixture pg)
    {
        await pg.ResetAsync();
        var world = new World();
        var now = Now;

        // A map's adder is a foreign key to the user row.
        await using (var db = pg.NewContext())
        {
            foreach (var id in MemberIds.Append(StrangerId).Append(AdminId))
                db.Users.Add(new User(id, $"user{id}")
                {
                    KeycloakSubject = $"sub-{id}",
                    Email = $"user{id}@example.com",
                    CreatedAt = DateTimeOffset.UtcNow,
                });
            await db.SaveChangesAsync(Ct);
        }

        foreach (var isPublic in new[] { false, true })
            foreach (var archived in new[] { false, true })
            {
                var c = await pg.CampaignAsync(OwnerId, $"{(isPublic ? "Q" : "P")}{(archived ? "A" : "")}", isPublic: isPublic,
                    archivedAt: archived ? now : null);
                world.Campaigns[(isPublic, archived)] = c;
                await pg.MemberAsync(c, CoDmId, CampaignRole.CoDm);
                await pg.MemberAsync(c, PlayerId, CampaignRole.Player);
                await pg.MemberAsync(c, ViewerId, CampaignRole.Viewer);

                await using var db = pg.NewContext();
                foreach (var u in MemberIds)
                {
                    var hero = new Hero(0, c, $"Hero {u}", now) { UserId = u };
                    db.Heroes.Add(hero);
                    var bastion = new Bastion { UserId = u, CampaignId = c, Name = $"Bastion {u}", CreatedAt = now };
                    db.Bastions.Add(bastion);
                    await db.SaveChangesAsync(Ct);
                    world.Heroes[(c, u)] = hero.Id;
                    world.Bastions[(c, u)] = bastion.Id;

                    var turn = new BastionTurn { BastionId = bastion.Id, Number = 1, Day = 1, CreatedAt = now };
                    db.BastionTurns.Add(turn);
                    var note = new Note { UserId = u, CampaignId = c, Title = $"Note {u}", Content = "x", CreatedAt = now, UpdatedAt = now };
                    db.Notes.Add(note);
                    await db.SaveChangesAsync(Ct);
                    world.Notes[(c, u)] = note.Id;

                    await db.SaveChangesAsync(Ct);
                    world.Turns[(c, u)] = turn.Id;
                }

                // A second hero of the Owner's: the party hero.
                db.Heroes.Add(new Hero(0, c, "Party hero", now) { UserId = OwnerId, Standing = HeroStanding.Former });

                foreach (var hidden in new[] { false, true })
                {
                    var entry = new CampaignLogEntry
                    {
                        CampaignId = c,
                        UserId = OwnerId,
                        Kind = CampaignLogKind.Roll,
                        Hidden = hidden,
                        CreatedAt = now,
                        PayloadJson = "{}",
                    };
                    db.CampaignLogEntries.Add(entry);
                    await db.SaveChangesAsync(Ct);
                    world.Logs[(c, hidden)] = entry.Id;
                }

                foreach (var shown in new[] { false, true })
                {
                    var map = MapWorld.NewRow(OwnerId);
                    db.LibraryMaps.Add(map);
                    await db.SaveChangesAsync(Ct);
                    db.CampaignMaps.Add(new CampaignMap
                    {
                        CampaignId = c,
                        MapId = map.Id,
                        ShownToPlayers = shown,
                        AddedByUserId = OwnerId,
                        AddedAt = now,
                        UpdatedAt = now,
                    });
                    await db.SaveChangesAsync(Ct);
                    world.Maps[(c, shown)] = map.Id;
                }

                var combat = new CombatEntity { CampaignId = c, UserId = OwnerId, Name = "Fight", Status = CombatStatus.Ended, Edition = DndVersion.Edition2014, CreatedAt = now };
                db.Combats.Add(combat);
                await db.SaveChangesAsync(Ct);
                db.Combatants.Add(new Combatant { CombatId = combat.Id, Name = "Goblin", MaxHp = 7, CurrentHp = 7 });
                await db.SaveChangesAsync(Ct);
                world.Combats[c] = combat.Id;

                // Ended, so that the rows the cases add are not linked to it by the trigger.
                var session = new CampaignSession { CampaignId = c, StartedAt = now, EndedAt = now, CreatedAt = now, UpdatedAt = now };
                db.CampaignSessions.Add(session);
                db.CampaignStoryPastes.Add(new CampaignStoryPaste { CampaignId = c, Hash = "seed", PastedAt = now });
                db.CampaignStashes.Add(new CampaignStash { CampaignId = c, UpdatedAt = now });
                db.CampaignStashItems.Add(
                    new CampaignStashItem { CampaignId = c, Name = "Seed", Quantity = 1, AddedAt = now });
                db.CampaignLogEntries.Add(new CampaignLogEntry
                {
                    CampaignId = c,
                    UserId = OwnerId,
                    Kind = CampaignLogKind.Stash,
                    CreatedAt = now,
                    PayloadJson = "{}",
                });
                var linked = new CampaignEncounter { CampaignId = c, Name = "Ambush", AddedAt = now };
                var free = new CampaignEncounter { CampaignId = c, Name = "Lair", AddedAt = now };
                db.CampaignEncounters.AddRange(linked, free);
                await db.SaveChangesAsync(Ct);
                db.CampaignSessionEncounters.Add(new CampaignSessionEncounter
                {
                    CampaignId = c,
                    SessionId = session.Id,
                    CampaignEncounterId = linked.Id,
                    AddedAt = now,
                });
                await db.SaveChangesAsync(Ct);
                world.Sessions[c] = session.Id;
                world.SessionEncounters[c] = (linked.Id, free.Id);
            }

        // Campaign V: the Player is only a Viewer here (a move target the Player may not write to).
        world.ViewerCampaign = await pg.CampaignAsync(OwnerId, "V");
        await pg.MemberAsync(world.ViewerCampaign, PlayerId, CampaignRole.Viewer);

        return world;
    }
}