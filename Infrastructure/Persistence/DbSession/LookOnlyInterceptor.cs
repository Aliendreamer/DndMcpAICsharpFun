using System.Data.Common;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

using Npgsql;

namespace DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

/// <summary>
/// Turns Postgres' "read-only transaction" refusal (SQLSTATE 25006, from <c>default_transaction_read_only</c>) into a
/// <see cref="LookOnlyException"/>, for commands and for saves, so pages can show one clear message.
/// </summary>
public sealed class LookOnlyCommandInterceptor : DbCommandInterceptor
{
    private const string ReadOnlySqlTransaction = PostgresErrorCodes.ReadOnlySqlTransaction;

    public override void CommandFailed(DbCommand command, CommandErrorEventData eventData) =>
        Rethrow(eventData.Exception);

    public override Task CommandFailedAsync(
        DbCommand command, CommandErrorEventData eventData, CancellationToken cancellationToken = default)
    {
        Rethrow(eventData.Exception);
        return Task.CompletedTask;
    }

    private static void Rethrow(Exception exception)
    {
        if (exception is PostgresException { SqlState: ReadOnlySqlTransaction })
            throw new LookOnlyException(exception);
    }
}


/// <summary>Lets a <see cref="LookOnlyException"/> raised while saving reach the caller instead of a <see cref="DbUpdateException"/>.</summary>
public sealed class LookOnlyInterceptor : SaveChangesInterceptor
{
    /// <summary>Throws the look-only refusal that made the save fail, if it was one.</summary>
    public override void SaveChangesFailed(DbContextErrorEventData eventData)
    {
        if (eventData.Exception.InnerException is LookOnlyException lookOnly) throw lookOnly;
    }

    /// <summary>Throws the look-only refusal that made the save fail, if it was one.</summary>
    public override Task SaveChangesFailedAsync(
        DbContextErrorEventData eventData, CancellationToken cancellationToken = default)
    {
        if (eventData.Exception.InnerException is LookOnlyException lookOnly) throw lookOnly;
        return Task.CompletedTask;
    }
}
