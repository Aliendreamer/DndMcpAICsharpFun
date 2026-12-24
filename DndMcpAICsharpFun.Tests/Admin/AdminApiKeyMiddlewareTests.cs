using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Admin;

using Microsoft.AspNetCore.Http;

namespace DndMcpAICsharpFun.Tests.Admin;

public sealed class AdminApiKeyMiddlewareTests
{
    private const string ValidKey = "super-secret";

    [Fact]
    public async Task Only_the_configured_key_is_let_through_and_an_unconfigured_key_lets_nobody_through()
    {
        using var _ = new AwesomeAssertions.Execution.AssertionScope();
        foreach (var (name, configured, sent, allowed) in new (string, string?, string?, bool)[]
        {
            ("the key", ValidKey, ValidKey, true),
            ("no header", ValidKey, null, false),
            ("a wrong key", ValidKey, "wrong-key", false),
            ("null configured, no header", null, null, false),
            ("empty configured, no header", "", null, false),
            ("null configured, empty header", null, "", false),
            ("empty configured, empty header", "", "", false),
        })
        {
            var nextCalled = false;
            RequestDelegate next = _ => { nextCalled = true; return Task.CompletedTask; };
            var middleware = new AdminApiKeyMiddleware(
                next, Options.Create(new AdminOptions { ApiKey = configured! }), TimeProvider.System);
            var context = new DefaultHttpContext();
            if (sent is not null) context.Request.Headers["X-Admin-Api-Key"] = sent;

            await middleware.InvokeAsync(context);

            nextCalled.Should().Be(allowed, name);
            (context.Response.StatusCode == 401).Should().Be(!allowed, name);
        }
    }
}
