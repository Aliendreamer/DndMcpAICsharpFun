using System.Net;

using AwesomeAssertions;

using DndMcpAICsharpFun.Extensions;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;

namespace DndMcpAICsharpFun.Tests.Auth;

/// <summary>Who may say, through X-Forwarded-*, where a request came from.</summary>
public sealed class ForwardedHeaderTrustTests
{
    private const string AddressHeader = "X-Test-Address";
    private const string Claimed = "203.0.113.9";
    private const string Proxy = "10.1.2.3";
    private const string Stranger = "10.9.9.9";
    private const string Loopback = "127.0.0.1";

    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    /// <summary>The address and scheme the app sees for a plain http request that claims to be forwarded.</summary>
    private static async Task<string> SeenAsync(string from, params string[] knownProxies)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Configuration.AddInMemoryCollection(knownProxies.Select((proxy, i) =>
            new KeyValuePair<string, string?>($"ForwardedHeaders:KnownProxies:{i}", proxy)));
        builder.Services.AddDndForwardedHeaders(builder.Configuration);

        await using var app = builder.Build();
        app.Use((ctx, next) =>
        {
            ctx.Connection.RemoteIpAddress = IPAddress.Parse(ctx.Request.Headers[AddressHeader].ToString());
            return next(ctx);
        });
        app.UseForwardedHeaders();
        app.MapGet("/", (HttpContext ctx) => $"{ctx.Connection.RemoteIpAddress} {ctx.Request.Scheme}");
        await app.StartAsync(Ct);

        using var client = app.GetTestClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/");
        request.Headers.Add(AddressHeader, from);
        request.Headers.Add("X-Forwarded-For", Claimed);
        request.Headers.Add("X-Forwarded-Proto", "https");
        using var response = await client.SendAsync(request, Ct);
        return await response.Content.ReadAsStringAsync(Ct);
    }

    [Fact]
    public async Task Only_a_configured_proxy_or_with_none_configured_loopback_may_say_where_a_request_came_from()
    {
        using var _ = new AwesomeAssertions.Execution.AssertionScope();
        foreach (var (name, from, knownProxies, expected) in new (string, string, string[], string)[]
        {
            // An unknown sender cannot choose its address or scheme.
            ("stranger, no proxy", Stranger, [], $"{Stranger} http"),
            ("stranger, bad proxy entry", Stranger, ["not-an-address"], $"{Stranger} http"),
            ("stranger, proxy configured", Stranger, [Proxy], $"{Stranger} http"),
            ("configured proxy", Proxy, [Proxy], $"{Claimed} https"),
            ("loopback, no proxy", Loopback, [], $"{Claimed} https"),
            ("loopback, bad proxy entry", Loopback, ["not-an-address"], $"{Claimed} https"),
            ("loopback, proxy configured", Loopback, [Proxy], $"{Loopback} http"),
        })
        {
            (await SeenAsync(from, knownProxies)).Should().Be(expected, name);
        }
    }
}
