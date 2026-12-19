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
    public async Task Timeout_from_resilience_pipeline_becomes_KeycloakAdminException()
    {
        var client = StubClient(_ => throw new Polly.Timeout.TimeoutRejectedException("timed out"));
        var act = () => client.FindUserIdByUsernameAsync("x", TestContext.Current.CancellationToken);
        var ex = (await act.Should().ThrowAsync<KeycloakAdminException>()).Which;
        ex.Message.Should().NotContain("very-secret");
    }

    [Fact]
    public async Task Malformed_json_response_becomes_KeycloakAdminException()
    {
        var client = StubClient(r => r.RequestUri!.AbsolutePath.EndsWith("/token", StringComparison.Ordinal)
            ? Json("""{"access_token":"t","expires_in":300}""")
            : Json("{ not json"));
        var act = () => client.FindUserIdByUsernameAsync("x", TestContext.Current.CancellationToken);
        await act.Should().ThrowAsync<KeycloakAdminException>();
    }

    [Fact]
    public async Task Malformed_token_response_becomes_KeycloakAdminException()
    {
        var client = StubClient(_ => Json("""{"unexpected":1}"""));
        var act = () => client.FindUserIdByUsernameAsync("x", TestContext.Current.CancellationToken);
        await act.Should().ThrowAsync<KeycloakAdminException>();
    }

    [Fact]
    public async Task Caller_cancellation_still_propagates_as_cancellation()
    {
        using var cts = new CancellationTokenSource();
        var client = StubClient(_ =>
        {
            cts.Cancel();
            throw new OperationCanceledException(cts.Token);
        });
        var act = () => client.FindUserIdByUsernameAsync("x", cts.Token);
        await act.Should().ThrowAsync<OperationCanceledException>();
    }

    [Fact]
    public async Task Disable_then_enable_keeps_username_and_email()
    {
        var client = NewClient();
        var name = NewName();
        var email = $"{name}@example.test";
        var id = await client.CreateUserAsync(name, email, TestContext.Current.CancellationToken);
        try
        {
            await client.SetEnabledAsync(id, false, TestContext.Current.CancellationToken);
            await client.SetEnabledAsync(id, true, TestContext.Current.CancellationToken);

            using var http = new HttpClient();
            var admin = await http.PostAsync($"{keycloak.BaseAddress}/realms/master/protocol/openid-connect/token",
                new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["grant_type"] = "password",
                    ["client_id"] = "admin-cli",
                    ["username"] = "admin",
                    ["password"] = "admin",
                }), TestContext.Current.CancellationToken);
            var adminToken = System.Text.Json.JsonDocument.Parse(await admin.Content.ReadAsStringAsync(TestContext.Current.CancellationToken))
                .RootElement.GetProperty("access_token").GetString();
            using var request = new HttpRequestMessage(HttpMethod.Get, $"{keycloak.BaseAddress}/admin/realms/Dnd/users/{id}");
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", adminToken);
            using var response = await http.SendAsync(request, TestContext.Current.CancellationToken);
            var user = System.Text.Json.JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)).RootElement;
            user.GetProperty("username").GetString().Should().Be(name);
            user.GetProperty("email").GetString().Should().Be(email);
            user.GetProperty("enabled").GetBoolean().Should().BeTrue();
        }
        finally
        {
            await client.DeleteUserAsync(id, TestContext.Current.CancellationToken);
        }
    }

    private static string NewName() => "adm" + Guid.NewGuid().ToString("N")[..10];

    [Fact]
    public async Task Create_find_and_delete_user()
    {
        var client = NewClient();
        var name = NewName();
        var id = await client.CreateUserAsync(name, $"{name}@example.test", TestContext.Current.CancellationToken);
        id.Should().NotBeNullOrWhiteSpace();
        (await client.FindUserIdByUsernameAsync(name, TestContext.Current.CancellationToken)).Should().Be(id);

        await client.DeleteUserAsync(id, TestContext.Current.CancellationToken);
        (await client.FindUserIdByUsernameAsync(name, TestContext.Current.CancellationToken)).Should().BeNull();
    }

    [Fact]
    public async Task Create_duplicate_throws_conflict()
    {
        var client = NewClient();
        var name = NewName();
        var id = await client.CreateUserAsync(name, $"{name}@example.test", TestContext.Current.CancellationToken);
        try
        {
            var act = () => client.CreateUserAsync(name, $"{name}@example.test", TestContext.Current.CancellationToken);
            await act.Should().ThrowAsync<KeycloakConflictException>();
        }
        finally
        {
            await client.DeleteUserAsync(id, TestContext.Current.CancellationToken);
        }
    }

    [Fact]
    public async Task Disable_then_enable_user()
    {
        var client = NewClient();
        var name = NewName();
        var id = await client.CreateUserAsync(name, $"{name}@example.test", TestContext.Current.CancellationToken);
        try
        {
            await client.SetEnabledAsync(id, false, TestContext.Current.CancellationToken);
            await client.LogoutAsync(id, TestContext.Current.CancellationToken);
            await client.SetEnabledAsync(id, true, TestContext.Current.CancellationToken);
        }
        finally
        {
            await client.DeleteUserAsync(id, TestContext.Current.CancellationToken);
        }
    }

    [Fact]
    public async Task Add_and_remove_realm_role_changes_membership()
    {
        var client = NewClient();
        var name = NewName();
        var id = await client.CreateUserAsync(name, $"{name}@example.test", TestContext.Current.CancellationToken);
        try
        {
            (await client.GetRealmRoleMemberIdsAsync("dnd-admin", TestContext.Current.CancellationToken)).Should().NotContain(id);
            await client.AddRealmRoleAsync(id, "dnd-admin", TestContext.Current.CancellationToken);
            (await client.GetRealmRoleMemberIdsAsync("dnd-admin", TestContext.Current.CancellationToken)).Should().Contain(id);
            await client.RemoveRealmRoleAsync(id, "dnd-admin", TestContext.Current.CancellationToken);
            (await client.GetRealmRoleMemberIdsAsync("dnd-admin", TestContext.Current.CancellationToken)).Should().NotContain(id);
        }
        finally
        {
            await client.DeleteUserAsync(id, TestContext.Current.CancellationToken);
        }
    }

    [Fact]
    public async Task Set_temporary_password_succeeds()
    {
        var client = NewClient();
        var name = NewName();
        var id = await client.CreateUserAsync(name, $"{name}@example.test", TestContext.Current.CancellationToken);
        try
        {
            await client.SetTemporaryPasswordAsync(id, "Temp-Passw0rd!", TestContext.Current.CancellationToken);
        }
        finally
        {
            await client.DeleteUserAsync(id, TestContext.Current.CancellationToken);
        }
    }

    [Fact]
    public async Task Delete_missing_user_is_not_an_error()
    {
        var client = NewClient();
        await client.DeleteUserAsync(Guid.NewGuid().ToString(), TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Send_update_password_email_without_smtp_throws_KeycloakAdminException()
    {
        var client = NewClient();
        var name = NewName();
        var id = await client.CreateUserAsync(name, $"{name}@example.test", TestContext.Current.CancellationToken);
        try
        {
            var act = () => client.SendUpdatePasswordEmailAsync(id, TestContext.Current.CancellationToken);
            await act.Should().ThrowAsync<KeycloakAdminException>();
        }
        finally
        {
            await client.DeleteUserAsync(id, TestContext.Current.CancellationToken);
        }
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
