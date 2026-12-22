using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;

using Microsoft.AspNetCore.Components.Web;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The host page: the tab title comes from each page alone, and there is an icon to fetch.</summary>
public sealed class AppHeadTests : IDisposable
{
    private readonly BunitContext _ctx = new();

    public void Dispose() => _ctx.Dispose();

    [Fact]
    public void The_head_has_no_title_of_its_own_and_names_an_icon_that_exists()
    {
        _ctx.ComponentFactories.AddStub<Routes>();
        _ctx.ComponentFactories.AddStub<HeadOutlet>();

        var cut = _ctx.Render<App>();

        // A title written here comes before the page's, and the browser takes the first one.
        cut.Markup.Should().NotContain("<title");
        cut.Markup.Should().Contain("href=\"favicon.svg\"");
        var root = AppContext.BaseDirectory;
        while (!File.Exists(Path.Combine(root, "DndMcpAICsharpFun.slnx"))) root = Path.GetDirectoryName(root)!;
        File.Exists(Path.Combine(root, "wwwroot", "favicon.svg")).Should().BeTrue();
    }
}