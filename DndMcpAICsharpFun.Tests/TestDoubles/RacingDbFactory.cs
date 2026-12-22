using System.Data.Common;

using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace DndMcpAICsharpFun.Tests.TestDoubles;

/// <summary>
/// <see cref="TestDb"/> with one step run just before the first command whose text holds <paramref name="marker"/> (after
/// <paramref name="skip"/> earlier ones), so a test can put another user's change between a repository's own check and its write.
/// </summary>
public sealed class RacingDbFactory(PostgresFixture pg, string marker, Func<Task> race, int skip = 0) : IDbContextFactory<AppDbContext>
{
    private readonly Racer _racer = new(marker, race, skip);

    /// <summary>True once the other change was made; a test checks it, or a changed command text would pass unnoticed.</summary>
    public bool Raced => _racer.Raced;

    public AppDbContext CreateDbContext() =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(pg.AppConnectionString, o => o.EnableRetryOnFailure())
            .AddInterceptors(new DbSessionInterceptor(pg.Session), new LookOnlyCommandInterceptor(), new LookOnlyInterceptor(), _racer)
            .Options);

    private sealed class Racer(string marker, Func<Task> race, int skip) : DbCommandInterceptor
    {
        private int _left = skip;

        public bool Raced { get; private set; }

        public override async ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(
            DbCommand command, CommandEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            await RaceAsync(command);
            return result;
        }

        public override async ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
            DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
        {
            await RaceAsync(command);
            return result;
        }

        private async Task RaceAsync(DbCommand command)
        {
            if (Raced || !command.CommandText.Contains(marker, StringComparison.Ordinal) || _left-- > 0) return;
            Raced = true;
            await race();
        }
    }
}
