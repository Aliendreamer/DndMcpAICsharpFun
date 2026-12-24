using AwesomeAssertions;

using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

using Npgsql;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Persistence;

/// <summary>
/// A database owned by a plain role, migrated once for <see cref="RlsNonSuperuserOwnerTests"/>; each test empties it.
/// </summary>
public sealed class PlainOwnerDatabase(PostgresFixture pg) : IAsyncLifetime
{
    public const string OwnerRole = "rls_plain_owner";

    public string Database { get; } = $"rls_owner_test_{Guid.NewGuid():N}";

    public async ValueTask InitializeAsync()
    {
        await using var admin = new NpgsqlConnection(pg.OwnerConnectionString);
        await admin.OpenAsync();
        await using var role = admin.CreateCommand();
        role.CommandText = $"CREATE ROLE {OwnerRole} LOGIN PASSWORD '{OwnerRole}' NOSUPERUSER NOBYPASSRLS";
        await role.ExecuteNonQueryAsync();
        await using var create = admin.CreateCommand();
        create.CommandText = $"CREATE DATABASE \"{Database}\" OWNER {OwnerRole}";
        await create.ExecuteNonQueryAsync();

        var owner = new NpgsqlConnectionStringBuilder(pg.OwnerConnectionString)
        {
            Database = Database, Username = OwnerRole, Password = OwnerRole,
        }.ConnectionString;
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(owner).Options);
        await db.Database.MigrateAsync();
    }

    /// <summary>Deletes every row, as the superuser with triggers and foreign keys off.</summary>
    public async Task ResetAsync()
    {
        var superuser = new NpgsqlConnectionStringBuilder(pg.OwnerConnectionString) { Database = Database }.ConnectionString;
        await using var conn = new NpgsqlConnection(superuser);
        await conn.OpenAsync();
        await using var reset = new NpgsqlCommand("""
            DO $$
            DECLARE t record;
            BEGIN
                SET LOCAL session_replication_role = replica;
                FOR t IN SELECT tablename FROM pg_tables
                         WHERE schemaname = 'public' AND tablename <> '__EFMigrationsHistory' LOOP
                    EXECUTE format('DELETE FROM public.%I', t.tablename);
                END LOOP;
            END $$;
            """, conn);
        await reset.ExecuteNonQueryAsync();
    }

    public async ValueTask DisposeAsync()
    {
        await using var admin = new NpgsqlConnection(pg.OwnerConnectionString);
        await admin.OpenAsync();
        await using var drop = admin.CreateCommand();
        drop.CommandText = $"DROP DATABASE IF EXISTS \"{Database}\" WITH (FORCE)";
        await drop.ExecuteNonQueryAsync();
        await using var role = admin.CreateCommand();
        role.CommandText = $"DROP ROLE IF EXISTS {OwnerRole}";
        await role.ExecuteNonQueryAsync();
    }
}

