using System.Security.Claims;

using AwesomeAssertions;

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