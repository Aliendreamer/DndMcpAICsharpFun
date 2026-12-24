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
    public AppDbContext CreateDbContext() => new(pg.AppOptions(session ?? pg.Session));
}
