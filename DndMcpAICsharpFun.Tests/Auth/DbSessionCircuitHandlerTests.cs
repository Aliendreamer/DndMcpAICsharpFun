using System.Security.Claims;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Auth.ViewAs;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Logging.Abstractions;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Auth;

public sealed class DbSessionCircuitHandlerTests
{
    [Fact]
    public async Task Inbound_activity_runs_as_the_circuit_user()
    {
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, "5"), new Claim(ClaimTypes.Role, KeycloakSignIn.AdminRole)],
            "test"));

        (await SeenAsync(principal)).Should().Be(new DbSessionState(5, true, DbSessionMode.User));
    }

    [Fact]
    public async Task Circuit_handler_runs_a_view_read_only_as_the_target() =>
        (await SeenAsync(ViewingPrincipal.Create(
            new User(3, "bob") { KeycloakSubject = "s" }, 1, 7, DateTimeOffset.UtcNow.AddMinutes(30))))
            .Should().Be(new DbSessionState(3, false, DbSessionMode.User, ReadOnly: true));

    [Fact]
    public async Task Anonymous_circuit_gets_no_scope() =>
        (await SeenAsync(new ClaimsPrincipal(new ClaimsIdentity()))).Should().BeNull();

    private static async Task<DbSessionState?> SeenAsync(ClaimsPrincipal principal)
    {
        var session = new DbSessionContext(NullLogger<DbSessionContext>.Instance);
        var handler = new DbSessionCircuitHandler(new StubAuth(principal), session);
        DbSessionState? seen = null;

        await handler.CreateInboundActivityHandler(_ =>
        {
            seen = session.Current;
            return Task.CompletedTask;
        })(null!);

        return seen;
    }

    private sealed class StubAuth(ClaimsPrincipal user) : AuthenticationStateProvider
    {
        public override Task<AuthenticationState> GetAuthenticationStateAsync() =>
            Task.FromResult(new AuthenticationState(user));
    }
}