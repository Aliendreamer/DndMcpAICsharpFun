using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Mcp;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;

using ModelContextProtocol.Authentication;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.Mcp;

[Collection("postgres")]
public sealed class McpAuthMiddlewareTests(PostgresFixture pg) : IAsyncLifetime
{
    private const string Shared = "shared-secret";
    private const string Header = "X-Mcp-Api-Key";

    private readonly FakeTimeProvider _clock = new(DateTimeOffset.Parse("2026-01-02T03:04:05Z"));
    private McpApiKeyRepository _repo = null!;
    private long _user;
    private IHost _host = null!;
    private HttpClient _client = null!;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _repo = new McpApiKeyRepository(new TestDb(pg), _clock, pg.Session);
        _user = await new UserRepository(new TestDb(pg), TimeProvider.System).CreateAsync("alice");
        _host = await BuildHostAsync(Shared);
        _client = _host.GetTestClient();
    }

    public async ValueTask DisposeAsync()
    {
        _client.Dispose();
        await _host.StopAsync();
        _host.Dispose();
    }

    private async Task<IHost> BuildHostAsync(string sharedKey)
    {
        var host = new HostBuilder()
            .ConfigureWebHost(web => web
                .UseTestServer()
                .ConfigureServices(s =>
                {
                    s.AddSingleton(_repo);
                    s.AddSingleton<TimeProvider>(_clock);
                    s.AddSingleton(Options.Create(new McpOptions { ApiKey = sharedKey }));
                    s.AddHttpContextAccessor();
                    s.AddScoped<IMcpCaller, McpCaller>();
                    s.AddSingleton(new UserRepository(new TestDb(pg), TimeProvider.System));
                    s.AddSingleton(sp => new UserStatusCache(sp.GetRequiredService<UserRepository>(), new FusionCache(new FusionCacheOptions())));
                    // No bearer token is ever sent here, so the issuer is never contacted.
                    s.AddAuthentication()
                        .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, o =>
                        {
                            o.Authority = "http://localhost:1/realms/none";
                            o.RequireHttpsMetadata = false;
                        })
                        .AddMcp(o => o.ResourceMetadata = new ProtectedResourceMetadata { Resource = "http://localhost:5101/mcp" });
                })
                .Configure(app =>
                {
                    app.UseMiddleware<McpAuthMiddleware>();
                    app.Run(ctx =>
                    {
                        var c = ctx.RequestServices.GetRequiredService<IMcpCaller>().Current;
                        return ctx.Response.WriteAsync(c is null ? "none" : $"{c.Kind}:{c.UserId}");
                    });
                }))
            .Build();
        await host.StartAsync();
        return host;
    }

    private async Task<HttpResponseMessage> CallAsync(string? key)
    {
        var req = new HttpRequestMessage(HttpMethod.Post, "/mcp");
        if (key is not null)
        {
            req.Headers.TryAddWithoutValidation(Header, key);
        }
        return await _client.SendAsync(req);
    }

    [Fact]
    public async Task Only_the_shared_key_and_an_active_users_unrevoked_key_are_let_in()
    {
        var ct = TestContext.Current.CancellationToken;
        var users = new UserRepository(new TestDb(pg), TimeProvider.System);

        // Inactive users' keys first: their status is set before the host has read (and cached) it.
        foreach (var (name, status) in new[] { ("dan", UserStatus.Disabled), ("eve", UserStatus.Deleted) })
        {
            var inactive = await users.CreateAsync(name, ct);
            using var asInactive = pg.Session.RunAsUser(inactive);
            var (_, theirs) = await _repo.CreateAsync(inactive, "laptop");
            await users.SetStatusAsync(inactive, status, null, null, ct);
            (await CallAsync(theirs)).StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized, $"{status}");
        }

        var res = await CallAsync(Shared);
        res.StatusCode.Should().Be(System.Net.HttpStatusCode.OK, "shared key, also with users disabled");
        (await res.Content.ReadAsStringAsync(ct)).Should().Be("Service:");

        (await CallAsync("dndmcp_nope")).StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized, "unknown key");
        (await CallAsync(null)).StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized, "no header");

        using var asUser = pg.Session.RunAsUser(_user);
        var (key, plaintext) = await _repo.CreateAsync(_user, "laptop");

        var personal = await CallAsync(plaintext);

        personal.StatusCode.Should().Be(System.Net.HttpStatusCode.OK, "personal key");
        (await personal.Content.ReadAsStringAsync(ct)).Should().Be($"User:{_user}");
        await using (var db = pg.NewContext())
            (await db.McpApiKeys.SingleAsync(k => k.Id == key.Id, ct)).LastUsedAt.Should().NotBeNull();

        await _repo.RevokeAsync(key.Id, _user);
        (await CallAsync(plaintext)).StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized, "revoked");
    }

    [Fact]
    public async Task EmptyConfiguredSharedKey_DoesNotAcceptAnything_ButPersonalKeysStillWork()
    {
        _client.Dispose();
        await _host.StopAsync(TestContext.Current.CancellationToken);
        _host.Dispose();
        _host = await BuildHostAsync("");
        _client = _host.GetTestClient();
        using var asUser = pg.Session.RunAsUser(_user);
        var (_, plaintext) = await _repo.CreateAsync(_user, "k");

        (await CallAsync("anything")).StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized);
        (await CallAsync(plaintext)).StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
    }

    [Fact]
    public async Task Only_wrong_guesses_use_up_the_budget_and_it_comes_back_after_a_minute()
    {
        using var asUser = pg.Session.RunAsUser(_user);
        var (_, plaintext) = await _repo.CreateAsync(_user, "laptop");

        // Right keys never use up the budget.
        for (var i = 0; i <= RateLimitExtensions.DefaultAdminMcpPerMinute; i++)
        {
            (await CallAsync(Shared)).StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
            (await CallAsync(plaintext)).StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        }

        var responses = await Task.WhenAll(
            Enumerable.Range(0, RateLimitExtensions.DefaultAdminMcpPerMinute * 2).Select(i => CallAsync($"dndmcp_guess-{i}")));

        responses.Count(r => r.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            .Should().Be(RateLimitExtensions.DefaultAdminMcpPerMinute);
        responses.Count(r => r.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
            .Should().Be(RateLimitExtensions.DefaultAdminMcpPerMinute);
        (await CallAsync(Shared)).StatusCode.Should().Be(System.Net.HttpStatusCode.TooManyRequests);

        _clock.Advance(TimeSpan.FromMinutes(1));

        (await CallAsync(Shared)).StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
    }
}
