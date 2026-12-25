using AwesomeAssertions;

using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Auth;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace DndMcpAICsharpFun.Tests.Auth;

/// <summary>Every response carries the security headers the audit (roadmap 58) found missing.</summary>
public sealed class SecurityHeadersTests
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private static async Task<HttpResponseMessage> GetAsync(string scheme)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.Configure<KeycloakOptions>(o => o.Authority = "https://login.example.test:8443/realms/Dnd");
        await using var app = builder.Build();
        app.Use((ctx, next) => { ctx.Request.Scheme = scheme; return next(ctx); });
        app.UseDndSecurityHeaders();
        app.MapGet("/", () => "ok");
        await app.StartAsync(Ct);
        using var client = app.GetTestClient();
        return await client.GetAsync("/", Ct);
    }

    [Fact]
    public async Task A_response_carries_the_security_headers_and_no_HSTS_over_plain_http()
    {
        using var _ = new AwesomeAssertions.Execution.AssertionScope();

        using var http = await GetAsync("http");
        http.Headers.GetValues("X-Content-Type-Options").Should().ContainSingle().Which.Should().Be("nosniff");
        http.Headers.GetValues("X-Frame-Options").Should().ContainSingle().Which.Should().Be("DENY");
        http.Headers.GetValues("Referrer-Policy").Should().ContainSingle().Which.Should().Be("no-referrer");
        var csp = http.Headers.GetValues("Content-Security-Policy").Should().ContainSingle().Subject;
        csp.Should().Contain("default-src 'self'").And.Contain("object-src 'none'").And.Contain("frame-ancestors 'self'");
        // Scripts are files only; inline styles are allowed because the app uses style= attributes.
        csp.Should().Contain("script-src 'self'").And.Contain("style-src 'self' 'unsafe-inline'");
        // Exit of a "View as" is a form post that ends at Keycloak's sign-in page; browsers check the redirect too.
        csp.Should().Contain("form-action 'self' https://login.example.test:8443").And.NotContain("/realms/");
        // HSTS is emitted only on HTTPS (and the library skips localhost); it must never leak over plain http.
        http.Headers.Contains("Strict-Transport-Security").Should().BeFalse("HSTS is a no-op over plain http");
    }
}