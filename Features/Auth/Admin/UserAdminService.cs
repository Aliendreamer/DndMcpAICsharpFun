using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Live;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.Auth.Admin;

/// <summary>
/// Orchestrates account administration across Keycloak (account store), the local Users table and the status cache.
/// Revoking actions (disable, delete) block locally first and then update Keycloak; enable and restore update
/// Keycloak first and leave the local row unchanged if it fails. Every change first re-checks that the acting admin
/// is still Active.
/// </summary>
public sealed class UserAdminService(
    UserRepository users,
    IKeycloakAdminClient keycloak,
    UserStatusCache status,
    IFusionCache adminCache,
    TimeProvider clock,
    ILogger<UserAdminService> logger,
    UserCampaignLookup? campaigns = null,
    ILiveAnnouncer? live = null)
{
    public const string CacheName = "user-admin";

    /// <summary>Rows per page of the Users tab.</summary>
    public const int PageSize = 15;

    private const int PurgeAfterMonths = 6;
    private const string AdminSetKey = "user-admin:role-members";
    private static readonly FusionCacheEntryOptions AdminSetOptions = new(TimeSpan.FromMinutes(1));

    /// <summary>
    /// One page of accounts (<see cref="PageSize"/> rows). A page past the end falls back to the last page; the
    /// returned <see cref="UserAccountViewPage.Page"/> is the one actually shown. Throws
    /// <see cref="KeycloakAdminException"/> when Keycloak is unreachable (the admin flags come from it); the Users page catches it.
    /// </summary>
    public async Task<UserAccountViewPage> ListPageAsync(
        string? search, UserStatusFilter statusFilter, bool adminsOnly, int page, CancellationToken ct)
    {
        var admins = await AdminSubjectsAsync(ct);
        var query = new UserListQuery(search, statusFilter, adminsOnly ? admins : null, Math.Max(1, page), PageSize);
        var result = await users.ListAccountsPageAsync(query, ct);
        var lastPage = Math.Max(1, (result.Total + PageSize - 1) / PageSize);
        if (query.Page > lastPage)
        {
            query = query with { Page = lastPage };
            result = await users.ListAccountsPageAsync(query, ct);
        }
        var items = result.Items
            .Select(u => new UserAccountView(u.Id, u.Username, u.Email,
                u.KeycloakSubject is { } s && admins.Contains(s), u.Status, u.LastSignInAt, u.PurgeAfter, u.KeycloakSubject))
            .ToList();
        return new UserAccountViewPage(items, result.Total, query.Page);
    }

    private async Task<IReadOnlySet<string>> AdminSubjectsAsync(CancellationToken ct) =>
        await adminCache.GetOrSetAsync<IReadOnlySet<string>>(AdminSetKey,
            async (_, token) => await keycloak.GetRealmRoleMemberIdsAsync(KeycloakSignIn.AdminRole, token),
            AdminSetOptions, token: ct);

    public async Task<UserAdminResult> CreateAsync(string username, string email, long actingUserId, CancellationToken ct)
    {
        if (await ActorInactiveAsync(actingUserId, ct) is { } inactive)
            return inactive;
        string subject;
        try
        {
            subject = await keycloak.CreateUserAsync(username, email, ct);
        }
        catch (KeycloakConflictException)
        {
            // Keycloak already holds it; never auto-link an existing account.
            // The exception message carries the email; keep it out of the log.
            logger.LogInformation("Create user {Username} refused by Keycloak: already exists", username);
            return UserAdminResult.Conflict("That username or email is already taken.");
        }
        catch (KeycloakAdminException ex)
        {
            return UserAdminResult.Failed(ex.Message);
        }

        try
        {
            await users.CreateLinkedAsync(subject, username, email, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "User {Username} was created in Keycloak but the local row could not be written", username);
            return UserAdminResult.Failed("Account created in Keycloak but not linked locally; it links on first sign-in.");
        }
        try
        {
            await keycloak.SendUpdatePasswordEmailAsync(subject, ct);
        }
        catch (KeycloakAdminException ex)
        {
            logger.LogWarning(ex, "Set-password email for new user {Username} could not be sent", username);
            return UserAdminResult.CreatedEmailFailed(
                $"Account created, but the email was not sent ({ex.Message}). Use \"Set temporary password\".");
        }
        return UserAdminResult.Created();
    }

    public async Task<UserAdminResult> DisableAsync(long id, long actingUserId, CancellationToken ct)
    {
        if (id == actingUserId)
            return UserAdminResult.Refused("You cannot disable your own account.");
        return await RevokeAsync(id, actingUserId, UserStatus.Disabled, null, null, [UserStatus.Active, UserStatus.Disabled],
            "Only an active account can be disabled.", ct);
    }

    public Task<UserAdminResult> EnableAsync(long id, long actingUserId, CancellationToken ct) =>
        WithAccountAsync(id, actingUserId, ct, async u =>
        {
            await keycloak.SetEnabledAsync(u.KeycloakSubject!, true, ct);
            await SetStatusAsync(id, UserStatus.Active, null, null, ct);
        }, [UserStatus.Disabled], "Only a disabled account can be enabled.");

    public Task<UserAdminResult> SendPasswordResetAsync(long id, long actingUserId, CancellationToken ct) =>
        WithAccountAsync(id, actingUserId, ct, u => keycloak.SendUpdatePasswordEmailAsync(u.KeycloakSubject!, ct));

    /// <summary>Sets a temporary password Keycloak makes the user change at next sign-in. The password is never logged or stored.</summary>
    public Task<UserAdminResult> SetTemporaryPasswordAsync(long id, string password, long actingUserId, CancellationToken ct) =>
        WithAccountAsync(id, actingUserId, ct, u => keycloak.SetTemporaryPasswordAsync(u.KeycloakSubject!, password, ct));

    public async Task<UserAdminResult> SetAdminAsync(long id, bool isAdmin, long actingUserId, CancellationToken ct)
    {
        if (!isAdmin && id == actingUserId)
            return UserAdminResult.Refused("You cannot remove your own admin role.");
        return await WithAccountAsync(id, actingUserId, ct, async u =>
        {
            try
            {
                await (isAdmin
                    ? keycloak.AddRealmRoleAsync(u.KeycloakSubject!, KeycloakSignIn.AdminRole, ct)
                    : keycloak.RemoveRealmRoleAsync(u.KeycloakSubject!, KeycloakSignIn.AdminRole, ct));
            }
            finally
            {
                // Evict even on failure: the role may have changed before the call threw.
                await adminCache.RemoveAsync(AdminSetKey, token: CancellationToken.None);
            }
        });
    }

    public async Task<UserAdminResult> DeleteAsync(long id, long actingUserId, CancellationToken ct)
    {
        if (id == actingUserId)
            return UserAdminResult.Refused("You cannot delete your own account.");
        var now = clock.GetUtcNow();
        return await RevokeAsync(id, actingUserId, UserStatus.Deleted, now, now.AddMonths(PurgeAfterMonths),
            [UserStatus.Active, UserStatus.Disabled, UserStatus.Deleted],
            "Only an active, disabled or deleted account can be deleted.", ct, announceMembers: true);
    }

    public async Task<UserAdminResult> RestoreAsync(long id, long actingUserId, CancellationToken ct)
    {
        if (await ActorInactiveAsync(actingUserId, ct) is { } inactive)
            return inactive;
        var user = await users.GetAsync(id, ct);
        if (user is { Status: UserStatus.Deleted } && user.PurgeAfter <= clock.GetUtcNow())
            return UserAdminResult.Refused("That account is past its purge date and cannot be restored.");
        return await WithAccountAsync(id, actingUserId, ct, async u =>
        {
            await keycloak.SetEnabledAsync(u.KeycloakSubject!, true, ct);
            await SetStatusAsync(id, UserStatus.Active, null, null, ct, announceMembers: true);
        }, [UserStatus.Deleted], "Only a deleted account can be restored.");
    }

    /// <summary>The user's name leaves or returns to each campaign's member list, so those campaigns' open pages reload.
    /// Read after the status has changed; a failed read never fails the change.</summary>
    private async Task AnnounceMembersAsync(long userId)
    {
        if (live is null || campaigns is null) return;
        // The status change has committed: the read takes no request token, so a cancelled request cannot stop the
        // Keycloak calls that follow.
        var ids = await LiveLookup.AfterCommitAsync(
            () => campaigns.CampaignIdsAsync(userId, CancellationToken.None), new List<long>(), live, "the campaigns of a user");
        foreach (var campaignId in ids) live.CampaignChanged(campaignId, CampaignPart.Members);
    }

    private async Task<UserAdminResult?> ActorInactiveAsync(long actingUserId, CancellationToken ct) =>
        await status.IsActiveAsync(actingUserId, ct)
            ? null
            : UserAdminResult.Refused("Your account is no longer active; the change was not made.");

    /// <summary>Raised when the target row vanished between the read and the update (e.g. the daily purge).</summary>
    private sealed class AccountGoneException : Exception;

    /// <summary>
    /// Revoking action: the local status is the authoritative block, so it is written (and evicted) first;
    /// Keycloak is then disabled and its sessions ended. A Keycloak failure keeps the block and reports a partial outcome.
    /// </summary>
    private async Task<UserAdminResult> RevokeAsync(
        long id, long actingUserId, UserStatus newStatus, DateTimeOffset? deletedAt, DateTimeOffset? purgeAfter,
        UserStatus[] allowedFrom, string wrongStatusMessage, CancellationToken ct, bool announceMembers = false)
    {
        if (await ActorInactiveAsync(actingUserId, ct) is { } inactive)
            return inactive;
        var user = await users.GetAsync(id, ct);
        if (Guard(user, allowedFrom, wrongStatusMessage) is { } refused)
            return refused;
        // Already at the target status: this is a retry after a partial failure, so keep the status and dates
        // (no purge-date reset) and only redo the Keycloak calls.
        try
        {
            if (user!.Status != newStatus)
                await SetStatusAsync(id, newStatus, deletedAt, purgeAfter, ct, announceMembers);
        }
        catch (AccountGoneException)
        {
            return UserAdminResult.Failed("The account no longer exists.");
        }
        try
        {
            await keycloak.SetEnabledAsync(user.KeycloakSubject!, false, ct);
            await keycloak.LogoutAsync(user.KeycloakSubject!, ct);
            return UserAdminResult.Ok();
        }
        catch (KeycloakAdminException ex)
        {
            logger.LogWarning(ex, "Keycloak not updated after blocking user {UserId}", id);
            return UserAdminResult.BlockedKeycloakNotUpdated(
                $"Blocked in the app, but Keycloak was not updated: {ex.Message}. Try again.");
        }
    }

    private static UserAdminResult? Guard(User? user, UserStatus[]? allowedFrom, string? wrongStatusMessage)
    {
        if (user is null)
            return UserAdminResult.Refused("That account no longer exists.");
        if (user.KeycloakSubject is null)
            return UserAdminResult.Refused("That account is not linked to Keycloak.");
        if (allowedFrom is not null && !allowedFrom.Contains(user.Status))
            return UserAdminResult.Refused(wrongStatusMessage ?? "The account is not in the required state.");
        return null;
    }

    private async Task SetStatusAsync(
        long id, UserStatus newStatus, DateTimeOffset? deletedAt, DateTimeOffset? purgeAfter, CancellationToken ct,
        bool announceMembers = false)
    {
        var rows = await users.SetStatusAsync(id, newStatus, deletedAt, purgeAfter, ct);
        status.Evict(id);
        if (rows == 0)
            throw new AccountGoneException();
        if (announceMembers)
            await AnnounceMembersAsync(id);
    }

    private async Task<UserAdminResult> WithAccountAsync(
        long id, long actingUserId, CancellationToken ct, Func<User, Task> action,
        UserStatus[]? allowedFrom = null, string? wrongStatusMessage = null)
    {
        if (await ActorInactiveAsync(actingUserId, ct) is { } inactive)
            return inactive;
        var user = await users.GetAsync(id, ct);
        if (Guard(user, allowedFrom, wrongStatusMessage) is { } refused)
            return refused;
        try
        {
            await action(user!);
            return UserAdminResult.Ok();
        }
        catch (AccountGoneException)
        {
            return UserAdminResult.Failed("The account no longer exists.");
        }
        catch (KeycloakAdminException ex)
        {
            logger.LogWarning(ex, "Keycloak call failed for user {UserId}", id);
            return UserAdminResult.Failed(ex.Message);
        }
    }
}