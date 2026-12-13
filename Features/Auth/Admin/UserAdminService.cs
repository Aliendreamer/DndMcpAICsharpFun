using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Auth.Admin;

/// <summary>
/// Orchestrates account administration across Keycloak (account store), the local Users table and the status cache.
/// Keycloak is called first; if it fails the local row is left unchanged and a failed result is returned.
/// </summary>
public sealed class UserAdminService(
    UserRepository users,
    IKeycloakAdminClient keycloak,
    UserStatusCache status,
    TimeProvider clock,
    ILogger<UserAdminService> logger)
{
    private const int PurgeAfterMonths = 6;

    /// <summary>Throws <see cref="KeycloakAdminException"/> when Keycloak is unreachable (the admin flags come from it); the Users page catches it.</summary>
    public async Task<IReadOnlyList<UserAccountView>> ListAsync(CancellationToken ct)
    {
        var accounts = await users.ListAccountsAsync(ct);
        var admins = await keycloak.GetRealmRoleMemberIdsAsync(KeycloakSignIn.AdminRole, ct);
        return accounts
            .Select(u => new UserAccountView(u.Id, u.Username, u.Email,
                u.KeycloakSubject is { } s && admins.Contains(s), u.Status, u.LastSignInAt, u.PurgeAfter))
            .ToList();
    }

    public async Task<UserAdminResult> CreateAsync(string username, string email, CancellationToken ct)
    {
        string subject;
        try
        {
            subject = await keycloak.CreateUserAsync(username, email, ct);
        }
        catch (KeycloakConflictException ex)
        {
            // Keycloak already holds it; never auto-link an existing account.
            logger.LogInformation("Create user {Username} refused by Keycloak: {Message}", username, ex.Message);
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
        return await RevokeAsync(id, UserStatus.Disabled, null, null, [UserStatus.Active, UserStatus.Disabled],
            "Only an active account can be disabled.", ct);
    }

    public Task<UserAdminResult> EnableAsync(long id, CancellationToken ct) =>
        WithAccountAsync(id, ct, async u =>
        {
            await keycloak.SetEnabledAsync(u.KeycloakSubject!, true, ct);
            await SetStatusAsync(id, UserStatus.Active, null, null, ct);
        }, [UserStatus.Disabled], "Only a disabled account can be enabled.");

    public Task<UserAdminResult> SendPasswordResetAsync(long id, CancellationToken ct) =>
        WithAccountAsync(id, ct, u => keycloak.SendUpdatePasswordEmailAsync(u.KeycloakSubject!, ct));

    /// <summary>Sets a temporary password Keycloak makes the user change at next sign-in. The password is never logged or stored.</summary>
    public Task<UserAdminResult> SetTemporaryPasswordAsync(long id, string password, CancellationToken ct) =>
        WithAccountAsync(id, ct, u => keycloak.SetTemporaryPasswordAsync(u.KeycloakSubject!, password, ct));

    public async Task<UserAdminResult> SetAdminAsync(long id, bool isAdmin, long actingUserId, CancellationToken ct)
    {
        if (!isAdmin && id == actingUserId)
            return UserAdminResult.Refused("You cannot remove your own admin role.");
        return await WithAccountAsync(id, ct, u => isAdmin
            ? keycloak.AddRealmRoleAsync(u.KeycloakSubject!, KeycloakSignIn.AdminRole, ct)
            : keycloak.RemoveRealmRoleAsync(u.KeycloakSubject!, KeycloakSignIn.AdminRole, ct));
    }

    public async Task<UserAdminResult> DeleteAsync(long id, long actingUserId, CancellationToken ct)
    {
        if (id == actingUserId)
            return UserAdminResult.Refused("You cannot delete your own account.");
        var now = clock.GetUtcNow();
        return await RevokeAsync(id, UserStatus.Deleted, now, now.AddMonths(PurgeAfterMonths),
            [UserStatus.Active, UserStatus.Disabled, UserStatus.Deleted],
            "Only an active, disabled or deleted account can be deleted.", ct);
    }

    public Task<UserAdminResult> RestoreAsync(long id, CancellationToken ct) =>
        WithAccountAsync(id, ct, async u =>
        {
            await keycloak.SetEnabledAsync(u.KeycloakSubject!, true, ct);
            await SetStatusAsync(id, UserStatus.Active, null, null, ct);
        }, [UserStatus.Deleted], "Only a deleted account can be restored.");

    /// <summary>
    /// Revoking action: the local status is the authoritative block, so it is written (and evicted) first;
    /// Keycloak is then disabled and its sessions ended. A Keycloak failure keeps the block and reports a partial outcome.
    /// </summary>
    private async Task<UserAdminResult> RevokeAsync(
        long id, UserStatus newStatus, DateTimeOffset? deletedAt, DateTimeOffset? purgeAfter,
        UserStatus[] allowedFrom, string wrongStatusMessage, CancellationToken ct)
    {
        var user = await users.GetAsync(id, ct);
        if (Guard(user, allowedFrom, wrongStatusMessage) is { } refused)
            return refused;
        // Already at the target status: this is a retry after a partial failure, so keep the status and dates
        // (no purge-date reset) and only redo the Keycloak calls.
        if (user!.Status != newStatus)
            await SetStatusAsync(id, newStatus, deletedAt, purgeAfter, ct);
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

    private async Task SetStatusAsync(long id, UserStatus newStatus, DateTimeOffset? deletedAt, DateTimeOffset? purgeAfter, CancellationToken ct)
    {
        await users.SetStatusAsync(id, newStatus, deletedAt, purgeAfter, ct);
        status.Evict(id);
    }

    private async Task<UserAdminResult> WithAccountAsync(
        long id, CancellationToken ct, Func<User, Task> action,
        UserStatus[]? allowedFrom = null, string? wrongStatusMessage = null)
    {
        var user = await users.GetAsync(id, ct);
        if (Guard(user, allowedFrom, wrongStatusMessage) is { } refused)
            return refused;
        try
        {
            await action(user!);
            return UserAdminResult.Ok();
        }
        catch (KeycloakAdminException ex)
        {
            logger.LogWarning(ex, "Keycloak call failed for user {UserId}", id);
            return UserAdminResult.Failed(ex.Message);
        }
    }
}