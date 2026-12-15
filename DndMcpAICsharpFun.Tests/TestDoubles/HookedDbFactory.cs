using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Tests.TestDoubles;

/// <summary>
/// A context factory that tells a test every time a context is created (1, 2, 3 ...), so the test can make the n-th one
/// fail or cancel a token at that moment, and can count how many were opened.
/// </summary>
public sealed class HookedDbFactory(IDbContextFactory<AppDbContext> inner, Action<int> onCreate) : IDbContextFactory<AppDbContext>
{
    private int _calls;

    public int Calls => _calls;

    public AppDbContext CreateDbContext()
    {
        onCreate(Interlocked.Increment(ref _calls));
        return inner.CreateDbContext();
    }

    public Task<AppDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default)
    {
        onCreate(Interlocked.Increment(ref _calls));
        return inner.CreateDbContextAsync(cancellationToken);
    }
}
