using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Mcp;
using DndMcpAICsharpFun.Tests.Infrastructure;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;

namespace DndMcpAICsharpFun.Tests.Mcp;

/// <summary>
/// /mcp with the real <c>AddDndAuthentication</c> and <c>McpAuthMiddleware</c> against a real Keycloak (realm Dnd).
/// Keycloak comes from the shared collection (it takes most of a minute to start); the database is a class fixture.
/// </summary>
[Collection(KeycloakCollection.Name)]
public sealed class McpBearerAuthTests(PostgresFixture pg, KeycloakFixture kc) : IAsyncLifetime, IClassFixture<PostgresFixture>
{
    private const string Shared = "shared-secret";
    private const string KeyHeader = "X-Mcp-Api-Key";

    private McpApiKeyRepository _keys = null!;
    private IHost _host = null!;
    private HttpClient _client = null!;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _keys = new McpApiKeyRepository(new TestDb(pg), TimeProvider.System, pg.Session);
        _host = await BuildHostAsync();
        _client = _host.GetTestClient();
    }

    public async ValueTask DisposeAsync()
    {
        _client.Dispose();
        await _host.StopAsync();
        _host.Dispose();
    }

    private async Task<IHost> BuildHostAsync(string? authority = null, string? backchannelUrl = null)
    {
        var settings = new Dictionary<string, string?>
        {
            ["Keycloak:Authority"] = authority ?? kc.Authority,
            ["Keycloak:RequireHttpsMetadata"] = "false",
            ["Keycloak:ClientSecret"] = "test-secret",
            ["Keycloak:McpAudience"] = KeycloakFixture.McpAudience,
        };
        if (backchannelUrl is not null)
            settings["Keycloak:BackchannelUrl"] = backchannelUrl;
        var config = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();

        var host = new HostBuilder()
            .ConfigureWebHost(web => web
                .UseTestServer()
                .ConfigureServices(s =>
                {
                    s.AddDndAuthentication(config);
                    // The address nobody answers on: give up soon. On WSL a closed port does not refuse, it stays silent,
                    // so the default would wait its whole minute.
                    if (authority is not null && backchannelUrl is null)
                        s.Configure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, o => o.BackchannelTimeout = TimeSpan.FromSeconds(2));
                    // Zero skew so a 1-2 second token is rejected as soon as it expires (production keeps the default).
                    s.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme,
                        o => o.TokenValidationParameters.ClockSkew = TimeSpan.Zero);
                    s.AddSingleton(_keys);
                    s.AddSingleton(new UserRepository(new TestDb(pg), TimeProvider.System));
                    s.AddSingleton(TimeProvider.System);
                    s.AddSingleton(Options.Create(new McpOptions { ApiKey = Shared }));
                    s.AddHttpContextAccessor();
                    s.AddScoped<IMcpCaller, McpCaller>();
                })
                .Configure(app =>
                {
                    app.UseAuthentication();
                    app.UseWhen(
                        ctx => ctx.Request.Path.StartsWithSegments("/mcp"),
                        b => b.UseMiddleware<McpAuthMiddleware>());
                    app.Run(ctx =>
                    {
                        var c = ctx.RequestServices.GetRequiredService<IMcpCaller>().Current;
                        var nameId = ctx.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                        return ctx.Response.WriteAsync(c is null ? "none" : $"{c.Kind}:{c.UserId}:{nameId}");
                    });
                }))
            .Build();
        await host.StartAsync();
        return host;
    }

    private async Task<HttpResponseMessage> CallAsync(string? bearer, string? key = null)
    {
        var req = new HttpRequestMessage(HttpMethod.Post, "/mcp");
        if (bearer is not null)
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearer);
        if (key is not null)
            req.Headers.TryAddWithoutValidation(KeyHeader, key);
        return await _client.SendAsync(req, TestContext.Current.CancellationToken);
    }

    private static string Subject(string token) => new JsonWebToken(token).Subject;

    [Fact]
    public async Task ValidToken_ActsAsLocalUser()
    {
        var token = await kc.GetAccessTokenAsync("dnd-test", KeycloakFixture.AdminUser, TestContext.Current.CancellationToken);

        var res = await CallAsync(token);

        res.StatusCode.Should().Be(HttpStatusCode.OK);
        await using var db = pg.NewContext();
        var sub = Subject(token);
        var user = await db.Users.SingleAsync(u => u.KeycloakSubject == sub, TestContext.Current.CancellationToken);
        user.Username.Should().Be(KeycloakFixture.AdminUser);
        (await res.Content.ReadAsStringAsync(TestContext.Current.CancellationToken))
            .Should().Be($"User:{user.Id}:mcp-user:{user.Id}");
    }

    [Theory]
    [InlineData(UserStatus.Disabled)]
    [InlineData(UserStatus.Deleted)]
    public async Task ValidToken_OfInactiveUser_Is401(UserStatus status)
    {
        var token = await kc.GetAccessTokenAsync("dnd-test", KeycloakFixture.AdminUser, TestContext.Current.CancellationToken);
        (await CallAsync(token)).StatusCode.Should().Be(HttpStatusCode.OK);
        var id = (await new UserRepository(new TestDb(pg), TimeProvider.System)
            .FindBySubjectAsync(Subject(token), TestContext.Current.CancellationToken))!.Id;
        await new UserRepository(new TestDb(pg), TimeProvider.System)
            .SetStatusAsync(id, status, null, null, TestContext.Current.CancellationToken);

        (await CallAsync(token)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task NoCredentials_401WithResourceMetadata()
    {
        var res = await CallAsync(null);

        res.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        var challenge = string.Join(" ", res.Headers.WwwAuthenticate.Select(h => h.ToString()));
        challenge.Should().Contain("resource_metadata=\"").And.Contain("/.well-known/oauth-protected-resource");
    }

    [Fact]
    public async Task WrongIssuer_Rejected()
    {
        var token = await kc.GetOtherRealmAccessTokenAsync(TestContext.Current.CancellationToken);

        (await CallAsync(token)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task WebClientToken_Rejected()
    {
        // Right realm, but minted by a client without the MCP audience scope.
        var token = await kc.GetAccessTokenAsync("dnd-test-noaud", KeycloakFixture.AdminUser, TestContext.Current.CancellationToken);

        (await CallAsync(token)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ExpiredToken_Rejected()
    {
        var token = await kc.GetShortLivedTokenAsync(TestContext.Current.CancellationToken);
        await Task.Delay(TimeSpan.FromSeconds(3), TestContext.Current.CancellationToken);

        (await CallAsync(token)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task BadKeyWithValidToken_Rejected()
    {
        var token = await kc.GetAccessTokenAsync("dnd-test", KeycloakFixture.AdminUser, TestContext.Current.CancellationToken);

        (await CallAsync(token, "nope")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task PersonalKey_And_ServiceKey_StillWork()
    {
        var userId = await new UserRepository(new TestDb(pg), TimeProvider.System).CreateAsync("carol", TestContext.Current.CancellationToken);
        using var asUser = pg.Session.RunAsUser(userId);
        var (_, plaintext) = await _keys.CreateAsync(userId, "laptop");

        var personal = await CallAsync(null, plaintext);
        var service = await CallAsync(null, Shared);

        personal.StatusCode.Should().Be(HttpStatusCode.OK);
        (await personal.Content.ReadAsStringAsync(TestContext.Current.CancellationToken))
            .Should().Be($"User:{userId}:mcp-user:{userId}");
        service.StatusCode.Should().Be(HttpStatusCode.OK);
        (await service.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)).Should().StartWith("Service:");
    }

    private async Task<HttpStatusCode> FrontRealmStatusAsync(string? backchannelUrl)
    {
        using var host = await BuildHostAsync(kc.FrontRealmPublicAuthority, backchannelUrl);
        using var client = host.GetTestClient();
        var token = await kc.GetFrontRealmAccessTokenAsync(TestContext.Current.CancellationToken);
        using var req = new HttpRequestMessage(HttpMethod.Post, "/mcp");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var res = await client.SendAsync(req, TestContext.Current.CancellationToken);
        await host.StopAsync(TestContext.Current.CancellationToken);
        return res.StatusCode;
    }

    [Fact]
    public async Task Bearer_PublicIssuerViaBackchannel_Accepted() =>
        (await FrontRealmStatusAsync(kc.BaseAddress)).Should().Be(HttpStatusCode.OK);

    [Fact]
    public async Task Bearer_PublicIssuerWithoutBackchannel_Rejected() =>
        (await FrontRealmStatusAsync(null)).Should().Be(HttpStatusCode.Unauthorized);

    [Fact]
    public async Task Metadata_AdvertisesPublicAuthority_NotBackchannel()
    {
        using var host = await BuildHostAsync(kc.FrontRealmPublicAuthority, kc.BaseAddress);
        using var client = host.GetTestClient();

        using var res = await client.GetAsync("/.well-known/oauth-protected-resource", TestContext.Current.CancellationToken);

        res.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await res.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        body.Should().Contain(kc.FrontRealmPublicAuthority).And.NotContain(kc.BaseAddress);
        await host.StopAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Metadata_NamesRealmAndResource()
    {
        var res = await _client.GetAsync("/.well-known/oauth-protected-resource", TestContext.Current.CancellationToken);

        res.StatusCode.Should().Be(HttpStatusCode.OK);
        var json = await res.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);
        json.GetProperty("resource").GetString().Should().Be(KeycloakFixture.McpAudience);
        json.GetProperty("authorization_servers").EnumerateArray().Select(e => e.GetString())
            .Should().Contain(kc.Authority);
    }
}