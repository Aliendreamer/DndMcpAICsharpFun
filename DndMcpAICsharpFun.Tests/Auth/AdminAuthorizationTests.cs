using System.Security.Claims;

using AwesomeAssertions;

using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Auth;

using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace DndMcpAICsharpFun.Tests.Auth;

public sealed class AdminAuthorizationTests
{
    private static ClaimsPrincipal Principal(params string[] roles)
    {
        var identity = new ClaimsIdentity(
            roles.Select(r => new Claim(ClaimTypes.Role, r)).Append(new Claim(ClaimTypes.Name, "root")),
            "test", ClaimTypes.Name, ClaimTypes.Role);
        return new ClaimsPrincipal(identity);
    }

    private static async Task<bool> AdminSucceedsAsync(ClaimsPrincipal user)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAuthorization(AuthExtensions.AddAdminPolicy);
        await using var sp = services.BuildServiceProvider();
        var authz = sp.GetRequiredService<IAuthorizationService>();
        return (await authz.AuthorizeAsync(user, AuthPolicies.Admin)).Succeeded;
    }

    [Fact]
    public async Task The_admin_policy_needs_the_dnd_admin_role()
    {
        using var _ = new AwesomeAssertions.Execution.AssertionScope();
        (await AdminSucceedsAsync(Principal("dnd-admin"))).Should().BeTrue("dnd-admin");
        (await AdminSucceedsAsync(Principal("something-else"))).Should().BeFalse("another role");
        (await AdminSucceedsAsync(new ClaimsPrincipal(new ClaimsIdentity()))).Should().BeFalse("anonymous");
    }
}