/// <summary>
/// Production owns the tables with a plain (non-superuser) login, and FORCE ROW LEVEL SECURITY binds that owner too, so
/// the SECURITY DEFINER helpers must still be able to read the tables. The shared fixture's owner is a superuser, which
/// bypasses every policy, so this replays the migrations in a throwaway database owned by a plain role.
/// </summary>
[Collection("postgres")]
public sealed class RlsNonSuperuserOwnerTests(PostgresFixture pg, PlainOwnerDatabase owned)
    : IClassFixture<PlainOwnerDatabase>, IAsyncLifetime
{
    private static readonly CancellationToken Ct = TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => await owned.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private string ConnectionFor(string role) =>
        new NpgsqlConnectionStringBuilder(pg.OwnerConnectionString)
        {
            Database = owned.Database,
            Username = role,
            Password = role,
        }.ConnectionString;

    private AppDbContext OwnerContext() =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(ConnectionFor(PlainOwnerDatabase.OwnerRole)).Options);

    private AppDbContext AppContext(DbSessionContext session) =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(ConnectionFor(PostgresFixture.AppRole))
            .AddInterceptors(new DbSessionInterceptor(session)).Options);

    [Fact]
    public async Task The_open_session_is_found_under_forced_row_security_for_every_writer()
    {
        var session = new DbSessionContext(NullLogger<DbSessionContext>.Instance);
        long campaign, open;
        using (session.EnterSystemMode("test-seed"))
        {
            await using var seed = AppContext(session);
            foreach (var id in new long[] { 1, 2 })
                seed.Users.Add(new DndMcpAICsharpFun.Domain.User(id, $"user{id}")
                {
                    KeycloakSubject = $"sub-{id}", Email = $"user{id}@example.com", CreatedAt = DateTimeOffset.UtcNow,
                });
            await seed.SaveChangesAsync(Ct);
            await seed.Database.ExecuteSqlAsync($"""
                INSERT INTO "Campaigns" ("UserId","Name","Description","CreatedAt","Edition","AllowedBookKeys","UsesBastions","IsPublic")
                VALUES (1,'Mine','',now(),0,'[]',false,false)
                """, Ct);
            campaign = await seed.Campaigns.Select(c => c.Id).SingleAsync(Ct);
            await seed.Database.ExecuteSqlAsync($"""
                INSERT INTO "CampaignMembers" ("CampaignId","UserId","Role","Status","InvitedAt","RespondedAt")
                VALUES ({campaign},1,'Owner','Accepted',now(),now()), ({campaign},2,'Player','Accepted',now(),now())
                """, Ct);
            await seed.Database.ExecuteSqlAsync($"""
                INSERT INTO "CampaignSessions" ("CampaignId","Title","StartedAt","CreatedAt","UpdatedAt")
                VALUES ({campaign},'',now(),now(),now())
                """, Ct);
            open = await seed.CampaignSessions.Select(s => s.Id).SingleAsync(Ct);
        }

        // A player's roll and note, a DM's history entry.
        using (session.RunAsUser(2))
        {
            await using var db = AppContext(session);
            await db.Database.ExecuteSqlAsync($"""
                INSERT INTO "CampaignLogEntries" ("CampaignId","UserId","Kind","Hidden","CreatedAt","PayloadJson")
                VALUES ({campaign},2,'Roll',false,now(),'player')
                """, Ct);
            await db.Database.ExecuteSqlAsync($"""
                INSERT INTO "Notes" ("UserId","CampaignId","Title","Content","CreatedAt","UpdatedAt")
                VALUES (2,{campaign},'mine','x',now(),now())
                """, Ct);
        }

        using (session.RunAsUser(1))
        {
            await using var db = AppContext(session);
            await db.Database.ExecuteSqlAsync($"""
                INSERT INTO "CampaignHistoryEntries"
                    ("CampaignId","Title","SessionDate","Body","CreatedByUserId","CreatedAt","UpdatedAt")
                VALUES ({campaign},'t',current_date,'',1,now(),now())
                """, Ct);
            (await db.Database.SqlQuery<DateTime?>($"SELECT app_session_last_activity({campaign}, {open}) AS \"Value\"")
                .SingleAsync(Ct)).Should().NotBeNull();
        }

        // A system-mode roll, through the app's login and through the owner's.
        using (session.EnterSystemMode("test"))
        {
            await using var db = AppContext(session);
            await db.Database.ExecuteSqlAsync($"""
                INSERT INTO "CampaignLogEntries" ("CampaignId","UserId","Kind","Hidden","CreatedAt","PayloadJson")
                VALUES ({campaign},2,'Roll',false,now(),'system')
                """, Ct);
        }

        await using (var owner = OwnerContext())
        {
            await owner.Database.OpenConnectionAsync(Ct);
            await owner.Database.ExecuteSqlRawAsync("SELECT set_config('app.mode', 'system', false)", Ct);
            await owner.Database.ExecuteSqlAsync($"""
                INSERT INTO "CampaignLogEntries" ("CampaignId","UserId","Kind","Hidden","CreatedAt","PayloadJson")
                VALUES ({campaign},2,'Roll',false,now(),'owner')
                """, Ct);
        }

        using (session.EnterSystemMode("test-read"))
        {
            await using var db = AppContext(session);
            (await db.CampaignLogEntries.Select(e => e.SessionId).ToListAsync(Ct))
                .Should().Equal(open, open, open);
            (await db.Notes.Select(n => n.SessionId).SingleAsync(Ct)).Should().Be(open);
            (await db.CampaignHistoryEntries.Select(e => e.SessionId).SingleAsync(Ct)).Should().Be(open);
        }
    }

    [Fact]
    public async Task Helpers_work_and_the_owner_is_bound_by_the_policies()
    {
        var session = new DbSessionContext(NullLogger<DbSessionContext>.Instance);

        // Seed through the owner login in system mode (the only way past FORCE for a plain owner).
        using (session.EnterSystemMode("test-seed"))
        {
            await using var seed = AppContext(session);
            await seed.Database.ExecuteSqlAsync($"""
                INSERT INTO "Campaigns" ("UserId","Name","Description","CreatedAt","Edition","AllowedBookKeys","UsesBastions","IsPublic")
                VALUES (1,'Mine','',now(),0,'[]',false,false)
                """, Ct);
            var id = await seed.Campaigns.Select(c => c.Id).SingleAsync(Ct);
            await seed.Database.ExecuteSqlAsync($"""
                INSERT INTO "CampaignMembers" ("CampaignId","UserId","Role","Status","InvitedAt","RespondedAt")
                VALUES ({id},1,'Owner','Accepted',now(),now()), ({id},2,'Player','Accepted',now(),now())
                """, Ct);
            await seed.Database.ExecuteSqlAsync($"""
                INSERT INTO "Notes" ("UserId","CampaignId","Title","Content","CreatedAt","UpdatedAt")
                VALUES (1,{id},'dm only','x',now(),now())
                """, Ct);
        }

        // The helpers read CampaignMembers as the owner role; a Player sees the campaign but not another member's note.
        using (session.RunAsUser(2))
        {
            await using var db = AppContext(session);
            (await db.Campaigns.CountAsync(Ct)).Should().Be(1);
            (await db.Notes.CountAsync(Ct)).Should().Be(0);
        }

        using (session.RunAsUser(1))
        {
            await using var db = AppContext(session);
            (await db.Notes.CountAsync(Ct)).Should().Be(1);
        }

        using (session.RunAsUser(3))
        {
            await using var db = AppContext(session);
            (await db.Campaigns.CountAsync(Ct)).Should().Be(0);
        }

        // FORCE: the owner login itself sees nothing without system mode.
        await using var owner = OwnerContext();
        (await owner.Campaigns.CountAsync(Ct)).Should().Be(0);
    }
}