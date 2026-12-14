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
    public async Task Refuses_empty_app_password()
    {
        var act = () => DbRoleGuard.EnsureSafeAsync(pg.OptionsFor(PostgresFixture.AppRole, ""), Ct);

        (await act.Should().ThrowAsync<InvalidOperationException>()).Which.Message.Should().Contain("Postgres__AppPassword");
    }

    [Fact]
    public async Task Accepts_dnd_app()
    {
        var act = () => DbRoleGuard.EnsureSafeAsync(pg.OptionsFor(PostgresFixture.AppRole, PostgresFixture.AppRole), Ct);

        await act.Should().NotThrowAsync();
    }
}