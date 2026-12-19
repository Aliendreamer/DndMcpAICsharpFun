using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;

using Microsoft.Extensions.Options;

using Polly.Timeout;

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
    private sealed record TokenState(string Value, DateTimeOffset ExpiresAt);

    private volatile TokenState? _token;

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
        return await ParseAsync(response, users =>
        {
            foreach (var u in users.EnumerateArray())
            {
                if (string.Equals(u.GetProperty("username").GetString(), username, StringComparison.OrdinalIgnoreCase))
                    return u.GetProperty("id").GetString();
            }
            return null;
        }, "find user", ct);
    }

    public async Task SetEnabledAsync(string userId, bool enabled, CancellationToken ct) =>
        await SendCheckedAsync(HttpMethod.Put, $"/users/{Id(userId)}", new { enabled }, "set user enabled", ct);

    public async Task LogoutAsync(string userId, CancellationToken ct) =>
        await SendCheckedAsync(HttpMethod.Post, $"/users/{Id(userId)}/logout", null, "log user out", ct);

    public async Task SendUpdatePasswordEmailAsync(string userId, CancellationToken ct) =>
        await SendCheckedAsync(HttpMethod.Put, $"/users/{Id(userId)}/execute-actions-email"
            + $"?client_id={Uri.EscapeDataString(Opts.ClientId)}&redirect_uri={Uri.EscapeDataString(Opts.AppBaseUrl)}",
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
            var count = await ParseAsync(response, page =>
            {
                var n = 0;
                foreach (var u in page.EnumerateArray())
                {
                    n++;
                    ids.Add(u.GetProperty("id").GetString()!);
                }
                return n;
            }, "list role members", ct);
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
        try
        {
            return JsonNode.Parse(await response.Content.ReadAsStringAsync(ct))!;
        }
        catch (Exception ex) when (IsTransport(ex, ct))
        {
            throw Unreachable(ex);
        }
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
            var token = await GetTokenAsync(ct);
            var response = await SendOnceAsync(token, method, path, body, ct);
            if (response.StatusCode != HttpStatusCode.Unauthorized)
                return response;

            // The cached token may have been revoked; fetch a fresh one once.
            response.Dispose();
            InvalidateToken(token);
            return await SendOnceAsync(await GetTokenAsync(ct), method, path, body, ct);
        }
        catch (HttpRequestException ex)
        {
            throw new KeycloakAdminException($"Keycloak is unreachable: {ex.Message}", ex);
        }
        catch (TimeoutRejectedException ex)
        {
            throw new KeycloakAdminException("Keycloak did not answer in time.", ex);
        }
        catch (OperationCanceledException ex) when (!ct.IsCancellationRequested)
        {
            // Not the caller's cancellation: an HttpClient or resilience timeout.
            throw new KeycloakAdminException("Keycloak did not answer in time.", ex);
        }
    }

    private async Task<HttpResponseMessage> SendOnceAsync(
        TokenState token, HttpMethod method, string path, object? body, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(method, AdminBase + path);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.Value);
        if (body is not null)
            request.Content = JsonContent.Create(body, body.GetType());
        return await httpClientFactory.CreateClient(ClientName).SendAsync(request, ct);
    }

    /// <summary>Drops the cached token only if it is still the one that was rejected.</summary>
    private void InvalidateToken(TokenState rejected) =>
        Interlocked.CompareExchange(ref _token, null, rejected);

    private async Task<TokenState> GetTokenAsync(CancellationToken ct)
    {
        if (_token is { } cached && time.GetUtcNow() < cached.ExpiresAt)
            return cached;

        await _tokenLock.WaitAsync(ct);
        try
        {
            if (_token is { } again && time.GetUtcNow() < again.ExpiresAt)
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

            var state = await ParseAsync(response, json => new TokenState(
                json.GetProperty("access_token").GetString()!,
                time.GetUtcNow().AddSeconds(json.GetProperty("expires_in").GetInt32()) - TokenSafetyMargin),
                "read the service-account token", ct);
            _token = state;
            return state;
        }
        finally
        {
            _tokenLock.Release();
        }
    }

    /// <summary>Reads a JSON body; a malformed or unexpected shape becomes a readable <see cref="KeycloakAdminException"/>.</summary>
    private static async Task<T> ParseAsync<T>(HttpResponseMessage response, Func<JsonElement, T> read, string action, CancellationToken ct)
    {
        try
        {
            var json = await response.Content.ReadFromJsonAsync<JsonElement>(ct);
            return read(json);
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException or NullReferenceException)
        {
            throw new KeycloakAdminException($"Keycloak sent a response that could not be understood while trying to {action}.", ex);
        }
        catch (Exception ex) when (IsTransport(ex, ct))
        {
            throw Unreachable(ex);
        }
    }

    // A body read can fail like the send did: connection reset, resilience timeout, client timeout.
    private static bool IsTransport(Exception ex, CancellationToken ct) =>
        ex is HttpRequestException or TimeoutRejectedException
        || (ex is OperationCanceledException && !ct.IsCancellationRequested);

    private static KeycloakAdminException Unreachable(Exception ex) => ex is HttpRequestException
        ? new KeycloakAdminException($"Keycloak is unreachable: {ex.Message}", ex)
        : new KeycloakAdminException("Keycloak did not answer in time.", ex);

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, string action, CancellationToken ct)
    {
        if (response.IsSuccessStatusCode)
            return;

        string detail;
        try
        {
            detail = await response.Content.ReadAsStringAsync(ct);
        }
        catch (Exception ex) when (IsTransport(ex, ct))
        {
            throw Unreachable(ex);
        }
        if (detail.Length > 300)
            detail = detail[..300];
        throw new KeycloakAdminException(
            $"Keycloak could not {action} ({(int)response.StatusCode} {response.ReasonPhrase}). {detail}".TrimEnd());
    }
}