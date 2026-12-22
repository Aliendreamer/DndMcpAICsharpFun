using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Tests.TestDoubles;

/// <summary>
/// A context factory a test can hold back or make fail: <see cref="Before"/> runs (and is awaited) before each context
/// a repository opens, so a page can be looked at while its read or write has not answered.
/// </summary>
public sealed class GatedDbFactory(IDbContextFactory<AppDbContext> inner) : IDbContextFactory<AppDbContext>
{
    public Func<Task>? Before { get; set; }

    public int Calls { get; private set; }

    /// <summary>Every call from now on waits for the returned source.</summary>
    public TaskCompletionSource Hold()
    {
        var gate = new TaskCompletionSource();
        Before = () => gate.Task;
        return gate;
    }

    public void Fail() => Before = () => throw new InvalidOperationException("db down");

    public AppDbContext CreateDbContext() => inner.CreateDbContext();

    public async Task<AppDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default)
    {
        Calls++;
        if (Before is { } before) await before();
        return await inner.CreateDbContextAsync(cancellationToken);
    }
}