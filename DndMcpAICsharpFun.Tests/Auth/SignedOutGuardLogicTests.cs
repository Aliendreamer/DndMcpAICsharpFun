using System.Security.Claims;

using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Auth;

using Microsoft.AspNetCore.Components.Authorization;

namespace DndMcpAICsharpFun.Tests.Auth;

public sealed class SignedOutGuardLogicTests
{
    [Fact]
    public void Anonymous_state_redirects_to_login()
    {
        var anonymous = new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));

        SignedOutGuardLogic.ShouldRedirect(anonymous).Should().BeTrue();
        SignedOutGuardLogic.LoginPath.Should().Be("/login");
    }

    [Fact]
    public void Authenticated_state_stays()
    {
        var signedIn = new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Name, "a")], "test")));

        SignedOutGuardLogic.ShouldRedirect(signedIn).Should().BeFalse();
    }
}