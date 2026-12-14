using AwesomeAssertions;

using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.EntityFrameworkCore;

using Npgsql;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Persistence;

/// <summary>Bypass attempts against the policies and the SECURITY DEFINER helpers, run as the runtime login.</summary>
[Collection("postgres")]
public sealed class RlsHardeningTests(PostgresFixture pg) : IAsyncLifetime
{
    private static readonly CancellationToken Ct = TestContext.Current.CancellationToken;
    private const long A = 1, B = 2, Admin = 3;
    private const string OtherRole = "rls_other";

    private long _campaignId;

    private string Database => new NpgsqlConnectionStringBuilder(pg.Container.GetConnectionString()).Database!;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _campaignId = await pg.CampaignAsync(A);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private async Task AdminSqlAsync(string sql)
    {
        await using var conn = new NpgsqlConnection(pg.Container.GetConnectionString());
        await conn.OpenAsync(Ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        await cmd.ExecuteNonQueryAsync(Ct);
    }

    /// <summary>A dnd_app connection, never pooled, signed in as <paramref name="userId"/> by hand.</summary>
    private async Task<NpgsqlConnection> AppConnectionAsync(long userId)
    {
        var b = new NpgsqlConnectionStringBuilder(pg.AppConnectionString) { Pooling = false };
        var conn = new NpgsqlConnection(b.ConnectionString);
        await conn.OpenAsync(Ct);
        await ScalarAsync(conn, $"SELECT set_config('app.user_id', '{userId}', false)");
        return conn;
    }

    private static async Task<object?> ScalarAsync(NpgsqlConnection conn, string sql)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        return await cmd.ExecuteScalarAsync(Ct);
    }

    [Fact]
    public async Task Temp_tables_are_not_creatable_by_the_runtime_login()
    {
        await using var conn = await AppConnectionAsync(B);

        var act = () => ScalarAsync(conn, "CREATE TEMP TABLE \"CampaignMembers\" (x int)");

        (await act.Should().ThrowAsync<PostgresException>()).Which.SqlState.Should().Be("42501");
    }

    [Fact]
    public async Task A_forged_temp_CampaignMembers_table_grants_no_role()
    {
        // Even where TEMP is still granted (the migration could not revoke it), the helpers read public.* only.
        await AdminSqlAsync($"GRANT TEMP ON DATABASE \"{Database}\" TO {PostgresFixture.AppRole}");
        try
        {
            await using var conn = await AppConnectionAsync(B);
            await ScalarAsync(conn, "CREATE TEMP TABLE \"CampaignMembers\" (LIKE public.\"CampaignMembers\")");
            await ScalarAsync(conn,
                $"INSERT INTO pg_temp.\"CampaignMembers\" (\"CampaignId\",\"UserId\",\"Role\",\"Status\",\"InvitedAt\") VALUES ({_campaignId},{B},'Owner','Accepted',now())");

            (await ScalarAsync(conn, $"SELECT app_campaign_role({_campaignId})")).Should().Be(DBNull.Value);
            (await ScalarAsync(conn, "SELECT count(*) FROM public.\"Campaigns\"")).Should().Be(0L);
        }
        finally
        {
            await AdminSqlAsync($"REVOKE TEMP ON DATABASE \"{Database}\" FROM {PostgresFixture.AppRole}");
        }
    }

    [Fact]
    public async Task SET_ROLE_to_another_role_grants_no_bypass()
    {
        await AdminSqlAsync($"""
            CREATE ROLE {OtherRole} NOLOGIN;
            GRANT {OtherRole} TO {PostgresFixture.AppRole};
            GRANT SELECT ON "Campaigns" TO {OtherRole};
            GRANT EXECUTE ON ALL FUNCTIONS IN SCHEMA public TO {OtherRole};
            """);
        try
        {
            await using var conn = await AppConnectionAsync(B);
            await ScalarAsync(conn, $"SET ROLE {OtherRole}");

            (await ScalarAsync(conn, "SELECT count(*) FROM public.\"Campaigns\"")).Should().Be(0L);
        }
        finally
        {
            await AdminSqlAsync($"""
                REVOKE {OtherRole} FROM {PostgresFixture.AppRole};
                DROP OWNED BY {OtherRole};
                DROP ROLE {OtherRole};
                """);
        }
    }

    [Fact]
    public async Task Owner_cannot_archive_a_campaign()
    {
        using (pg.Session.RunAsUser(A))
        {
            await using var db = new TestDb(pg).CreateDbContext();
            var archive = () => db.Campaigns.Where(c => c.Id == _campaignId)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.ArchivedAt, DateTime.UtcNow), Ct);

            await archive.Should().ThrowAsync<Exception>();
        }

        using (pg.Session.EnterSystemMode("test-archive"))
        {
            await using var db = new TestDb(pg).CreateDbContext();
            (await db.Campaigns.Where(c => c.Id == _campaignId)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.ArchivedAt, DateTime.UtcNow), Ct)).Should().Be(1);
        }
    }

    [Fact]
    public async Task Admin_reads_shared_notes_but_never_private_ones()
    {
        await using (var db = pg.NewContext())
            await db.Database.ExecuteSqlAsync($"""
                INSERT INTO "Notes" ("UserId","CampaignId","Title","Content","CreatedAt","UpdatedAt","Visibility")
                VALUES ({A},{_campaignId},'private','x',now(),now(),'Private'),
                       ({A},{_campaignId},'dms','x',now(),now(),'Dms'),
                       ({A},{_campaignId},'all','x',now(),now(),'Everyone')
                """, Ct);

        using var _ = pg.Session.RunAsUser(Admin, isAdmin: true);
        await using var admin = new TestDb(pg).CreateDbContext();

        var titles = await admin.Notes.Select(n => n.Title).ToListAsync(Ct);

        titles.Should().BeEquivalentTo(["dms", "all"]);
    }

    [Fact]
    public async Task Co_dm_cannot_author_a_log_entry_as_someone_else()
    {
        await pg.MemberAsync(_campaignId, B, DndMcpAICsharpFun.Domain.CampaignRole.CoDm);
        using var _ = pg.Session.RunAsUser(B);
        await using var db = new TestDb(pg).CreateDbContext();
        const string payload = "{}";

        var forged = () => db.Database.ExecuteSqlAsync($"""
            INSERT INTO "CampaignLogEntries" ("CampaignId","UserId","Kind","Label","PayloadJson","Hidden","CreatedAt")
            VALUES ({_campaignId},{A},'Roll','forged',{payload},false,now())
            """, Ct);
        await forged.Should().ThrowAsync<Exception>();

        var own = await db.Database.ExecuteSqlAsync($"""
            INSERT INTO "CampaignLogEntries" ("CampaignId","UserId","Kind","Label","PayloadJson","Hidden","CreatedAt")
            VALUES ({_campaignId},{B},'Roll','mine',{payload},false,now())
            """, Ct);
        own.Should().Be(1);
    }

    [Fact]
    public async Task Follower_count_is_for_admin_and_system_only()
    {
        using (pg.Session.RunAsUser(B))
        {
            await using var db = new TestDb(pg).CreateDbContext();
            var count = () => db.Database.SqlQuery<int>($"SELECT app_build_follower_count(1) AS \"Value\"").SingleAsync(Ct);
            await count.Should().ThrowAsync<Exception>();
        }

        using (pg.Session.RunAsUser(Admin, isAdmin: true))
        {
            await using var db = new TestDb(pg).CreateDbContext();
            (await db.Database.SqlQuery<int>($"SELECT app_build_follower_count(1) AS \"Value\"").SingleAsync(Ct)).Should().Be(0);
        }
    }
}