using System.Security.Claims;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth.ViewAs;
using DndMcpAICsharpFun.Features.Mcp;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Auth;

public sealed class DbSessionMiddlewareTests
{
    [Fact]
    public async Task Personal_mcp_key_runs_as_its_user() =>
        (await SeenAsync(new McpCallerInfo(McpCallerKind.User, 9), principal: null))!.UserId.Should().Be(9);

    [Fact]
    public async Task Shared_mcp_key_gets_no_scope() =>
        (await SeenAsync(new McpCallerInfo(McpCallerKind.Service, null), principal: null)).Should().BeNull();

    [Fact]
    public async Task Cookie_user_runs_as_itself() =>
        (await SeenAsync(null, new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, "3")], "cookie"))))!.UserId.Should().Be(3);

    [Fact]
    public async Task Middleware_runs_a_view_read_only_as_the_target() =>
        (await SeenAsync(null, ViewingPrincipal.Create(
            new User(3, "bob") { KeycloakSubject = "s" }, 1, 7, DateTimeOffset.UtcNow.AddMinutes(30))))
            .Should().Be(new DbSessionState(3, false, DbSessionMode.User, ReadOnly: true));

    [Fact]
    public void From_treats_a_partial_view_as_read_only()
    {
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, "3"), new Claim(ClaimTypes.Role, DndMcpAICsharpFun.Features.Auth.KeycloakSignIn.AdminRole),
             new Claim(ViewingPrincipal.ViewBy, "1")], "cookie"));

        DbSessionPrincipal.From(principal).Should().Be(((long?)3, false, true));
    }

    private static async Task<DbSessionState?> SeenAsync(McpCallerInfo? caller, ClaimsPrincipal? principal)
    {
        var session = new DbSessionContext(NullLogger<DbSessionContext>.Instance);
        DbSessionState? seen = null;
        var middleware = new DbSessionMiddleware(_ =>
        {
            seen = session.Current;
            return Task.CompletedTask;
        });
        var ctx = new DefaultHttpContext();
        if (principal is not null) ctx.User = principal;

        await middleware.InvokeAsync(ctx, session, new StubCaller(caller));

        session.Current.Should().BeNull("the scope ends with the request");
        return seen;
    }

    private sealed class StubCaller(McpCallerInfo? current) : IMcpCaller
    {
        public McpCallerInfo? Current => current;
    }
}