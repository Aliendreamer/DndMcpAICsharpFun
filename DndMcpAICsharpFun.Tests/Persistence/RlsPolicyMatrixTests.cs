using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using Npgsql;

using Xunit;

using CombatEntity = DndMcpAICsharpFun.Features.Combat.Combat;

namespace DndMcpAICsharpFun.Tests.Persistence;

public enum MatrixViewer { Owner, CoDm, Player, ViewerMember, PublicWatcher, Stranger, Admin }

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
        MatrixViewer.ViewerMember or MatrixViewer.PublicWatcher => new(CampaignRole.Viewer, false),
        MatrixViewer.Stranger => new(null, false),
        _ => new(null, true),
    };

    private static long UserOf(MatrixViewer w) => w switch
    {
        MatrixViewer.Owner => OwnerId,
        MatrixViewer.CoDm => CoDmId,
        MatrixViewer.Player => PlayerId,
        MatrixViewer.ViewerMember => ViewerId,
        MatrixViewer.PublicWatcher or MatrixViewer.Stranger => StrangerId,
        _ => AdminId,
    };

    private static bool IsMember(MatrixViewer w) => w <= MatrixViewer.ViewerMember;

    private static long Target(MatrixViewer w, RowOwner r) => r switch
    {
        RowOwner.Self => UserOf(w),
        RowOwner.CampaignOwner => OwnerId,
        _ => w == MatrixViewer.Player ? CoDmId : PlayerId,
    };

    private long CampaignOf(MatrixViewer w, bool archived) => _world!.Campaigns[(w == MatrixViewer.PublicWatcher, archived)];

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
        CampaignTable.Members when a == CampaignAction.Create => [RowOwner.OtherMember],
        _ => AllRows,
    };

    // ---- the execution harness ----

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

    private static DateTime Now => TimeProvider.System.GetUtcNow().UtcDateTime;

    // ---- the six tables ----

    public static TheoryData<MatrixViewer, CampaignTable, CampaignAction, RowOwner, bool> Cases()
    {
        var data = new TheoryData<MatrixViewer, CampaignTable, CampaignAction, RowOwner, bool>();
        foreach (var who in Enum.GetValues<MatrixViewer>())
            foreach (var table in Enum.GetValues<CampaignTable>())
                foreach (var action in Enum.GetValues<CampaignAction>())
                    foreach (var archived in new[] { false, true })
                    {
                        // Creating a campaign of one's own is not scoped to an existing campaign.
                        if (table == CampaignTable.Campaign && action == CampaignAction.Create) continue;
                        foreach (var row in RowsFor(table, action))
                            if (table == CampaignTable.Campaign || Possible(who, row))
                                data.Add(who, table, action, row, archived);
                    }

        return data;
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public async Task Policy_matches_oracle(MatrixViewer who, CampaignTable table, CampaignAction action, RowOwner row, bool archived)
    {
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

        var actual = await RunAsync(who, run);

        actual.Should().Be(
            CampaignPermissions.Allows(ViewerOf(who), table, action, row, archived),
            $"{who} {action} {table} on {row} row, archived={archived}");
    }

    // ---- notes ----

    public static TheoryData<MatrixViewer, NoteVisibility, RowOwner, CampaignAction, bool> NoteCases()
    {
        var data = new TheoryData<MatrixViewer, NoteVisibility, RowOwner, CampaignAction, bool>();
        foreach (var who in Enum.GetValues<MatrixViewer>())
            foreach (var vis in Enum.GetValues<NoteVisibility>())
                foreach (var author in AllRows)
                    foreach (var action in Enum.GetValues<CampaignAction>())
                        foreach (var archived in new[] { false, true })
                            if (Possible(who, author))
                                data.Add(who, vis, author, action, archived);

        return data;
    }

    [Theory]
    [MemberData(nameof(NoteCases))]
    public async Task Note_policy_matches_oracle(MatrixViewer who, NoteVisibility vis, RowOwner author, CampaignAction action, bool archived)
    {
        var w = _world!;
        var c = CampaignOf(who, archived);
        var t = Target(who, author);
        var now = Now;
        var noteId = w.Notes.GetValueOrDefault((c, t, vis));

        Func<AppDbContext, Task<int>> run = action switch
        {
            CampaignAction.Read => async db => await db.Notes.AnyAsync(x => x.Id == noteId, Ct) ? 1 : 0,
            CampaignAction.Create => async db =>
            {
                db.Notes.Add(new Note { UserId = t, CampaignId = c, Title = "n", Content = "n", CreatedAt = now, UpdatedAt = now, Visibility = vis });
                return await db.SaveChangesAsync(Ct);
            }
            ,
            CampaignAction.Change => db => db.Notes.Where(x => x.Id == noteId)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.Title, "Renamed"), Ct),
            _ => db => db.Notes.Where(x => x.Id == noteId).ExecuteDeleteAsync(Ct),
        };

        var v = ViewerOf(who);
        var expected = action == CampaignAction.Read
            ? CampaignPermissions.CanReadNote(v, vis, author)
            : CampaignPermissions.CanWriteNote(v, author, archived);

        (await RunAsync(who, run)).Should().Be(expected, $"{who} {action} {vis} note by {author}, archived={archived}");
    }

    // ---- campaign log ----

    public static TheoryData<MatrixViewer, CampaignAction, CampaignLogKind, bool, RowOwner, bool> LogCases()
    {
        var data = new TheoryData<MatrixViewer, CampaignAction, CampaignLogKind, bool, RowOwner, bool>();
        foreach (var who in Enum.GetValues<MatrixViewer>())
            foreach (var action in Enum.GetValues<CampaignAction>())
                foreach (var hidden in new[] { false, true })
                    foreach (var archived in new[] { false, true })
                    {
                        if (action != CampaignAction.Create)
                        {
                            // Existing entries are the Owner's Roll entries; only the hidden flag varies.
                            data.Add(who, action, CampaignLogKind.Roll, hidden, RowOwner.CampaignOwner, archived);
                            continue;
                        }

                        foreach (var kind in new[] { CampaignLogKind.Roll, CampaignLogKind.Encounter })
                            foreach (var author in new[] { RowOwner.Self, RowOwner.OtherMember })
                                if (Possible(who, author))
                                    data.Add(who, action, kind, hidden, author, archived);
                    }

        return data;
    }

    [Theory]
    [MemberData(nameof(LogCases))]
    public async Task Log_policy_matches_oracle(
        MatrixViewer who, CampaignAction action, CampaignLogKind kind, bool hidden, RowOwner author, bool archived)
    {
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

    // ---- the seeded world ----

    private sealed class World
    {
        public Dictionary<(bool Public, bool Archived), long> Campaigns { get; } = [];
        public Dictionary<(long Campaign, long User), long> Heroes { get; } = [];
        public Dictionary<(long Campaign, long User), long> Bastions { get; } = [];
        public Dictionary<(long Campaign, long User), long> Turns { get; } = [];
        public Dictionary<(long Campaign, long User, NoteVisibility Visibility), long> Notes { get; } = [];
        public Dictionary<(long Campaign, bool Hidden), long> Logs { get; } = [];
        public Dictionary<long, long> Combats { get; } = [];
    }

    private static async Task<World> SeedAsync(PostgresFixture pg)
    {
        await pg.ResetAsync();
        var world = new World();
        var now = Now;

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
                    foreach (var vis in Enum.GetValues<NoteVisibility>())
                    {
                        var note = new Note { UserId = u, CampaignId = c, Title = $"{vis}", Content = "x", CreatedAt = now, UpdatedAt = now, Visibility = vis };
                        db.Notes.Add(note);
                        await db.SaveChangesAsync(Ct);
                        world.Notes[(c, u, vis)] = note.Id;
                    }

                    await db.SaveChangesAsync(Ct);
                    world.Turns[(c, u)] = turn.Id;
                }

                // A second hero of the Owner's: the party hero.
                db.Heroes.Add(new Hero(0, c, "Party hero", now) { UserId = OwnerId });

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

                var combat = new CombatEntity { CampaignId = c, UserId = OwnerId, Name = "Fight", Status = CombatStatus.Ended, Edition = DndVersion.Edition2014, CreatedAt = now };
                db.Combats.Add(combat);
                await db.SaveChangesAsync(Ct);
                db.Combatants.Add(new Combatant { CombatId = combat.Id, Name = "Goblin", MaxHp = 7, CurrentHp = 7 });
                await db.SaveChangesAsync(Ct);
                world.Combats[c] = combat.Id;
            }

        return world;
    }
}