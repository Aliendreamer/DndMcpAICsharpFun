using System.Security.Claims;

using AwesomeAssertions;

using Bunit;
using Bunit.TestDoubles;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.CompanionUI.Layout;

namespace DndMcpAICsharpFun.Tests.Components;

public sealed class MainLayoutTests : IDisposable
{
    private readonly BunitContext _ctx = new();

    public void Dispose() => _ctx.Dispose();

    [Fact]
    public void The_sidebar_has_the_users_maps_after_their_bastions()
    {
        _ctx.ComponentFactories.AddStub<InviteCount>();
        _ctx.ComponentFactories.AddStub<ViewNotice>();
        var auth = _ctx.AddAuthorization();
        auth.SetAuthorized("user7");
        auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, "7"));

        var cut = _ctx.Render<MainLayout>();

        var titles = cut.FindAll(".sidebar-nav a").Select(a => a.GetAttribute("title")).ToList();
        titles.IndexOf("Maps").Should().Be(titles.IndexOf("Bastions") + 1);
        var link = cut.Find(".sidebar-nav a[title=Maps]");
        link.GetAttribute("href").Should().Be("/maps");
        link.QuerySelector(".nav-label")!.TextContent.Should().Be("Maps");
        link.QuerySelector("svg.icon circle")!.GetAttribute("r").Should().Be("3");
    }
}
