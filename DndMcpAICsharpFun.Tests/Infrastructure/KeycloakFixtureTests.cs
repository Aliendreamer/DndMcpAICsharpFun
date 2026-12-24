using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

using AwesomeAssertions;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Infrastructure;

[Collection("keycloak")]
public sealed class KeycloakFixtureTests(KeycloakFixture keycloak)
{
    [Fact]
    public async Task The_realm_lets_an_MCP_client_register_sign_in_and_stay_signed_in()
    {
        // Keycloak stays between runs and caps self-registered clients, so this test's clients go before and after.
        await RemoveRegisteredClientsAsync();
        try
        {
            await AnonymousClientRegistration_ClientGetsMcpAudience();
            await DndMcp_LoopbackRedirectWithPort_Accepted("http://127.0.0.1:53123/callback");
            await DndMcp_LoopbackRedirectWithPort_Accepted("http://[::1]:53123/callback");
            await AnonymousClientRegistration_RegularUser_GetsOfflineRefreshToken();
            await AnonymousRegistrationPolicies_ArePresentAfterImport();
        }
        finally
        {
            await RemoveRegisteredClientsAsync();
        }
    }

    private async Task RemoveRegisteredClientsAsync()
    {
        var ct = TestContext.Current.CancellationToken;
        using var http = new HttpClient();
        http.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", await AdminTokenAsync(http, ct));
        var clients = await http.GetFromJsonAsync<JsonElement>($"{keycloak.BaseAddress}/admin/realms/Dnd/clients", ct);
        foreach (var client in clients.EnumerateArray())
        {
            if (!client.TryGetProperty("name", out var name) || name.GetString() is not ("mcp-audience-test" or "mcp-offline-test"))
                continue;
            using var deleted = await http.DeleteAsync(
                $"{keycloak.BaseAddress}/admin/realms/Dnd/clients/{client.GetProperty("id").GetString()}", ct);
            deleted.EnsureSuccessStatusCode();
        }
    }

    private async Task AnonymousClientRegistration_ClientGetsMcpAudience()
    {
        var ct = TestContext.Current.CancellationToken;
        using var http = new HttpClient();

        // Registering with the password grant lets the test drive a token for the self-registered client.
        using var response = await http.PostAsJsonAsync(
            $"{keycloak.Authority}/clients-registrations/openid-connect",
            new
            {
                client_name = "mcp-audience-test",
                redirect_uris = new[] { "http://127.0.0.1:33334/callback" },
                grant_types = new[] { "password" },
                token_endpoint_auth_method = "none",
            },
            ct);
        response.IsSuccessStatusCode.Should().BeTrue(await response.Content.ReadAsStringAsync(ct));
        var registered = await response.Content.ReadFromJsonAsync<JsonElement>(ct);
        var clientId = registered.GetProperty("client_id").GetString()!;

        // The Consent Required policy forces consent on self-registered clients, which blocks the password grant.
        // Lift it for this one client through the admin API so the token can be requested.
        var adminToken = await AdminTokenAsync(http, ct);
        using var find = new HttpRequestMessage(HttpMethod.Get, $"{keycloak.BaseAddress}/admin/realms/Dnd/clients?clientId={clientId}");
        find.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", adminToken);
        using var findResponse = await http.SendAsync(find, ct);
        findResponse.EnsureSuccessStatusCode();
        var client = (await findResponse.Content.ReadFromJsonAsync<JsonElement>(ct))[0];
        var internalId = client.GetProperty("id").GetString();
        using var update = new HttpRequestMessage(HttpMethod.Put, $"{keycloak.BaseAddress}/admin/realms/Dnd/clients/{internalId}")
        {
            Content = JsonContent.Create(new { clientId, consentRequired = false }),
        };
        update.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", adminToken);
        using var updateResponse = await http.SendAsync(update, ct);
        updateResponse.EnsureSuccessStatusCode();

        var payload = Payload(await keycloak.GetAccessTokenAsync(clientId, KeycloakFixture.AdminUser, ct));
        Strings(payload, "aud").Should().Contain(KeycloakFixture.McpAudience);
    }

