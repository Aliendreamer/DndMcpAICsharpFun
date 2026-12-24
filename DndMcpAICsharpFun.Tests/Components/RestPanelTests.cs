using AwesomeAssertions;
using AwesomeAssertions.Execution;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Campaigns.State;

using static DndMcpAICsharpFun.Tests.Components.HeroPageData;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The rest buttons and forms of the "Now" panel, over a model with a fake source.</summary>
public sealed class RestPanelTests : IAsyncDisposable
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private readonly BunitContext _ctx = new();
    private readonly FakeHeroPageSource _source = new();

    public ValueTask DisposeAsync() => _ctx.DisposeAsync();

    private async Task<(IRenderedComponent<HeroNowPanel> Cut, HeroPageModel Model)> RenderAsync(
        HeroNowRead? now = null, long reader = Owner, int constitution = 14)
    {
        _source.Access = AccessFor(reader);
        var read = Read(HeroId, Owner, AccessFor(reader));
        read.Hero.LatestSnapshot!.Sheet.Constitution = constitution;
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(read);
        Answer(now ?? RestData.Read());
        var model = new HeroPageModel(_source, new FakeHeroPagePanels(), reader, new ListLogger());
        await model.OpenAsync(HeroId, Ct);
        return (_ctx.Render<HeroNowPanel>(p => p.Add(c => c.Model, model)), model);
    }

    private void Answer(HeroNowRead now) => _source.Nows[HeroId] = Task.FromResult<HeroNowRead?>(now);

    private static void Press(IRenderedComponent<HeroNowPanel> cut, string text) =>
        cut.Do(() => cut.FindAll(".rest-box button").Single(b => b.TextContent.Trim() == text).Click());

    private static bool Offers(IRenderedComponent<HeroNowPanel> cut, string text) =>
        cut.FindAll("button").Any(b => b.TextContent.Trim() == text);

    private static bool Locked(IRenderedComponent<HeroNowPanel> cut, string text) =>
        cut.FindAll(".rest-box button").Single(b => b.TextContent.Trim() == text).HasAttribute("disabled");

    private static string Box(IRenderedComponent<HeroNowPanel> cut) => cut.Find(".rest-box").TextContent;

    private static IEnumerable<string> Lines(IRenderedComponent<HeroNowPanel> cut) =>
        cut.FindAll(".rest-gains li").Select(li => li.TextContent.Trim());

    [Fact]
    public async Task A_refused_long_rest_shows_the_reason_and_is_locked()
    {
        var (cut, _) = await RenderAsync(RestData.Read(RestData.Rest(longRefusal: RestRefusal.NoHitPoints)));

        Press(cut, "Long rest");

        cut.WaitForAssertion(() => Box(cut).Should().Contain("No rest at 0 HP.").And.NotContain("Nothing to give back."));
        Locked(cut, "Take the long rest").Should().BeTrue();
    }

    [Fact]
    public async Task A_press_on_Short_rest_asks_and_a_second_button_starts_it()
    {
        var rest = RestData.Rest(shortPreview: RestData.Gains(pact: 2));
        var (cut, _) = await RenderAsync(RestData.Read(rest));

        Press(cut, "Short rest");

        cut.WaitForAssertion(() => Box(cut).Should()
            .Contain("Hit Dice left: 4 of 5 (d10)").And.Contain("Comes back when you finish:"));
        Lines(cut).Should().Equal("2 warlock slots");
        _source.RestCalls.Should().BeEmpty();

        Press(cut, "Start the short rest");

        cut.WaitForAssertion(() => _source.RestCalls.Should().Equal($"start {HeroId}"));
    }

    [Fact]
    public async Task While_a_rest_is_open_a_long_rest_and_the_panels_own_buttons_still_work()
    {
        var (cut, _) = await RenderAsync(RestData.Read(RestData.Rest(open: RestData.Open())));

        Offers(cut, "Long rest").Should().BeTrue();
        Offers(cut, "Short rest").Should().BeFalse();
        cut.Find("button[aria-label='Raise exhaustion']").HasAttribute("disabled").Should().BeFalse();

        Press(cut, "Long rest");

        cut.WaitForAssertion(() => Offers(cut, "Take the long rest").Should().BeTrue());
        Offers(cut, "Finish rest").Should().BeFalse();
    }

}
