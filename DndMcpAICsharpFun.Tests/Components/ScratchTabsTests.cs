using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.CompanionUI.Live;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The Encounter builder page's tab strip: Dice first, Encounter second.</summary>
public sealed class ScratchTabsTests : IDisposable
{
    private readonly BunitContext _ctx = new();

    public void Dispose() => _ctx.Dispose();

    private IRenderedComponent<ScratchTabs> Render(ScratchTab selected, Action<ScratchTab> changed) =>
        _ctx.Render<ScratchTabs>(p => p
            .Add(c => c.Selected, selected)
            .Add(c => c.SelectedChanged, EventCallback.Factory.Create<ScratchTab>(this, changed)));

    [Fact]
    public void Dice_is_first_and_the_selected_tab_is_marked()
    {
        var cut = Render(ScratchTab.Dice, _ => { });

        cut.FindAll("button[role=tab]").Select(t => t.TextContent.Trim()).Should().Equal("Dice", "Encounter");
        cut.Find("#tab-dice").GetAttribute("aria-selected").Should().Be("true");
        cut.Find("#tab-encounter").GetAttribute("aria-selected").Should().Be("false");
        cut.Find("#tab-encounter").GetAttribute("aria-controls").Should().Be("panel-encounter");
    }

    [Fact]
    public void A_click_switches_the_tab_and_tells_the_page()
    {
        ScratchTab? seen = null;
        var cut = Render(ScratchTab.Dice, t => seen = t);

        cut.Find("#tab-encounter").Click();

        seen.Should().Be(ScratchTab.Encounter);
        cut.Find("#tab-encounter").GetAttribute("aria-selected").Should().Be("true");
        cut.Find("#tab-dice").GetAttribute("aria-selected").Should().Be("false");
    }

    [Fact]
    public void Arrow_keys_move_between_the_tabs()
    {
        ScratchTab? seen = null;
        var cut = Render(ScratchTab.Dice, t => seen = t);

        cut.Find("[role=tablist]").KeyDown(new KeyboardEventArgs { Key = "ArrowRight" });
        seen.Should().Be(ScratchTab.Encounter);
        cut.Find("[role=tablist]").KeyDown(new KeyboardEventArgs { Key = "ArrowLeft" });
        seen.Should().Be(ScratchTab.Dice);
    }
}
