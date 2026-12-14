using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Pages.Admin;
using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Auth;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;

namespace DndMcpAICsharpFun.Tests.Admin;

public sealed class AdminRouteAuthorizationTests
{
    private static readonly System.Reflection.Assembly App = typeof(AdminHome).Assembly;

    private static IEnumerable<(Type Type, string Template)> AdminRoutes() =>
        App.GetTypes()
            .Where(t => typeof(IComponent).IsAssignableFrom(t))
            .SelectMany(t => t.GetCustomAttributes(typeof(RouteAttribute), inherit: false)
                .Cast<RouteAttribute>().Select(r => (Type: t, r.Template)))
            .Where(x => x.Template.StartsWith("/admin", StringComparison.OrdinalIgnoreCase));

    [Fact]
    public void Every_admin_route_requires_the_admin_policy()
    {
        var routes = AdminRoutes().ToList();
        routes.Should().NotBeEmpty();

        foreach (var (type, template) in routes)
        {
            type.GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
                .Cast<AuthorizeAttribute>()
                .Should().Contain(a => a.Policy == AuthPolicies.Admin, $"{type.Name} ({template}) must require the admin policy");
        }
    }

    [Fact]
    public void Quality_route_is_admin_only()
    {
        var type = typeof(DndMcpAICsharpFun.CompanionUI.Pages.Quality);

        type.GetCustomAttributes(typeof(RouteAttribute), inherit: false).Cast<RouteAttribute>()
            .Should().Contain(r => r.Template == "/quality");
        type.GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true).Cast<AuthorizeAttribute>()
            .Should().Contain(a => a.Policy == AuthPolicies.Admin, "players must not see eval history");
    }

    [Fact]
    public void Admin_ui_paths_match_the_admin_routes_exactly()
    {
        var routes = AdminRoutes().Select(r => r.Template).ToHashSet(StringComparer.OrdinalIgnoreCase);

        WebApplicationExtensions.AdminUiPaths.Should().BeEquivalentTo(routes);
    }
}