    private async Task DndMcp_LoopbackRedirectWithPort_Accepted(string redirectUri)
    {
        var ct = TestContext.Current.CancellationToken;
        using var http = new HttpClient();

        var query = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["client_id"] = "dnd-mcp",
            ["redirect_uri"] = redirectUri,
            ["response_type"] = "code",
            ["scope"] = "openid",
            ["code_challenge"] = "E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM",
            ["code_challenge_method"] = "S256",
        });
        var url = $"{keycloak.Authority}/protocol/openid-connect/auth?{await query.ReadAsStringAsync(ct)}";

        using var response = await http.GetAsync(url, ct);
        var body = await response.Content.ReadAsStringAsync(ct);

        response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        body.Should().Contain("kc-form-login").And.NotContain("Invalid parameter");
    }

    private async Task AnonymousClientRegistration_RegularUser_GetsOfflineRefreshToken()
    {
        var ct = TestContext.Current.CancellationToken;
        using var http = new HttpClient();

        using var response = await http.PostAsJsonAsync(
            $"{keycloak.Authority}/clients-registrations/openid-connect",
            new
            {
                client_name = "mcp-offline-test",
                redirect_uris = new[] { "http://127.0.0.1:33335/callback" },
                grant_types = new[] { "password", "refresh_token" },
                token_endpoint_auth_method = "none",
            },
            ct);
        response.IsSuccessStatusCode.Should().BeTrue(await response.Content.ReadAsStringAsync(ct));
        var clientId = (await response.Content.ReadFromJsonAsync<JsonElement>(ct)).GetProperty("client_id").GetString()!;

        var adminToken = await AdminTokenAsync(http, ct);

        // Lift the Consent Required policy for this one client so the password grant can run (as in the audience test).
        using var find = new HttpRequestMessage(HttpMethod.Get, $"{keycloak.BaseAddress}/admin/realms/Dnd/clients?clientId={clientId}");
        find.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", adminToken);
        using var findResponse = await http.SendAsync(find, ct);
        findResponse.EnsureSuccessStatusCode();
        var internalId = (await findResponse.Content.ReadFromJsonAsync<JsonElement>(ct))[0].GetProperty("id").GetString();
        using var update = new HttpRequestMessage(HttpMethod.Put, $"{keycloak.BaseAddress}/admin/realms/Dnd/clients/{internalId}")
        {
            Content = JsonContent.Create(new { clientId, consentRequired = false }),
        };
        update.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", adminToken);
        using var updateResponse = await http.SendAsync(update, ct);
        updateResponse.EnsureSuccessStatusCode();

        // A fresh user with no explicit roles: only the realm's default roles apply (the seeded users hold offline_access directly).
        var username = $"plain-{Guid.NewGuid():N}";
        using var createUser = new HttpRequestMessage(HttpMethod.Post, $"{keycloak.BaseAddress}/admin/realms/Dnd/users")
        {
            Content = JsonContent.Create(new
            {
                username,
                enabled = true,
                emailVerified = true,
                email = $"{username}@example.test",
                firstName = "Plain",
                lastName = "User",
                credentials = new[] { new { type = "password", value = username, temporary = false } },
            }),
        };
        createUser.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", adminToken);
        using var createResponse = await http.SendAsync(createUser, ct);
        createResponse.EnsureSuccessStatusCode();

        using var tokenResponse = await http.PostAsync(
            $"{keycloak.Authority}/protocol/openid-connect/token",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "password",
                ["client_id"] = clientId,
                ["username"] = username,
                ["password"] = username,
                ["scope"] = "openid offline_access",
            }),
            ct);
        var body = await tokenResponse.Content.ReadAsStringAsync(ct);
        tokenResponse.IsSuccessStatusCode.Should().BeTrue(body);

        var tokenJson = JsonDocument.Parse(body).RootElement;
        tokenJson.TryGetProperty("refresh_token", out var refreshElement).Should().BeTrue(body);
        var refresh = refreshElement.GetString()!;
        Payload(refresh).GetProperty("typ").GetString().Should().Be("Offline");
    }

    private async Task AnonymousRegistrationPolicies_ArePresentAfterImport()
    {
        var ct = TestContext.Current.CancellationToken;
        using var http = new HttpClient();

        var adminToken = await AdminTokenAsync(http, ct);

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"{keycloak.BaseAddress}/admin/realms/Dnd/components?type=org.keycloak.services.clientregistration.policy.ClientRegistrationPolicy");
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", adminToken);
        using var response = await http.SendAsync(request, ct);
        response.EnsureSuccessStatusCode();
        var components = await response.Content.ReadFromJsonAsync<JsonElement>(ct);

        var anonymous = components.EnumerateArray()
            .Where(c => c.GetProperty("subType").GetString() == "anonymous")
            .Select(c => c.GetProperty("providerId").GetString())
            .ToList();

        anonymous.Should().Contain(["trusted-hosts", "max-clients", "allowed-protocol-mappers", "allowed-client-templates"]);
    }

    private async Task<string> AdminTokenAsync(HttpClient http, CancellationToken ct)
    {
        using var response = await http.PostAsync(
            $"{keycloak.BaseAddress}/realms/master/protocol/openid-connect/token",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "password",
                ["client_id"] = "admin-cli",
                ["username"] = "admin",
                ["password"] = "admin",
            }),
            ct);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<JsonElement>(ct)).GetProperty("access_token").GetString()!;
    }

    private static JsonElement Payload(string jwt)
    {
        var part = jwt.Split('.')[1].Replace('-', '+').Replace('_', '/');
        part = part.PadRight(part.Length + ((4 - (part.Length % 4)) % 4), '=');
        return JsonDocument.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(part))).RootElement.Clone();
    }

    private static string[] Strings(JsonElement payload, string claim)
    {
        if (!payload.TryGetProperty(claim, out var value))
        {
            return [];
        }

        return value.ValueKind == JsonValueKind.Array
            ? [.. value.EnumerateArray().Select(e => e.GetString()!)]
            : [value.GetString()!];
    }
}
