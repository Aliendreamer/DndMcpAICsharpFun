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
}