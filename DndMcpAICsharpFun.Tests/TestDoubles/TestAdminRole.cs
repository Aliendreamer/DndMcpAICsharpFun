using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Auth.Admin;

using Microsoft.Extensions.Logging.Abstractions;

using NSubstitute;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.TestDoubles;

/// <summary>The real <see cref="AdminRoleMembers"/> over a substitute Keycloak.</summary>
internal static class TestAdminRole
{
    public static IKeycloakAdminClient Keycloak(params string[] admins)
    {
        var keycloak = Substitute.For<IKeycloakAdminClient>();
        keycloak.GetRealmRoleMemberIdsAsync(KeycloakSignIn.AdminRole, Arg.Any<CancellationToken>())
            .Returns(new HashSet<string>(admins));
        return keycloak;
    }

    public static AdminRoleMembers Members(IKeycloakAdminClient keycloak, TimeProvider? time = null) =>
        new(keycloak, new FusionCache(new FusionCacheOptions()), time ?? TimeProvider.System,
            NullLogger<AdminRoleMembers>.Instance);
}