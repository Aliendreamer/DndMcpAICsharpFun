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
    public async Task Discovery_And_PasswordToken_Work()
    {
        var ct = TestContext.Current.CancellationToken;
        using var http = new HttpClient();

        var discovery = await http.GetFromJsonAsync<JsonElement>(
            $"{keycloak.Authority}/.well-known/openid-configuration", ct);
        discovery.GetProperty("issuer").GetString().Should().Be(keycloak.Authority);

        var payload = Payload(await keycloak.GetAccessTokenAsync("dnd-test", KeycloakFixture.AdminUser, ct));

        Strings(payload, "aud").Should().Contain(KeycloakFixture.McpAudience);
        payload.GetProperty("iss").GetString().Should().Be(keycloak.Authority);
        Strings(payload, "roles").Should().Contain("dnd-admin");
        payload.GetProperty("sub").GetString().Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task PlainUser_HasNoAdminRole_And_OtherRealm_HasOtherIssuer()
    {
        var ct = TestContext.Current.CancellationToken;

        var bob = Payload(await keycloak.GetAccessTokenAsync("dnd-test", KeycloakFixture.PlainUser, ct));
        Strings(bob, "roles").Should().NotContain("dnd-admin");

        var other = Payload(await keycloak.GetOtherRealmAccessTokenAsync(ct));
        other.GetProperty("iss").GetString().Should().Be(keycloak.OtherRealmAuthority);
    }

    [Fact]
    public async Task ShortLivedToken_ExpiresWithinTwoSeconds()
    {
        var ct = TestContext.Current.CancellationToken;
        var payload = Payload(await keycloak.GetShortLivedTokenAsync(ct));
        (payload.GetProperty("exp").GetInt64() - payload.GetProperty("iat").GetInt64()).Should().BeLessThanOrEqualTo(2);
    }

    [Fact]
    public async Task AnonymousClientRegistration_FromLocalhost_Succeeds()
    {
        var ct = TestContext.Current.CancellationToken;
        using var http = new HttpClient();

        using var response = await http.PostAsJsonAsync(
            $"{keycloak.Authority}/clients-registrations/openid-connect",
            new { client_name = "mcp-test", redirect_uris = new[] { "http://127.0.0.1:33333/callback" } },
            ct);

        response.IsSuccessStatusCode.Should().BeTrue(await response.Content.ReadAsStringAsync(ct));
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
