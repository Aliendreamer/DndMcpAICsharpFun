using System.Net.Http.Json;
using System.Text.Json;

using DotNet.Testcontainers.Builders;

using Testcontainers.Keycloak;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Infrastructure;

/// <summary>
/// Starts one Keycloak container shared across the "keycloak" test collection, importing the
/// <c>Dnd</c> realm (the prod realm plus test clients/users) and an unrelated <c>Other</c> realm. The container outlives the
/// run (<see cref="KeptContainers"/>), so a test uses names of its own and puts back what it changes.
/// </summary>
public sealed class KeycloakFixture : IAsyncLifetime
{
    public const string McpAudience = "http://localhost:5101/mcp";
    public const string AdminUser = "alice";
    public const string PlainUser = "bob";
    public const string WebClientId = "dnd-web";
    public const string WebClientSecret = "test-secret";

    private const string Image = "quay.io/keycloak/keycloak:26.0";

    private static readonly string FixtureDir = Path.Combine(AppContext.BaseDirectory, "Fixtures", "keycloak");

    private readonly HttpClient _http = new();

    public KeycloakContainer Container { get; } =
        new KeycloakBuilder(Image)
            .WithResourceMapping(FilePath.Of(Path.Combine(FixtureDir, "Dnd-test-realm.json")), DirectoryPath.Of("/opt/keycloak/data/import/"))
            .WithResourceMapping(FilePath.Of(Path.Combine(FixtureDir, "Other-test-realm.json")), DirectoryPath.Of("/opt/keycloak/data/import/"))
            .WithResourceMapping(FilePath.Of(Path.Combine(FixtureDir, "DndFront-test-realm.json")), DirectoryPath.Of("/opt/keycloak/data/import/"))
            .WithCommand("--import-realm")
            .WithLabel(KeptContainers.Label, "keycloak")
            .WithReuse(_ => KeptContainers.Fingerprint(Image, Directory.GetFiles(FixtureDir, "*.json")))
            .Build();

    /// <summary>Base address of the container as seen from the test process.</summary>
    public string BaseAddress => Container.GetBaseAddress().TrimEnd('/');

    /// <summary>Issuer / realm URL of the <c>Dnd</c> realm.</summary>
    public string Authority => $"{BaseAddress}/realms/Dnd";

    /// <summary>Issuer / realm URL of the unrelated <c>Other</c> realm (wrong-issuer tests).</summary>
    public string OtherRealmAuthority => $"{BaseAddress}/realms/Other";

    /// <summary>Public issuer of the <c>DndFront</c> realm (its frontendUrl, a closed port; never reachable directly).</summary>
    public string FrontRealmPublicAuthority => "http://localhost:59999/realms/DndFront";

    /// <summary>Realm URL of <c>DndFront</c> through the container address.</summary>
    public string FrontRealmAuthority => $"{BaseAddress}/realms/DndFront";

    /// <summary>Access token from the DndFront realm, fetched via the container address (its <c>iss</c> is the public URL).</summary>
    public Task<string> GetFrontRealmAccessTokenAsync(CancellationToken ct) =>
        RequestTokenAsync(FrontRealmAuthority, "dnd-test", AdminUser, ct);

    public async ValueTask InitializeAsync()
    {
        await Container.StartAsync();
        await EnableWebServiceAccountAsync();
    }

    /// <summary>
    /// Turns on the <c>dnd-web</c> service account and grants it the user-management admin roles. Done through the
    /// admin API after startup: importing <c>serviceAccountsEnabled</c> in the realm file crashes Keycloak 26.0's import
    /// ("Session not bound to a realm").
    /// </summary>
    private async Task EnableWebServiceAccountAsync()
    {
        var admin = $"{BaseAddress}/admin/realms/Dnd";
        using var tokenResponse = await _http.PostAsync(
            $"{BaseAddress}/realms/master/protocol/openid-connect/token",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "password",
                ["client_id"] = "admin-cli",
                ["username"] = "admin",
                ["password"] = "admin",
            }));
        tokenResponse.EnsureSuccessStatusCode();
        var token = (await tokenResponse.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("access_token").GetString()!;

        async Task<JsonElement> SendAsync(HttpMethod method, string url, object? body = null)
        {
            using var request = new HttpRequestMessage(method, $"{admin}{url}");
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            if (body is not null)
            {
                request.Content = JsonContent.Create(body);
            }

            using var response = await _http.SendAsync(request);
            response.EnsureSuccessStatusCode();
            var text = await response.Content.ReadAsStringAsync();
            return text.Length == 0 ? default : JsonDocument.Parse(text).RootElement.Clone();
        }

        var web = (await SendAsync(HttpMethod.Get, $"/clients?clientId={WebClientId}"))[0];
        var webId = web.GetProperty("id").GetString()!;
        var webBody = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(web.GetRawText())!;
        webBody["serviceAccountsEnabled"] = JsonSerializer.SerializeToElement(true);
        await SendAsync(HttpMethod.Put, $"/clients/{webId}", webBody);

        var serviceUserId = (await SendAsync(HttpMethod.Get, $"/clients/{webId}/service-account-user")).GetProperty("id").GetString()!;
        var managementId = (await SendAsync(HttpMethod.Get, "/clients?clientId=realm-management"))[0].GetProperty("id").GetString()!;
        var roles = new List<JsonElement>();
        foreach (var role in new[] { "manage-users", "view-users", "query-users", "view-realm" })
        {
            roles.Add(await SendAsync(HttpMethod.Get, $"/clients/{managementId}/roles/{role}"));
        }

        await SendAsync(HttpMethod.Post, $"/users/{serviceUserId}/role-mappings/clients/{managementId}", roles);
    }

    /// <summary>Password-grant access token for <paramref name="username"/> (password equals the username).</summary>
    public Task<string> GetAccessTokenAsync(string clientId, string username, CancellationToken ct) =>
        RequestTokenAsync(Authority, clientId, username, ct);

    /// <summary>Access token from the Other realm (client <c>dnd-test</c>, user <c>alice</c>).</summary>
    public Task<string> GetOtherRealmAccessTokenAsync(CancellationToken ct) =>
        RequestTokenAsync(OtherRealmAuthority, "dnd-test", "alice", ct);

    /// <summary>Access token whose lifetime is at most two seconds (client <c>dnd-test-short</c>).</summary>
    public Task<string> GetShortLivedTokenAsync(CancellationToken ct) =>
        GetAccessTokenAsync("dnd-test-short", AdminUser, ct);

    private async Task<string> RequestTokenAsync(string authority, string clientId, string username, CancellationToken ct)
    {
        using var response = await _http.PostAsync(
            $"{authority}/protocol/openid-connect/token",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "password",
                ["client_id"] = clientId,
                ["username"] = username,
                ["password"] = username,
                ["scope"] = "openid",
            }),
            ct);
        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Token request for '{clientId}' failed with {(int)response.StatusCode}: {await response.Content.ReadAsStringAsync(ct)}");
        }

        var json = await response.Content.ReadFromJsonAsync<JsonElement>(ct);
        return json.GetProperty("access_token").GetString()!;
    }

    /// <summary>The container keeps running for the next run (<see cref="KeptContainers"/>).</summary>
    public ValueTask DisposeAsync()
    {
        _http.Dispose();
        return ValueTask.CompletedTask;
    }
}

/// <summary>All tests against Keycloak: one container, started once.</summary>
[CollectionDefinition(Name)]
public sealed class KeycloakCollection : ICollectionFixture<KeycloakFixture>
{
    public const string Name = "keycloak";
}
