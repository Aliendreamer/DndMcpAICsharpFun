using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;

using Microsoft.AspNetCore.Components.Web;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>"Different from the build": Escape closes it without taking either pick.</summary>
public sealed class BuildConfirmDialogTests
{
    [Fact]
    public async Task Escape_cancels_and_keeps_neither_pick()
    {
        await using var ctx = new BunitContext();
        var cancelled = 0;
        var picked = 0;
        var cut = ctx.Render<BuildConfirmDialog>(p => p
            .Add(x => x.Differences, [])
            .Add(x => x.OnCancel, () => cancelled++)
            .Add(x => x.OnKeep, () => picked++)
            .Add(x => x.OnUseBuild, () => picked++));

        var dialog = cut.Find("[role=alertdialog]");
        dialog.HasAttribute("tabindex").Should().BeTrue("the focus has to be able to move into it");
        await dialog.KeyDownAsync(new KeyboardEventArgs { Key = "Escape" });

        cancelled.Should().Be(1);
        picked.Should().Be(0);
    }
}