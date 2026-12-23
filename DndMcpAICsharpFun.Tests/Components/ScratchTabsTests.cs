using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.CompanionUI.Live;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The Encounter builder page's tab strip: Build first, My encounters second.</summary>
public sealed class ScratchTabsTests : IDisposable
{
    private readonly BunitContext _ctx = new();

    public void Dispose() => _ctx.Dispose();

    private IRenderedComponent<ScratchTabs> Render(ScratchTab selected, Action<ScratchTab> changed) =>
        _ctx.Render<ScratchTabs>(p => p
            .Add(c => c.Selected, selected)
            .Add(c => c.SelectedChanged, EventCallback.Factory.Create<ScratchTab>(this, changed)));

    [Fact]
    public void Build_is_first_and_the_selected_tab_is_marked()
    {
        var cut = Render(ScratchTab.Build, _ => { });

        cut.FindAll("button[role=tab]").Select(t => t.TextContent.Trim()).Should().Equal("Build", "My encounters");
        cut.Find("#tab-build").GetAttribute("aria-selected").Should().Be("true");
        cut.Find("#tab-library").GetAttribute("aria-selected").Should().Be("false");
        cut.Find("#tab-library").GetAttribute("aria-controls").Should().Be("panel-library");
    }

    [Fact]
    public void A_click_switches_the_tab_and_tells_the_page()
    {
        ScratchTab? seen = null;
        var cut = Render(ScratchTab.Build, t => seen = t);

        cut.Do(() => cut.Find("#tab-library").Click());

        seen.Should().Be(ScratchTab.Library);
        cut.Find("#tab-library").GetAttribute("aria-selected").Should().Be("true");
        cut.Find("#tab-build").GetAttribute("aria-selected").Should().Be("false");
    }

    [Fact]
    public void An_arrow_key_moves_the_focus_to_the_newly_selected_tab()
    {
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = Render(ScratchTab.Build, _ => { });

        cut.Find("[role=tablist]").KeyDown(new KeyboardEventArgs { Key = "ArrowRight" });

        cut.WaitForAssertion(() => _ctx.JSInterop.VerifyFocusAsyncInvoke());
    }

    [Fact]
    public void Arrow_keys_move_between_the_tabs()
    {
        ScratchTab? seen = null;
        var cut = Render(ScratchTab.Build, t => seen = t);

        cut.Find("[role=tablist]").KeyDown(new KeyboardEventArgs { Key = "ArrowRight" });
        seen.Should().Be(ScratchTab.Library);
        cut.Find("[role=tablist]").KeyDown(new KeyboardEventArgs { Key = "ArrowLeft" });
        seen.Should().Be(ScratchTab.Build);
    }
}
