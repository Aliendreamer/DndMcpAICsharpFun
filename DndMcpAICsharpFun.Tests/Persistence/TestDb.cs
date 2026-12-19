using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Tests.Persistence;

/// <summary>
/// An <see cref="IDbContextFactory{AppDbContext}"/> over the shared Postgres test container, connecting as the
/// runtime login (dnd_app) through the session interceptor, like the app does.
/// </summary>
public sealed class TestDb(PostgresFixture pg, DbSessionContext? session = null) : IDbContextFactory<AppDbContext>
{
    // Same retrying configuration as production (EnableRetryOnFailure), so a repository that opens a bare
    // transaction fails here too instead of only in the running app.
    public AppDbContext CreateDbContext() =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(pg.AppConnectionString, o => o.EnableRetryOnFailure())
            .AddInterceptors(new DbSessionInterceptor(session ?? pg.Session), new LookOnlyCommandInterceptor(), new LookOnlyInterceptor()).Options);
}