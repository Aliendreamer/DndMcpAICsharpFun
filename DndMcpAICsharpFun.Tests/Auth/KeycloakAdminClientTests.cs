using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Auth.Admin;
using DndMcpAICsharpFun.Tests.Infrastructure;

using Microsoft.Extensions.Options;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Auth;

[Collection("keycloak")]
public sealed class KeycloakAdminClientTests(KeycloakFixture keycloak)
{
    private sealed class SingleClientFactory : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => new();
    }

    private KeycloakAdminClient NewClient() => new(
        new SingleClientFactory(),
        Options.Create(new KeycloakOptions
        {
            Authority = keycloak.Authority,
            ClientId = KeycloakFixture.WebClientId,
            ClientSecret = KeycloakFixture.WebClientSecret,
        }),
        TimeProvider.System);

    private sealed class StubFactory(Func<HttpRequestMessage, HttpResponseMessage> respond) : IHttpClientFactory
    {
        private sealed class Handler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
                Task.FromResult(respond(request));
        }

        public HttpClient CreateClient(string name) => new(new Handler(respond));
    }

    private static KeycloakAdminClient StubClient(Func<HttpRequestMessage, HttpResponseMessage> respond) => new(
        new StubFactory(respond),
        Options.Create(new KeycloakOptions { Authority = "http://kc.test/realms/Dnd", ClientId = "dnd-web", ClientSecret = "very-secret" }),
        TimeProvider.System);

    private static HttpResponseMessage Json(string body) =>
        new(System.Net.HttpStatusCode.OK) { Content = new StringContent(body, System.Text.Encoding.UTF8, "application/json") };

    [Fact]
    public async Task A_timeout_or_an_unreadable_answer_is_a_KeycloakAdminException_without_the_secret_and_a_cancellation_is_not()
    {
        var ct = TestContext.Current.CancellationToken;
        var timedOut = () => StubClient(_ => throw new Polly.Timeout.TimeoutRejectedException("timed out"))
            .FindUserIdByUsernameAsync("x", ct);
        (await timedOut.Should().ThrowAsync<KeycloakAdminException>()).Which.Message.Should().NotContain("very-secret");

        var badAnswer = () => StubClient(r => r.RequestUri!.AbsolutePath.EndsWith("/token", StringComparison.Ordinal)
            ? Json("""{"access_token":"t","expires_in":300}""")
            : Json("{ not json")).FindUserIdByUsernameAsync("x", ct);
        await badAnswer.Should().ThrowAsync<KeycloakAdminException>();

        var badToken = () => StubClient(_ => Json("""{"unexpected":1}""")).FindUserIdByUsernameAsync("x", ct);
        await badToken.Should().ThrowAsync<KeycloakAdminException>();

        using var cts = new CancellationTokenSource();
        var cancelled = () => StubClient(_ =>
        {
            cts.Cancel();
            throw new OperationCanceledException(cts.Token);
        }).FindUserIdByUsernameAsync("x", cts.Token);
        await cancelled.Should().ThrowAsync<OperationCanceledException>();
    }

    private static string NewName() => "adm" + Guid.NewGuid().ToString("N")[..10];

    [Fact]
    public async Task A_users_account_is_created_disabled_enabled_given_a_role_and_deleted_in_the_real_realm()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = NewClient();
        var name = NewName();
        var email = $"{name}@example.test";
        var id = await client.CreateUserAsync(name, email, ct);
        try
        {
            (await client.FindUserIdByUsernameAsync(name, ct)).Should().Be(id);
            var again = () => client.CreateUserAsync(name, email, ct);
            await again.Should().ThrowAsync<KeycloakConflictException>();

            await client.SetEnabledAsync(id, false, ct);
            await client.LogoutAsync(id, ct);
            await client.SetEnabledAsync(id, true, ct);

            using var http = new HttpClient();
            var admin = await http.PostAsync($"{keycloak.BaseAddress}/realms/master/protocol/openid-connect/token",
                new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["grant_type"] = "password",
                    ["client_id"] = "admin-cli",
                    ["username"] = "admin",
                    ["password"] = "admin",
                }), ct);
            var adminToken = System.Text.Json.JsonDocument.Parse(await admin.Content.ReadAsStringAsync(ct))
                .RootElement.GetProperty("access_token").GetString();
            using var request = new HttpRequestMessage(HttpMethod.Get, $"{keycloak.BaseAddress}/admin/realms/Dnd/users/{id}");
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", adminToken);
            using var response = await http.SendAsync(request, ct);
            var user = System.Text.Json.JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct)).RootElement;
            user.GetProperty("username").GetString().Should().Be(name);
            user.GetProperty("email").GetString().Should().Be(email);
            user.GetProperty("enabled").GetBoolean().Should().BeTrue();

            (await client.GetRealmRoleMemberIdsAsync("dnd-admin", ct)).Should().NotContain(id);
            await client.AddRealmRoleAsync(id, "dnd-admin", ct);
            (await client.GetRealmRoleMemberIdsAsync("dnd-admin", ct)).Should().Contain(id);
            await client.RemoveRealmRoleAsync(id, "dnd-admin", ct);
            (await client.GetRealmRoleMemberIdsAsync("dnd-admin", ct)).Should().NotContain(id);

            await client.SetTemporaryPasswordAsync(id, "Temp-Passw0rd!", ct);

            // The test realm has no mail server.
            var mail = () => client.SendUpdatePasswordEmailAsync(id, ct);
            await mail.Should().ThrowAsync<KeycloakAdminException>();
        }
        finally
        {
            await client.DeleteUserAsync(id, ct);
        }

        (await client.FindUserIdByUsernameAsync(name, ct)).Should().BeNull();
        await client.DeleteUserAsync(Guid.NewGuid().ToString(), ct); // a missing user is not an error
    }

    [Fact]
    public async Task Password_email_asks_Keycloak_to_return_to_the_app()
    {
        Uri? sent = null;
        var client = new KeycloakAdminClient(
            new StubFactory(r =>
            {
                if (r.RequestUri!.AbsolutePath.EndsWith("/token", StringComparison.Ordinal))
                    return Json("""{"access_token":"t","expires_in":300}""");
                sent = r.RequestUri;
                return new HttpResponseMessage(System.Net.HttpStatusCode.NoContent);
            }),
            Options.Create(new KeycloakOptions
            {
                Authority = "http://kc.test/realms/Dnd",
                ClientId = "dnd-web",
                ClientSecret = "s",
                AppBaseUrl = "http://dnd.pcc.localhost/",
            }),
            TimeProvider.System);

        await client.SendUpdatePasswordEmailAsync("u1", TestContext.Current.CancellationToken);

        sent.Should().NotBeNull();
        sent!.AbsolutePath.Should().EndWith("/users/u1/execute-actions-email");
        sent.Query.Should().Be("?client_id=dnd-web&redirect_uri=http%3A%2F%2Fdnd.pcc.localhost%2F");
    }
}
