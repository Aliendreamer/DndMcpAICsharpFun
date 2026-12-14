using AwesomeAssertions;

using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

using Npgsql;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Persistence;

/// <summary>
/// Production owns the tables with a plain (non-superuser) login, and FORCE ROW LEVEL SECURITY binds that owner too, so
/// the SECURITY DEFINER helpers must still be able to read the tables. The shared fixture's owner is a superuser, which
/// bypasses every policy, so this replays the migrations in a throwaway database owned by a plain role.
/// </summary>
[Collection("postgres")]
public sealed class RlsNonSuperuserOwnerTests(PostgresFixture pg) : IAsyncLifetime
{
    private static readonly CancellationToken Ct = TestContext.Current.CancellationToken;
    private const string OwnerRole = "rls_plain_owner";

    private string _database = null!;

    public async ValueTask InitializeAsync()
    {
        _database = $"rls_owner_test_{Guid.NewGuid():N}";
        await using var admin = new NpgsqlConnection(pg.Container.GetConnectionString());
        await admin.OpenAsync(Ct);
        await using var role = admin.CreateCommand();
        role.CommandText = $"CREATE ROLE {OwnerRole} LOGIN PASSWORD '{OwnerRole}' NOSUPERUSER NOBYPASSRLS";
        await role.ExecuteNonQueryAsync(Ct);
        await using var create = admin.CreateCommand();
        create.CommandText = $"CREATE DATABASE \"{_database}\" OWNER {OwnerRole}";
        await create.ExecuteNonQueryAsync(Ct);

        await using var db = OwnerContext();
        await db.Database.MigrateAsync(Ct);
    }

    public async ValueTask DisposeAsync()
    {
        await using var admin = new NpgsqlConnection(pg.Container.GetConnectionString());
        await admin.OpenAsync();
        await using var drop = admin.CreateCommand();
        drop.CommandText = $"DROP DATABASE IF EXISTS \"{_database}\" WITH (FORCE)";
        await drop.ExecuteNonQueryAsync();
        await using var role = admin.CreateCommand();
        role.CommandText = $"DROP ROLE IF EXISTS {OwnerRole}";
        await role.ExecuteNonQueryAsync();
    }

    private string ConnectionFor(string role) =>
        new NpgsqlConnectionStringBuilder(pg.Container.GetConnectionString())
        {
            Database = _database,
            Username = role,
            Password = role,
        }.ConnectionString;

    private AppDbContext OwnerContext() =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(ConnectionFor(OwnerRole)).Options);

    private AppDbContext AppContext(DbSessionContext session) =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(ConnectionFor(PostgresFixture.AppRole))
            .AddInterceptors(new DbSessionInterceptor(session)).Options);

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
                INSERT INTO "Notes" ("UserId","CampaignId","Title","Content","CreatedAt","UpdatedAt","Visibility")
                VALUES (1,{id},'dm only','x',now(),now(),'Dms')
                """, Ct);
        }

        // The helpers read CampaignMembers as the owner role; a Player sees the campaign but not the DMs note.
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