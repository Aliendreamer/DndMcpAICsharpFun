using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.Auth.Admin;

/// <summary>
/// Small client over Keycloak's admin REST API, authenticated with a client-credentials token of the
/// <c>dnd-web</c> service account (cached until 30 s before it expires).
/// </summary>
public sealed class KeycloakAdminClient(
    IHttpClientFactory httpClientFactory,
    IOptions<KeycloakOptions> options,
    TimeProvider time) : IKeycloakAdminClient
{
    public const string ClientName = "keycloak-admin";
    private static readonly TimeSpan TokenSafetyMargin = TimeSpan.FromSeconds(30);
    private const int RoleMemberPageSize = 100;

    private readonly SemaphoreSlim _tokenLock = new(1, 1);
    private string? _token;
    private DateTimeOffset _tokenExpiresAt;

    private KeycloakOptions Opts => options.Value;

    private string RealmName => Opts.Authority.TrimEnd('/').Split('/')[^1];

    private string AdminBase
    {
        get
        {
            var authority = new Uri(Opts.Authority);
            return $"{authority.GetLeftPart(UriPartial.Authority)}/admin/realms/{Uri.EscapeDataString(RealmName)}";
        }
    }

    public async Task<string> CreateUserAsync(string username, string email, CancellationToken ct)
    {
        using var response = await SendAsync(HttpMethod.Post, "/users",
            new { username, email, enabled = true, emailVerified = true }, ct);
        if (response.StatusCode == HttpStatusCode.Conflict)
            throw new KeycloakConflictException($"A user with username '{username}' or email '{email}' already exists.");
        await EnsureSuccessAsync(response, "create user", ct);

        var id = response.Headers.Location?.Segments.LastOrDefault()?.Trim('/');
        if (string.IsNullOrWhiteSpace(id))
            throw new KeycloakAdminException("Keycloak created the user but did not return its id.");
        return id;
    }

    public async Task<string?> FindUserIdByUsernameAsync(string username, CancellationToken ct)
    {
        using var response = await SendAsync(HttpMethod.Get,
            $"/users?username={Uri.EscapeDataString(username)}&exact=true", null, ct);
        await EnsureSuccessAsync(response, "find user", ct);
        var users = await response.Content.ReadFromJsonAsync<JsonElement>(ct);
        foreach (var u in users.EnumerateArray())
        {
            if (string.Equals(u.GetProperty("username").GetString(), username, StringComparison.OrdinalIgnoreCase))
                return u.GetProperty("id").GetString();
        }
        return null;
    }

    public async Task SetEnabledAsync(string userId, bool enabled, CancellationToken ct) =>
        await SendCheckedAsync(HttpMethod.Put, $"/users/{Id(userId)}", new { enabled }, "set user enabled", ct);

    public async Task LogoutAsync(string userId, CancellationToken ct) =>
        await SendCheckedAsync(HttpMethod.Post, $"/users/{Id(userId)}/logout", null, "log user out", ct);

    public async Task SendUpdatePasswordEmailAsync(string userId, CancellationToken ct) =>
        await SendCheckedAsync(HttpMethod.Put, $"/users/{Id(userId)}/execute-actions-email",
            new[] { "UPDATE_PASSWORD" }, "send the password email", ct);

    public async Task SetTemporaryPasswordAsync(string userId, string password, CancellationToken ct) =>
        await SendCheckedAsync(HttpMethod.Put, $"/users/{Id(userId)}/reset-password",
            new { type = "password", value = password, temporary = true }, "set temporary password", ct);

    public async Task AddRealmRoleAsync(string userId, string role, CancellationToken ct) =>
        await SendCheckedAsync(HttpMethod.Post, $"/users/{Id(userId)}/role-mappings/realm",
            new[] { await GetRoleAsync(role, ct) }, "add role", ct);

    public async Task RemoveRealmRoleAsync(string userId, string role, CancellationToken ct) =>
        await SendCheckedAsync(HttpMethod.Delete, $"/users/{Id(userId)}/role-mappings/realm",
            new[] { await GetRoleAsync(role, ct) }, "remove role", ct);

    public async Task<IReadOnlySet<string>> GetRealmRoleMemberIdsAsync(string role, CancellationToken ct)
    {
        var ids = new HashSet<string>(StringComparer.Ordinal);
        for (var first = 0; ; first += RoleMemberPageSize)
        {
            using var response = await SendAsync(HttpMethod.Get,
                $"/roles/{Uri.EscapeDataString(role)}/users?first={first}&max={RoleMemberPageSize}", null, ct);
            await EnsureSuccessAsync(response, "list role members", ct);
            var page = await response.Content.ReadFromJsonAsync<JsonElement>(ct);
            var count = 0;
            foreach (var u in page.EnumerateArray())
            {
                count++;
                ids.Add(u.GetProperty("id").GetString()!);
            }
            if (count == 0)
                return ids;
        }
    }

    public async Task DeleteUserAsync(string userId, CancellationToken ct)
    {
        using var response = await SendAsync(HttpMethod.Delete, $"/users/{Id(userId)}", null, ct);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return;
        await EnsureSuccessAsync(response, "delete user", ct);
    }

    private static string Id(string userId) => Uri.EscapeDataString(userId);

    private async Task<JsonNode> GetRoleAsync(string role, CancellationToken ct)
    {
        using var response = await SendAsync(HttpMethod.Get, $"/roles/{Uri.EscapeDataString(role)}", null, ct);
        await EnsureSuccessAsync(response, $"look up role '{role}'", ct);
        return JsonNode.Parse(await response.Content.ReadAsStringAsync(ct))!;
    }

    private async Task SendCheckedAsync(HttpMethod method, string path, object? body, string action, CancellationToken ct)
    {
        using var response = await SendAsync(method, path, body, ct);
        await EnsureSuccessAsync(response, action, ct);
    }

    private async Task<HttpResponseMessage> SendAsync(HttpMethod method, string path, object? body, CancellationToken ct)
    {
        try
        {
            var response = await SendOnceAsync(method, path, body, ct);
            if (response.StatusCode != HttpStatusCode.Unauthorized)
                return response;

            // The cached token may have been revoked; fetch a fresh one once.
            response.Dispose();
            InvalidateToken();
            return await SendOnceAsync(method, path, body, ct);
        }
        catch (HttpRequestException ex)
        {
            throw new KeycloakAdminException($"Keycloak is unreachable: {ex.Message}", ex);
        }
    }

    private async Task<HttpResponseMessage> SendOnceAsync(HttpMethod method, string path, object? body, CancellationToken ct)
    {
        var token = await GetTokenAsync(ct);
        using var request = new HttpRequestMessage(method, AdminBase + path);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (body is not null)
            request.Content = JsonContent.Create(body, body.GetType());
        return await httpClientFactory.CreateClient(ClientName).SendAsync(request, ct);
    }

    private void InvalidateToken()
    {
        _token = null;
    }

    private async Task<string> GetTokenAsync(CancellationToken ct)
    {
        if (_token is { } cached && time.GetUtcNow() < _tokenExpiresAt)
            return cached;

        await _tokenLock.WaitAsync(ct);
        try
        {
            if (_token is { } again && time.GetUtcNow() < _tokenExpiresAt)
                return again;

            using var response = await httpClientFactory.CreateClient(ClientName).PostAsync(
                $"{Opts.Authority.TrimEnd('/')}/protocol/openid-connect/token",
                new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["grant_type"] = "client_credentials",
                    ["client_id"] = Opts.ClientId,
                    ["client_secret"] = Opts.ClientSecret,
                }),
                ct);
            if (!response.IsSuccessStatusCode)
                throw new KeycloakAdminException(
                    $"Keycloak refused the service-account token ({(int)response.StatusCode}). Check the dnd-web client secret and service account.");

            var json = await response.Content.ReadFromJsonAsync<JsonElement>(ct);
            var expiresIn = json.GetProperty("expires_in").GetInt32();
            _tokenExpiresAt = time.GetUtcNow().AddSeconds(expiresIn) - TokenSafetyMargin;
            _token = json.GetProperty("access_token").GetString()!;
            return _token;
        }
        finally
        {
            _tokenLock.Release();
        }
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, string action, CancellationToken ct)
    {
        if (response.IsSuccessStatusCode)
            return;

        var detail = await response.Content.ReadAsStringAsync(ct);
        if (detail.Length > 300)
            detail = detail[..300];
        throw new KeycloakAdminException(
            $"Keycloak could not {action} ({(int)response.StatusCode} {response.ReasonPhrase}). {detail}".TrimEnd());
    }
}