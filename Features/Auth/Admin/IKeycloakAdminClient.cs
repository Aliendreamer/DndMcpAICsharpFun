namespace DndMcpAICsharpFun.Features.Auth.Admin;

/// <summary>Keycloak admin REST calls made with the <c>dnd-web</c> service account.</summary>
public interface IKeycloakAdminClient
{
    Task<string> CreateUserAsync(string username, string email, CancellationToken ct);      // returns Keycloak id
    Task<string?> FindUserIdByUsernameAsync(string username, CancellationToken ct);
    Task SetEnabledAsync(string userId, bool enabled, CancellationToken ct);
    Task LogoutAsync(string userId, CancellationToken ct);
    Task SendUpdatePasswordEmailAsync(string userId, CancellationToken ct);
    Task SetTemporaryPasswordAsync(string userId, string password, CancellationToken ct);
    Task AddRealmRoleAsync(string userId, string role, CancellationToken ct);
    Task RemoveRealmRoleAsync(string userId, string role, CancellationToken ct);
    Task<IReadOnlySet<string>> GetRealmRoleMemberIdsAsync(string role, CancellationToken ct);
    Task DeleteUserAsync(string userId, CancellationToken ct);                               // 404 = success
}