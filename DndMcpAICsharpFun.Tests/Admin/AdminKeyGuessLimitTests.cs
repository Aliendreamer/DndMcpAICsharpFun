using System.Net;

using AwesomeAssertions;

using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Admin;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace DndMcpAICsharpFun.Tests.Admin;

/// <summary>The admin key guard as the app mounts it: wrong keys are limited per address, right keys are free.</summary>
public sealed class AdminKeyGuessLimitTests : IAsyncLifetime
{
    private const string Key = "super-secret";
    private const string KeyHeader = "X-Admin-Api-Key";
    private const string AddressHeader = "X-Test-Address";
    private const string Home = "10.0.0.1";
    private const string Elsewhere = "10.0.0.2";
    private const string Metrics = "/metrics";
    private const string Unmapped = "/admin/no-such-route";
    private const int Limit = 5;

    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private readonly FakeTimeProvider _clock = new(DateTimeOffset.Parse("2026-01-02T03:04:05Z"));
    private readonly TaskCompletionSource _slowEntered = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly TaskCompletionSource _slowMayEnd = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private WebApplication _app = null!;
    private HttpClient _client = null!;

    public ValueTask InitializeAsync() => StartAsync(Limit);

    public async ValueTask DisposeAsync()
    {
        _client.Dispose();
        await _app.DisposeAsync();
    }

    private async ValueTask StartAsync(int limit)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["RateLimit:AdminMcpRequestsPerMinute"] = limit.ToString(),
        });
        builder.Services.AddSingleton<TimeProvider>(_clock);
        builder.Services.AddSingleton(Options.Create(new AdminOptions { ApiKey = Key }));

        _app = builder.Build();
        _app.Use((ctx, next) =>
        {
            ctx.Connection.RemoteIpAddress = IPAddress.Parse(ctx.Request.Headers[AddressHeader].ToString());
            return next(ctx);
        });
        _app.MapAdminMiddleware();
        _app.MapGet(Metrics, () => "ok");
        _app.MapGet("/admin/slow", async () =>
        {
            _slowEntered.TrySetResult();
            await _slowMayEnd.Task;
            return "ok";
        });
        await _app.StartAsync(Ct);
        _client = _app.GetTestClient();
    }

    private async Task<HttpStatusCode> GetAsync(string path, string? key, string address = Home, string? forwardedFor = null)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Add(AddressHeader, address);
        if (key is not null) request.Headers.Add(KeyHeader, key);
        if (forwardedFor is not null) request.Headers.Add("X-Forwarded-For", forwardedFor);
        using var response = await _client.SendAsync(request, Ct);
        return response.StatusCode;
    }

    private async Task ExhaustAsync(string path)
    {
        for (var i = 0; i < Limit; i++)
            (await GetAsync(path, $"guess-{i}")).Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Wrong_admin_keys_use_up_an_addresss_budget_for_a_minute_and_right_keys_never_do()
    {
        foreach (var part in new Func<Task>[]
        {
            () => Wrong_keys_are_refused_with_429_once_the_address_used_its_budget(Metrics),
            () => Wrong_keys_are_refused_with_429_once_the_address_used_its_budget(Unmapped),
            The_right_key_on_an_exhausted_address_is_refused,
            Parallel_wrong_guesses_get_no_more_than_the_budget,
            Right_keys_never_use_up_the_budget,
            The_budget_comes_back_after_a_minute,
            // restarts the app with a budget of one, so it runs last
            A_long_request_with_the_right_key_holds_no_budget,
        })
        {
            await DisposeAsync();
            await StartAsync(Limit);
            await part();
        }
    }

    private async Task Wrong_keys_are_refused_with_429_once_the_address_used_its_budget(string path)
    {
        await ExhaustAsync(path);

        (await GetAsync(path, "one-more")).Should().Be(HttpStatusCode.TooManyRequests);
        (await GetAsync(path, null)).Should().Be(HttpStatusCode.TooManyRequests);
        (await GetAsync(path, "one-more", forwardedFor: "10.9.9.9")).Should().Be(HttpStatusCode.TooManyRequests);
        (await GetAsync(path, "wrong", address: Elsewhere)).Should().Be(HttpStatusCode.Unauthorized);
    }

    private async Task The_right_key_on_an_exhausted_address_is_refused()
    {
        await ExhaustAsync(Metrics);

        (await GetAsync(Metrics, Key)).Should().Be(HttpStatusCode.TooManyRequests);
        (await GetAsync(Metrics, Key, address: Elsewhere)).Should().Be(HttpStatusCode.OK);
    }

    private async Task Parallel_wrong_guesses_get_no_more_than_the_budget()
    {
        var codes = await Task.WhenAll(Enumerable.Range(0, Limit * 10).Select(i => GetAsync(Metrics, $"guess-{i}")));

        codes.Count(c => c == HttpStatusCode.Unauthorized).Should().Be(Limit);
        codes.Count(c => c == HttpStatusCode.TooManyRequests).Should().Be(Limit * 9);
    }

    private async Task Right_keys_never_use_up_the_budget()
    {
        for (var i = 0; i < Limit * 3; i++)
            (await GetAsync(Metrics, Key)).Should().Be(HttpStatusCode.OK);

        await ExhaustAsync(Metrics);
    }

    private async Task A_long_request_with_the_right_key_holds_no_budget()
    {
        await DisposeAsync();
        await StartAsync(1);
        var slow = GetAsync("/admin/slow", Key);
        await _slowEntered.Task.WaitAsync(Ct);

        var during = await GetAsync(Metrics, Key);
        _slowMayEnd.SetResult();

        during.Should().Be(HttpStatusCode.OK);
        (await slow).Should().Be(HttpStatusCode.OK);
    }

    private async Task The_budget_comes_back_after_a_minute()
    {
        await ExhaustAsync(Metrics);
        _clock.Advance(TimeSpan.FromSeconds(59));
        (await GetAsync(Metrics, "early")).Should().Be(HttpStatusCode.TooManyRequests);

        _clock.Advance(TimeSpan.FromSeconds(1));

        (await GetAsync(Metrics, Key)).Should().Be(HttpStatusCode.OK);
        await ExhaustAsync(Metrics);
        (await GetAsync(Metrics, "one-more")).Should().Be(HttpStatusCode.TooManyRequests);
    }
}