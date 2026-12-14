using AwesomeAssertions;

using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Persistence;

[Collection("postgres")]
public sealed class DbSessionInterceptorTests(PostgresFixture pg)
{
    private static readonly CancellationToken Ct = TestContext.Current.CancellationToken;

    [Fact]
    public async Task Interceptor_sets_user_admin_and_mode_on_open()
    {
        using var scope = pg.Session.RunAsUser(42, isAdmin: true);

        var (user, admin, mode) = await ReadSettingsAsync(new TestDb(pg));

        user.Should().Be("42");
        admin.Should().Be("true");
        mode.Should().Be("user");
    }

    [Fact]
    public async Task System_mode_sets_mode_system_and_logs_the_reason()
    {
        var logger = new FakeLogger<DbSessionContext>();
        var session = new DbSessionContext(logger);
        using var scope = session.EnterSystemMode("test-purge");

        var (user, _, mode) = await ReadSettingsAsync(new TestDb(pg, session));

        mode.Should().Be("system");
        user.Should().BeEmpty();
        logger.Collector.GetSnapshot().Should().ContainSingle(l =>
            l.Level == LogLevel.Information && l.Message.Contains("test-purge"));
    }

    [Fact]
    public async Task Reopened_pooled_connection_without_scope_has_no_user()
    {
        var db = new TestDb(pg);
        using (pg.Session.RunAsUser(7))
            await ReadSettingsAsync(db);

        var (user, admin, mode) = await ReadSettingsAsync(db);

        user.Should().BeEmpty();
        admin.Should().Be("false");
        mode.Should().Be("user");
    }

    [Fact]
    public void Scope_is_restored_after_dispose()
    {
        using var outer = pg.Session.RunAsUser(1);
        using (pg.Session.RunAsUser(2))
            pg.Session.Current!.UserId.Should().Be(2);

        pg.Session.Current!.UserId.Should().Be(1);
    }

    [Fact]
    public async Task Code_under_test_connects_as_dnd_app()
    {
        (await CurrentUserAsync(new TestDb(pg).CreateDbContext())).Should().Be("dnd_app");
        (await CurrentUserAsync(pg.NewContext())).Should().Be("postgres");
    }

    private static async Task<string> CurrentUserAsync(AppDbContext db)
    {
        await using var _ = db;
        return await ScalarAsync(db, "SELECT current_user");
    }

    private static async Task<(string User, string Admin, string Mode)> ReadSettingsAsync(IDbContextFactory<AppDbContext> f)
    {
        await using var db = f.CreateDbContext();
        return (await ScalarAsync(db, "SELECT current_setting('app.user_id')"),
            await ScalarAsync(db, "SELECT current_setting('app.is_admin')"),
            await ScalarAsync(db, "SELECT current_setting('app.mode')"));
    }

    private static async Task<string> ScalarAsync(AppDbContext db, string sql)
    {
        await db.Database.OpenConnectionAsync(Ct);
        await using var cmd = db.Database.GetDbConnection().CreateCommand();
        cmd.CommandText = sql;
        return (string)(await cmd.ExecuteScalarAsync(Ct))!;
    }
}