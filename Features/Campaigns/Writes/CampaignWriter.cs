using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using Npgsql;

namespace DndMcpAICsharpFun.Features.Campaigns.Writes;

/// <summary>
/// The steps every campaign write takes: run the change, read a database refusal as a result, and tell open pages about
/// a saved change once, after it is stored. Anything else (<c>LookOnlyException</c>, cancellation, other database errors)
/// reaches the caller unchanged.
/// </summary>
public sealed class CampaignWriter(IDbContextFactory<AppDbContext> dbf, ILiveAnnouncer? live)
{
    /// <summary>For a change that is one statement or one <c>SaveChangesAsync</c>.</summary>
    public async Task<WriteResult<T>> RunAsync<T>(
        Func<AppDbContext, Task<Change<T>>> change, Func<T, IReadOnlyList<LiveSignal>> announce, CancellationToken ct)
    {
        var result = await RefusalsAsResultsAsync(async () =>
        {
            await using var db = await dbf.CreateDbContextAsync(ct);
            return await change(db);
        });
        await TellAsync(result, announce);
        return result;
    }

    /// <summary>
    /// For a change of several statements: they run in one transaction, committed only for a change that is done. After a
    /// lost connection <paramref name="change"/> runs again from the start (with an empty change tracker), so it must not
    /// keep state from an earlier try.
    /// </summary>
    public async Task<WriteResult<T>> RunInTransactionAsync<T>(
        Func<AppDbContext, Task<Change<T>>> change, Func<T, IReadOnlyList<LiveSignal>> announce, CancellationToken ct)
    {
        var result = await RefusalsAsResultsAsync(async () =>
        {
            await using var db = await dbf.CreateDbContextAsync(ct);
            return await db.Database.CreateExecutionStrategy().ExecuteAsync(async token =>
            {
                db.ChangeTracker.Clear();
                await using var tx = await db.Database.BeginTransactionAsync(token);
                var made = await change(db);
                // Not committed: disposing the transaction rolls back whatever the change already wrote.
                if (made.Kind == ChangeKind.Done) await tx.CommitAsync(token);
                return made;
            }, ct);
        });
        await TellAsync(result, announce);
        return result;
    }

    private static async Task<WriteResult<T>> RefusalsAsResultsAsync<T>(Func<Task<Change<T>>> write)
    {
        try
        {
            var change = await write();
            return change.Kind switch
            {
                ChangeKind.Done => new Saved<T>(change.Value),
                ChangeKind.Refused => new Refused(),
                _ => new NothingToChange(),
            };
        }
        catch (DbUpdateConcurrencyException)
        {
            return new Refused(); // row-level security hid the row, so the save matched nothing
        }
        catch (Exception e) when (DatabaseError(e) is { SqlState: PostgresErrorCodes.InsufficientPrivilege })
        {
            return new Refused();
        }
        catch (Exception e) when (DatabaseError(e) is { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            return new Refused(DatabaseError(e)!.ConstraintName);
        }
        catch (Exception e) when (DatabaseError(e) is { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            return new Conflict(DatabaseError(e)!.ConstraintName);
        }
    }

    /// <summary>The database's own error: bare from a statement, wrapped from <c>SaveChangesAsync</c>.</summary>
    private static PostgresException? DatabaseError(Exception e) =>
        e as PostgresException ?? (e as DbUpdateException)?.InnerException as PostgresException;

    private async Task TellAsync<T>(WriteResult<T> result, Func<T, IReadOnlyList<LiveSignal>> announce)
    {
        if (live is null || result is not Saved<T> saved) return;
        await LiveLookup.AfterCommitAsync(() =>
        {
            foreach (var signal in announce(saved.Value)) signal.Send(live);
            return Task.FromResult(true);
        }, false, live, "announcement of a campaign write");
    }
}
