using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.Features.Encounters;

using Microsoft.AspNetCore.Components.Web;

namespace DndMcpAICsharpFun.Tests.Components;

public sealed class MonsterPickerTests : IDisposable
{
    private readonly BunitContext _ctx = new();

    public MonsterPickerTests() => _ctx.JSInterop.Mode = JSRuntimeMode.Loose;

    public void Dispose() => _ctx.Dispose();

    private static List<MonsterRef> Many(int count) =>
        [.. Enumerable.Range(0, count).Select(i => new MonsterRef($"m{i:D3}", $"Monster {i:D3}", 1 + i / 20, 200))];

    [Fact]
    public void Every_match_can_be_reached_not_only_the_first_page()
    {
        var cut = _ctx.Render<MonsterPicker>(p => p.Add(x => x.Monsters, Many(150)));

        cut.Find(".monster-picker-title").TextContent.Should().Contain("150 match");
        // bUnit draws only part of a virtualized list; the old picker stopped at 60 rows behind a "type a name" note
        cut.FindAll(".monster-option").Should().HaveCountGreaterThan(60,
            "the strongest monsters at the end of a wide CR range must be in the list, not cut off");
        cut.Markup.Should().NotContain("Type a name to narrow");
    }

    [Fact]
    public void Arrow_keys_reach_rows_past_the_old_cap_and_scroll_them_into_view()
    {
        var cut = _ctx.Render<MonsterPicker>(p => p.Add(x => x.Monsters, Many(80)));
        var input = cut.Find("input.monster-picker-input");

        input.KeyDown(new KeyboardEventArgs { Key = "ArrowUp" });

        cut.Find(".monster-option.active").TextContent.Should().StartWith("Monster 079");
        _ctx.JSInterop.Invocations.Should().Contain(i => i.Identifier == "scrollListRowIntoView");
    }
}
