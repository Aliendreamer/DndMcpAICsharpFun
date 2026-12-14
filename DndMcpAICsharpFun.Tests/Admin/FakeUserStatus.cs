using DndMcpAICsharpFun.Features.Auth;

namespace DndMcpAICsharpFun.Tests.Admin;

/// <summary>A <see cref="UserStatusCache"/> without a database: every user is active unless listed in <see cref="Inactive"/>.</summary>
public sealed class FakeUserStatus() : UserStatusCache(null!, null!)
{
    public HashSet<long> Inactive { get; } = [];

    public override Task<bool> IsActiveAsync(long userId, CancellationToken ct) =>
        Task.FromResult(!Inactive.Contains(userId));
}