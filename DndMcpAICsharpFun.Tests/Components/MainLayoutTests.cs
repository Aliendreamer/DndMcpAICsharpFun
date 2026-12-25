using AwesomeAssertions;
using AwesomeAssertions.Execution;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.CompanionUI.Layout;
using DndMcpAICsharpFun.Features.Auth;

namespace DndMcpAICsharpFun.Tests.Components;

public sealed class MainLayoutTests
{
    [Fact]
    public async Task The_menu_offers_the_admin_pages_only_to_an_admin()
    {
        using var scope = new AssertionScope();
        (await MenuLinksAsync(admin: false)).Should().Contain("/heroes").And.NotContain("/admin");
        (await MenuLinksAsync(admin: true)).Should().Contain("/admin");
    }

    private static async Task<List<string?>> MenuLinksAsync(bool admin)
    {
        await using var ctx = new BunitContext();
        ctx.ComponentFactories.AddStub<InviteCount>();
        ctx.ComponentFactories.AddStub<ViewNotice>();
        var auth = ctx.AddAuthorization();
        auth.SetAuthorized("someone");
        if (admin) auth.SetPolicies(AuthPolicies.Admin);

        var layout = ctx.Render<MainLayout>();

        return [.. layout.FindAll("#app-menu a").Select(a => a.GetAttribute("href"))];
    }
}
