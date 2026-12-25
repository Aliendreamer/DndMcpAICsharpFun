using System.Data.Common;

using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace DndMcpAICsharpFun.Tests.TestDoubles;

/// <summary>
/// The app's database, losing the answer of the first commit: the transaction is stored, and the caller gets an error
/// after which the change is run again, as with a connection that drops.
/// </summary>
public sealed class LostCommitDb(PostgresFixture pg) : DbTransactionInterceptor, IDbContextFactory<AppDbContext>
{
    private int _lost;

    public AppDbContext CreateDbContext() =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(pg.AppConnectionString, o => o.EnableRetryOnFailure())
            .AddInterceptors(new DbSessionInterceptor(pg.Session), this).Options);

    public override Task TransactionCommittedAsync(
        DbTransaction transaction, TransactionEndEventData eventData, CancellationToken cancellationToken = default) =>
        Interlocked.Exchange(ref _lost, 1) == 0 ? throw new TimeoutException("connection lost") : Task.CompletedTask;
}