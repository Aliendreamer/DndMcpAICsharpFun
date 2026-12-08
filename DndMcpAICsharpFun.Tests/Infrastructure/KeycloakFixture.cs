using System.Net.Http.Json;
using System.Text.Json;

using DotNet.Testcontainers.Builders;

using Testcontainers.Keycloak;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Infrastructure;

/// <summary>
/// Starts one Keycloak container shared across the "keycloak" test collection, importing the
/// <c>Dnd</c> realm (the prod realm plus test clients/users) and an unrelated <c>Other</c> realm.
/// </summary>
public sealed class KeycloakFixture : IAsyncLifetime
{
    public const string McpAudience = "http://localhost:5101/mcp";
    public const string AdminUser = "alice";
    public const string PlainUser = "bob";

    private static readonly string FixtureDir = Path.Combine(AppContext.BaseDirectory, "Fixtures", "keycloak");

    private readonly HttpClient _http = new();

    public KeycloakContainer Container { get; } =
        new KeycloakBuilder("quay.io/keycloak/keycloak:26.0")
            .WithResourceMapping(FilePath.Of(Path.Combine(FixtureDir, "Dnd-test-realm.json")), DirectoryPath.Of("/opt/keycloak/data/import/"))
            .WithResourceMapping(FilePath.Of(Path.Combine(FixtureDir, "Other-test-realm.json")), DirectoryPath.Of("/opt/keycloak/data/import/"))
            .WithResourceMapping(FilePath.Of(Path.Combine(FixtureDir, "DndFront-test-realm.json")), DirectoryPath.Of("/opt/keycloak/data/import/"))
            .WithCommand("--import-realm")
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

    public async ValueTask InitializeAsync() => await Container.StartAsync();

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

    public async ValueTask DisposeAsync()
    {
        _http.Dispose();
        await Container.DisposeAsync();
    }
}

[CollectionDefinition("keycloak")]
public sealed class KeycloakCollection : ICollectionFixture<KeycloakFixture>;