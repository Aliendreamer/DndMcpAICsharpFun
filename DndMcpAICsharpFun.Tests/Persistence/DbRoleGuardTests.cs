using AwesomeAssertions;

using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Persistence;

[Collection("postgres")]
public sealed class DbRoleGuardTests(PostgresFixture pg)
{
    private static readonly CancellationToken Ct = TestContext.Current.CancellationToken;

    [Fact]
    public async Task Refuses_owner_login()
    {
        var owner = pg.OptionsFor("postgres", "postgres");
        owner.AppUser = owner.Username;
        owner.AppPassword = owner.Password;

        var act = () => DbRoleGuard.EnsureSafeAsync(owner, Ct);

        (await act.Should().ThrowAsync<InvalidOperationException>()).Which.Message.Should().Contain("Postgres__AppUser");
    }

    [Fact]
    public async Task Refuses_bypassrls_role()
    {
        var act = () => DbRoleGuard.EnsureSafeAsync(pg.OptionsFor(PostgresFixture.BadAppRole, PostgresFixture.BadAppRole), Ct);

        (await act.Should().ThrowAsync<InvalidOperationException>()).Which.Message.Should().Contain("Postgres__AppUser");
    }

    [Fact]
    public async Task Refuses_superuser_role_that_is_not_the_owner()
    {
        var act = () => DbRoleGuard.EnsureSafeAsync(pg.OptionsFor(PostgresFixture.SuperAppRole, PostgresFixture.SuperAppRole), Ct);

        (await act.Should().ThrowAsync<InvalidOperationException>()).Which.Message.Should().Contain("superuser");
    }

    [Fact]
    public void Settings_check_needs_no_database()
    {
        var empty = new DndMcpAICsharpFun.Infrastructure.Postgres.PostgresOptions { AppPassword = "" };
        var same = new DndMcpAICsharpFun.Infrastructure.Postgres.PostgresOptions { AppUser = "dnd", AppPassword = "x" };

        ((Action)(() => DbRoleGuard.EnsureSettings(empty))).Should().Throw<InvalidOperationException>().Which.Message.Should().Contain("Postgres__AppPassword");
        ((Action)(() => DbRoleGuard.EnsureSettings(same))).Should().Throw<InvalidOperationException>().Which.Message.Should().Contain("Postgres__AppUser");
    }

    [Fact]
    public void Connection_strings_survive_special_characters()
    {
        var o = new DndMcpAICsharpFun.Infrastructure.Postgres.PostgresOptions { AppPassword = "a;b=c" };

        new Npgsql.NpgsqlConnectionStringBuilder(o.AppConnectionString()).Password.Should().Be("a;b=c");
    }

    [Fact]
    public async Task Refuses_empty_app_password()
    {
        var act = () => DbRoleGuard.EnsureSafeAsync(pg.OptionsFor(PostgresFixture.AppRole, ""), Ct);

        (await act.Should().ThrowAsync<InvalidOperationException>()).Which.Message.Should().Contain("Postgres__AppPassword");
    }

    [Fact]
    public async Task Refuses_a_login_that_is_a_member_of_the_owner_role()
    {
        const string member = "member_app";
        await using (var admin = new Npgsql.NpgsqlConnection(pg.Container.GetConnectionString()))
        {
            await admin.OpenAsync(Ct);
            await using var cmd = admin.CreateCommand();
            cmd.CommandText = $"""
                CREATE ROLE {member} LOGIN PASSWORD '{member}' NOSUPERUSER NOBYPASSRLS;
                GRANT CONNECT ON DATABASE "{admin.Database}" TO {member};
                GRANT postgres TO {member};
                """;
            await cmd.ExecuteNonQueryAsync(Ct);
        }

        try
        {
            var act = () => DbRoleGuard.EnsureSafeAsync(pg.OptionsFor(member, member), Ct);

            (await act.Should().ThrowAsync<InvalidOperationException>()).Which.Message.Should().Contain("table-owner role");
        }
        finally
        {
            await using var admin = new Npgsql.NpgsqlConnection(pg.Container.GetConnectionString());
            await admin.OpenAsync(Ct);
            await using var cmd = admin.CreateCommand();
            cmd.CommandText = $"""
                REVOKE CONNECT ON DATABASE "{admin.Database}" FROM {member};
                DROP ROLE IF EXISTS {member};
                """;
            await cmd.ExecuteNonQueryAsync(Ct);
        }
    }

    [Fact]
    public async Task Accepts_dnd_app()
    {
        var act = () => DbRoleGuard.EnsureSafeAsync(pg.OptionsFor(PostgresFixture.AppRole, PostgresFixture.AppRole), Ct);

        await act.Should().NotThrowAsync();
    }
}