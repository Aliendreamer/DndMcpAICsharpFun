using System.Collections.Immutable;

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

    // What Keycloak said last, with the app's own changes since; kept while it is down. Null until the first answer.
    private ImmutableHashSet<string>? _lastKnown;
    private int _changes; // the app's own role changes; both fields are written under _sync
    private readonly Lock _sync = new();

    /// <summary>The Keycloak subjects of the admins. Throws when Keycloak cannot be asked.</summary>
    public Task<IReadOnlySet<string>> ListAsync(CancellationToken ct) => ReadAsync(skipWhileDown: false, ct);

    /// <summary>
    /// Whether Keycloak says the subject is an admin. When it cannot be asked its last answer counts, so an outage neither
    /// signs the admins out nor lets someone back in who had lost the role. Before the first answer it is true.
    /// </summary>
    public async Task<bool> MayStillBeAdminAsync(string subject, CancellationToken ct)
    {
        try
        {
            return (await ReadAsync(skipWhileDown: true, ct)).Contains(subject);
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            return Volatile.Read(ref _lastKnown)?.Contains(subject) ?? true;
        }
    }

    /// <summary>A role change the app made itself: it counts at once, also when Keycloak goes down before the next read.</summary>
    public void Remember(string subject, bool isAdmin)
    {
        lock (_sync)
        {
            _changes++;
            _lastKnown = isAdmin ? _lastKnown?.Add(subject) : _lastKnown?.Remove(subject);
        }
    }

    // Keycloak's list; asked again when the app changed a role meanwhile, because that answer may be from before the change.
    private async Task<IReadOnlySet<string>> AskAsync(CancellationToken ct)
    {
        while (true)
        {
            var before = Volatile.Read(ref _changes);
            var members = await keycloak.GetRealmRoleMemberIdsAsync(KeycloakSignIn.AdminRole, ct);
            lock (_sync)
            {
                if (before != _changes) continue;
                _lastKnown = [.. members];
                return members;
            }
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
                    return await AskAsync(token);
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