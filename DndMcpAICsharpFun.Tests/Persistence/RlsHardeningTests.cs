using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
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

    private const long Co = 4, Stranger = 5;

    private async Task<long> HeroAsync(long campaignId, long userId)
    {
        await using var db = pg.NewContext();
        var hero = new Hero(0, campaignId == 0 ? null : campaignId, "H", TimeProvider.System.GetUtcNow().UtcDateTime)
        {
            UserId = userId,
            PracticeEdition = campaignId == 0 ? DndVersion.Edition2024 : null,
        };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        return hero.Id;
    }

    private async Task<long> BastionAsync(long campaignId, long userId)
    {
        await using var db = pg.NewContext();
        var bastion = new Bastion
        {
            UserId = userId,
            Name = "Keep",
            CampaignId = campaignId == 0 ? null : campaignId,
            CreatedAt = TimeProvider.System.GetUtcNow().UtcDateTime,
        };
        db.Bastions.Add(bastion);
        await db.SaveChangesAsync(Ct);
        return bastion.Id;
    }

    [Fact]
    public async Task A_hero_cannot_leave_its_campaign_by_a_direct_update()
    {
        await pg.MemberAsync(_campaignId, B, CampaignRole.Player);
        var hero = await HeroAsync(_campaignId, B);
        await using var conn = await AppConnectionAsync(B);

        var act = () => ScalarAsync(conn, $"UPDATE \"Heroes\" SET \"CampaignId\" = NULL, \"PracticeEdition\" = '2014' WHERE \"Id\" = {hero}");

        (await act.Should().ThrowAsync<PostgresException>()).Which.SqlState.Should().Be("42501");
        // The sanctioned route still works.
        (await ScalarAsync(conn, $"SELECT app_return_hero({hero})")).Should().Be(true);
    }

    [Fact]
    public async Task A_Bastion_link_needs_a_hero_of_the_Bastions_owner_in_the_same_campaign()
    {
        await pg.MemberAsync(_campaignId, B, CampaignRole.Player);
        await pg.MemberAsync(_campaignId, Co, CampaignRole.Player);
        var bastion = await BastionAsync(_campaignId, B);
        var own = await HeroAsync(_campaignId, B);
        var others = await HeroAsync(_campaignId, Co);
        var practice = await HeroAsync(0, B);
        await using var conn = await AppConnectionAsync(B);

        foreach (var bad in new[] { others, practice })
        {
            var act = () => ScalarAsync(conn, $"INSERT INTO \"BastionHeroes\" (\"BastionId\", \"HeroId\") VALUES ({bastion}, {bad})");
            (await act.Should().ThrowAsync<PostgresException>()).Which.SqlState.Should().Be("42501");
        }

        await ScalarAsync(conn, $"INSERT INTO \"BastionHeroes\" (\"BastionId\", \"HeroId\") VALUES ({bastion}, {own})");
    }

    [Fact]
    public async Task Owner_and_archived_lookups_answer_null_to_a_caller_with_no_role()
    {
        await pg.MemberAsync(_campaignId, B, CampaignRole.Player);

        await using var stranger = await AppConnectionAsync(Stranger);
        (await ScalarAsync(stranger, $"SELECT app_campaign_owner({_campaignId})")).Should().BeOfType<DBNull>();
        (await ScalarAsync(stranger, $"SELECT app_campaign_archived({_campaignId})")).Should().BeOfType<DBNull>();

        await using var member = await AppConnectionAsync(B);
        (await ScalarAsync(member, $"SELECT app_campaign_owner({_campaignId})")).Should().Be(A);
        (await ScalarAsync(member, $"SELECT app_campaign_archived({_campaignId})")).Should().Be(false);
    }

    [Fact]
    public async Task The_runtime_login_cannot_write_the_migrations_history()
    {
        await using var conn = await AppConnectionAsync(A);

        var act = () => ScalarAsync(conn, "DELETE FROM \"__EFMigrationsHistory\"");

        (await act.Should().ThrowAsync<PostgresException>()).Which.SqlState.Should().Be("42501");
    }
}