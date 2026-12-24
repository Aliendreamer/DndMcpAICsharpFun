using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.Auth.Admin;

/// <summary>
/// Who has the realm role <c>dnd-admin</c>, as Keycloak says, cached for a minute: the Users tab and the sign-in checks
/// share the one entry. A role change made in the app calls <see cref="EvictAsync"/>.
/// </summary>
public sealed partial class AdminRoleMembers(
    IKeycloakAdminClient keycloak, IFusionCache cache, TimeProvider time, ILogger<AdminRoleMembers> logger)
{
    public const string CacheName = "user-admin";

    /// <summary>How long the sign-in checks leave Keycloak alone after it could not be asked.</summary>
    public static readonly TimeSpan RetryAfter = TimeSpan.FromSeconds(30);

    private const string Key = "user-admin:role-members";
    private static readonly FusionCacheEntryOptions Options = new(TimeSpan.FromMinutes(1));

    private long _retryAtTicks;

    /// <summary>The Keycloak subjects of the admins. Throws when Keycloak cannot be asked.</summary>
    public Task<IReadOnlySet<string>> ListAsync(CancellationToken ct) => ReadAsync(skipWhileDown: false, ct);

    /// <summary>
    /// False only when Keycloak answered and the subject is not an admin. When it cannot be asked the answer is true:
    /// an outage must not sign the admins out.
    /// </summary>
    public async Task<bool> MayStillBeAdminAsync(string subject, CancellationToken ct)
    {
        try
        {
            return (await ReadAsync(skipWhileDown: true, ct)).Contains(subject);
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            return true;
        }
    }

    public async Task EvictAsync() => await cache.RemoveAsync(Key, token: CancellationToken.None);

    private async Task<IReadOnlySet<string>> ReadAsync(bool skipWhileDown, CancellationToken ct) =>
        await cache.GetOrSetAsync<IReadOnlySet<string>>(Key,
            async (_, token) =>
            {
                // Checked here so that callers who waited behind a failed read do not each ask again.
                if (skipWhileDown && time.GetUtcNow().UtcTicks < Interlocked.Read(ref _retryAtTicks))
                    throw new KeycloakAdminException("Keycloak could not be asked a moment ago.");
                try
                {
                    return await keycloak.GetRealmRoleMemberIdsAsync(KeycloakSignIn.AdminRole, token);
                }
                catch (Exception ex) when (!token.IsCancellationRequested)
                {
                    Interlocked.Exchange(ref _retryAtTicks, (time.GetUtcNow() + RetryAfter).UtcTicks);
                    LogUnreadable(logger, ex);
                    throw;
                }
            },
            Options, token: ct);

    [LoggerMessage(Level = LogLevel.Warning,
        Message = "The members of the admin role could not be read from Keycloak; admin sign-ins stay as they are")]
    private static partial void LogUnreadable(ILogger logger, Exception ex);
}