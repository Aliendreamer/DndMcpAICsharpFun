using System.Security.Claims;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Auth.Admin;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.Extensions.Time.Testing;

using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace DndMcpAICsharpFun.Tests.Auth;

public sealed class AdminRoleMembersTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static ClaimsPrincipal Principal(string subject, bool admin)
    {
        var identity = new ClaimsIdentity("x", ClaimTypes.Name, ClaimTypes.Role);
        identity.AddClaim(new Claim(KeycloakSignIn.SubjectMarkerClaim, subject));
        if (admin) identity.AddClaim(new Claim(ClaimTypes.Role, KeycloakSignIn.AdminRole));
        return new ClaimsPrincipal(identity);
    }

    [Fact]
    public async Task A_sign_in_keeps_its_roles_unless_keycloak_says_the_admin_role_is_gone()
    {
        var keycloak = TestAdminRole.Keycloak("still");
        var members = TestAdminRole.Members(keycloak);

        using var scope = new AssertionScope();
        (await KeycloakSignIn.KeepsItsRolesAsync(Principal("lost", admin: false), members, Ct)).Should().BeTrue("not an admin");
        keycloak.ReceivedCalls().Should().BeEmpty("a normal user never causes a Keycloak call");
        (await KeycloakSignIn.KeepsItsRolesAsync(Principal("still", admin: true), members, Ct)).Should().BeTrue("still an admin");
        (await KeycloakSignIn.KeepsItsRolesAsync(Principal("lost", admin: true), members, Ct)).Should().BeFalse("role taken");
    }

    [Fact]
    public async Task With_keycloak_down_admins_stay_signed_in_and_it_is_not_asked_again_at_once()
    {
        var clock = new FakeTimeProvider();
        var keycloak = TestAdminRole.Keycloak();
        keycloak.GetRealmRoleMemberIdsAsync(KeycloakSignIn.AdminRole, Arg.Any<CancellationToken>())
            .ThrowsAsync(new KeycloakAdminException("down"));
        var members = TestAdminRole.Members(keycloak, clock);

        (await members.MayStillBeAdminAsync("lost", Ct)).Should().BeTrue();
        (await members.MayStillBeAdminAsync("lost", Ct)).Should().BeTrue();
        keycloak.ReceivedCalls().Should().ContainSingle();

        keycloak.GetRealmRoleMemberIdsAsync(KeycloakSignIn.AdminRole, Arg.Any<CancellationToken>())
            .Returns(new HashSet<string>());
        clock.Advance(AdminRoleMembers.RetryAfter);
        (await members.MayStillBeAdminAsync("lost", Ct)).Should().BeFalse("Keycloak answers again");
    }

    [Fact]
    public async Task With_keycloak_down_who_had_lost_the_role_stays_out()
    {
        var keycloak = TestAdminRole.Keycloak("still", "removed in the app");
        var members = TestAdminRole.Members(keycloak);
        await members.ListAsync(Ct);
        members.Remember("removed in the app", isAdmin: false);
        members.Remember("made in the app", isAdmin: true);
        keycloak.GetRealmRoleMemberIdsAsync(KeycloakSignIn.AdminRole, Arg.Any<CancellationToken>())
            .ThrowsAsync(new KeycloakAdminException("down"));
        await members.EvictAsync();

        using var scope = new AssertionScope();
        (await members.MayStillBeAdminAsync("still", Ct)).Should().BeTrue();
        (await members.MayStillBeAdminAsync("made in the app", Ct)).Should().BeTrue();
        (await members.MayStillBeAdminAsync("lost before", Ct)).Should().BeFalse();
        (await members.MayStillBeAdminAsync("removed in the app", Ct)).Should().BeFalse();
    }

    [Fact]
    public async Task A_read_that_began_before_a_removal_does_not_bring_the_role_back()
    {
        var old = new TaskCompletionSource<IReadOnlySet<string>>();
        var keycloak = TestAdminRole.Keycloak();
        keycloak.GetRealmRoleMemberIdsAsync(KeycloakSignIn.AdminRole, Arg.Any<CancellationToken>())
            .Returns(old.Task, Task.FromResult<IReadOnlySet<string>>(new HashSet<string>()));
        var members = TestAdminRole.Members(keycloak);

        var reading = members.MayStillBeAdminAsync("removed", Ct);
        members.Remember("removed", isAdmin: false);
        old.SetResult(new HashSet<string> { "removed" });

        (await reading).Should().BeFalse();
    }
}