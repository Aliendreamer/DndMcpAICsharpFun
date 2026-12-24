using System.Net;

using AwesomeAssertions;

using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Admin;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Mcp;
using DndMcpAICsharpFun.Tests.Live;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.Auth;

/// <summary>The real rate-limit policies behind the app's middleware order: whose budget a request spends.</summary>
[Collection("postgres")]
public sealed class RateLimitPipelineTests(PostgresFixture pg) : IAsyncLifetime
{
    private const string Shared = "shared-secret";
    private const string KeyHeader = "X-Mcp-Api-Key";
    private const string AddressHeader = "X-Test-Address";
    private const string Home = "10.0.0.1";
    private const string Elsewhere = "10.0.0.2";
    private const int PageBudget = 60;
    private const int McpBudget = 120;

    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private WebApplication _app = null!;
    private HttpClient _client = null!;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        await StartAsync([]);
    }

    public async ValueTask DisposeAsync()
    {
        _client.Dispose();
        await _app.DisposeAsync();
    }

    private async Task StartAsync(Dictionary<string, string?> settings)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["RateLimit:RequestsPerMinute"] = PageBudget.ToString(),
            ["RateLimit:AdminMcpRequestsPerMinute"] = McpBudget.ToString(),
        }).AddInMemoryCollection(settings);
        var s = builder.Services;
        s.AddDndRateLimiting(builder.Configuration);
        s.AddAuthentication(HeaderAuthHandler.SchemeName)
            .AddScheme<AuthenticationSchemeOptions, HeaderAuthHandler>(HeaderAuthHandler.SchemeName, null);
        s.AddAuthorization();
        s.AddAntiforgery();
        s.AddSingleton(TimeProvider.System);
        s.AddSingleton(Options.Create(new McpOptions { ApiKey = Shared }));
        s.AddSingleton(Options.Create(new AdminOptions { ApiKey = "admin-secret" }));
        s.AddHttpContextAccessor();
        s.AddScoped<IMcpCaller, McpCaller>();
        s.AddSingleton(new McpApiKeyRepository(new TestDb(pg), TimeProvider.System, pg.Session));
        var users = new UserRepository(new TestDb(pg), TimeProvider.System);
        s.AddSingleton(users);
        s.AddSingleton(new UserStatusCache(users, new FusionCache(new FusionCacheOptions())));

        _app = builder.Build();
        _app.Use((ctx, next) =>
        {
            ctx.Connection.RemoteIpAddress = IPAddress.Parse(ctx.Request.Headers[AddressHeader].ToString());
            return next(ctx);
        });
        _app.UseDndMiddleware();
        _app.MapAdminMiddleware();
        _app.MapGet("/metrics", () => "ok");
        _app.MapGet("/page", () => "ok").RequireRateLimiting("global");
        _app.MapGet("/_blazor/{**rest}", () => "ok").RequireRateLimiting("global");
        _app.MapGet("/mcp", () => "ok").RequireRateLimiting("adminMcp");
        await _app.StartAsync(Ct);
        _client = _app.GetTestClient();
    }

    private async Task<HttpStatusCode> GetAsync(string path, long? user = null, string address = Home, string? key = null)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Add(AddressHeader, address);
        if (user is { } id) request.Headers.Add("X-Test-User", id.ToString());
        if (key is not null) request.Headers.Add(KeyHeader, key);
        using var response = await _client.SendAsync(request, Ct);
        return response.StatusCode;
    }

    private async Task<List<HttpStatusCode>> RepeatAsync(int times, string path, long? user = null, string address = Home, string? key = null)
    {
        var codes = new List<HttpStatusCode>();
        for (var i = 0; i < times; i++) codes.Add(await GetAsync(path, user, address, key));
        return codes;
    }

    private async Task<string> PersonalKeyAsync(string name)
    {
        var user = await new UserRepository(new TestDb(pg), TimeProvider.System).CreateAsync(name);
        using var session = pg.Session.RunAsUser(user);
        return (await new McpApiKeyRepository(new TestDb(pg), TimeProvider.System, pg.Session).CreateAsync(user, name)).Plaintext;
    }

    [Fact]
    public async Task A_page_budget_belongs_to_a_signed_in_user_or_else_to_an_address()
    {
        await Two_signed_in_users_behind_one_address_have_their_own_budgets();
        await An_anonymous_caller_is_limited_per_address_on_pages_and_circuit_endpoints();
        await DisposeAsync();
        await StartAsync([]);
        await Thirty_page_loads_a_minute_by_one_signed_in_user_are_not_refused();
    }

    [Fact]
    public async Task Each_mcp_caller_has_its_own_budget_and_guessing_spends_only_the_guessers()
    {
        await The_shared_key_used_by_the_chat_is_not_held_to_one_users_mcp_budget();
        await Each_personal_key_user_has_their_own_mcp_budget();
        await Failed_key_guesses_are_limited_per_address();
        // no admin key sent: 401 says the admin guard still had an attempt to give
        (await GetAsync("/metrics")).Should().Be(HttpStatusCode.Unauthorized);
        await The_shared_key_still_has_a_limit_of_its_own();
    }

    private async Task Two_signed_in_users_behind_one_address_have_their_own_budgets()
    {
        (await RepeatAsync(PageBudget, "/page", user: 1)).Should().OnlyContain(c => c == HttpStatusCode.OK);

        (await GetAsync("/page", user: 1)).Should().Be(HttpStatusCode.TooManyRequests);
        (await GetAsync("/page", user: 2)).Should().Be(HttpStatusCode.OK);
    }

    private async Task An_anonymous_caller_is_limited_per_address_on_pages_and_circuit_endpoints()
    {
        (await RepeatAsync(PageBudget, "/page")).Should().OnlyContain(c => c == HttpStatusCode.OK);

        (await GetAsync("/page")).Should().Be(HttpStatusCode.TooManyRequests);
        (await GetAsync("/_blazor/negotiate")).Should().Be(HttpStatusCode.TooManyRequests);
        (await GetAsync("/page", address: Elsewhere)).Should().Be(HttpStatusCode.OK);
    }

    private async Task Thirty_page_loads_a_minute_by_one_signed_in_user_are_not_refused()
    {
        var codes = new List<HttpStatusCode>();
        for (var load = 0; load < 30; load++)
        {
            codes.Add(await GetAsync("/page", user: 1));
            codes.Add(await GetAsync("/_blazor/initializers", user: 1));
            codes.Add(await GetAsync("/_blazor/negotiate", user: 1));
            codes.Add(await GetAsync("/_blazor/disconnect", user: 1));
        }

        codes.Should().OnlyContain(c => c == HttpStatusCode.OK);
    }

    private async Task The_shared_key_used_by_the_chat_is_not_held_to_one_users_mcp_budget()
    {
        (await RepeatAsync(McpBudget + 1, "/mcp", key: Shared)).Should().OnlyContain(c => c == HttpStatusCode.OK);
    }

    private async Task The_shared_key_still_has_a_limit_of_its_own()
    {
        await DisposeAsync();
        await StartAsync(new() { ["RateLimit:McpServiceRequestsPerMinute"] = "3" });

        (await RepeatAsync(4, "/mcp", key: Shared)).Should().Equal(
            HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.TooManyRequests);
    }

    private async Task Each_personal_key_user_has_their_own_mcp_budget()
    {
        var mira = await PersonalKeyAsync("mira");
        var bram = await PersonalKeyAsync("bram");

        (await RepeatAsync(McpBudget, "/mcp", key: mira)).Should().OnlyContain(c => c == HttpStatusCode.OK);

        (await GetAsync("/mcp", key: mira)).Should().Be(HttpStatusCode.TooManyRequests);
        (await GetAsync("/mcp", key: bram)).Should().Be(HttpStatusCode.OK);
    }

    private async Task Failed_key_guesses_are_limited_per_address()
    {
        var codes = new List<HttpStatusCode>();
        for (var i = 0; i < McpBudget; i++) codes.Add(await GetAsync("/mcp", key: $"guess-{i}"));
        codes.Should().OnlyContain(c => c == HttpStatusCode.Unauthorized);

        (await GetAsync("/mcp", key: "one-more")).Should().Be(HttpStatusCode.TooManyRequests);
        // once an address is out of guesses the key is not even looked at
        (await GetAsync("/mcp", key: Shared)).Should().Be(HttpStatusCode.TooManyRequests);
        (await GetAsync("/mcp", address: Elsewhere, key: "wrong")).Should().Be(HttpStatusCode.Unauthorized);
    }
}