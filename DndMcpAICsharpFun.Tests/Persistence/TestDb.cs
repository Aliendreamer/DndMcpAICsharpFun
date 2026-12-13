using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Tests.Persistence;

/// <summary>An <see cref="IDbContextFactory{AppDbContext}"/> over the shared Postgres test container.</summary>
public sealed class TestDb(PostgresFixture pg) : IDbContextFactory<AppDbContext>
{
    // Same retrying configuration as production (EnableRetryOnFailure), so a repository that opens a bare
    // transaction fails here too instead of only in the running app.
    public AppDbContext CreateDbContext() =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(pg.Container.GetConnectionString(), o => o.EnableRetryOnFailure()).Options);
}