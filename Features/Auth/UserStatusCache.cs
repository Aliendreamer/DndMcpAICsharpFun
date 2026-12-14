using DndMcpAICsharpFun.Domain;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.Auth;

/// <summary>
/// Answers "is user N active?" for the per-request checks (cookie, circuits, MCP) over a one-minute cache.
/// A missing user counts as not active. Status changes made through this process call <see cref="Evict"/>.
/// </summary>
public class UserStatusCache(UserRepository users, IFusionCache cache)
{
    public const string CacheName = "user-status";

    private static string Key(long userId) => $"user-status:{userId}";

    public virtual async Task<bool> IsActiveAsync(long userId, CancellationToken ct) =>
        await cache.GetOrSetAsync<bool>(Key(userId),
            async (_, token) => await users.GetStatusAsync(userId, token) == UserStatus.Active,
            token: ct);

    public void Evict(long userId) => cache.Remove(Key(userId));
}