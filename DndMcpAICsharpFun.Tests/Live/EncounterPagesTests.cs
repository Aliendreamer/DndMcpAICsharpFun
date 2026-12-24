using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Encounters;

namespace DndMcpAICsharpFun.Tests.Live;

public sealed class EncounterPagesTests
{
    private static EncounterPage Page(int total, params string[] names) => new([.. names.Select((n, i) => new SavedEncounterView(
        i + 1, n, DndVersion.Edition2014, [], Difficulty.Easy, Difficulty.Easy, 0, 0, null, null, [1], default, default, []))], total);

    [Fact]
    public async Task Clearing_a_search_that_found_nothing_keeps_the_box_while_the_list_is_read()
    {
        using var pages = new EncounterPages((search, _, _) => Task.FromResult(search == "zzz" ? Page(0) : Page(1, "Cats")), _ => { });
        await pages.LoadAsync();
        await pages.SearchAsync("zzz");
        pages.Items.Should().BeEmpty();

        var clearing = pages.SearchAsync("");

        pages.ShowBar.Should().BeTrue();
        await clearing;
        pages.Items.Should().ContainSingle();
    }

    [Fact]
    public async Task A_slow_older_read_does_not_replace_a_newer_one()
    {
        var slow = new TaskCompletionSource<EncounterPage>();
        using var pages = new EncounterPages((search, _, _) => search == "" ? slow.Task : Task.FromResult(Page(1, "Found")), _ => { });
        var first = pages.LoadAsync();
        await pages.SearchAsync("fo");

        slow.SetResult(Page(2, "Old", "Older"));
        await first;

        pages.Items.Select(e => e.Name).Should().Equal("Found");
        pages.Total.Should().Be(1);
    }
}
