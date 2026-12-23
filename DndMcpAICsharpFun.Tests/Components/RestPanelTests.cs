using AwesomeAssertions;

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
    public async Task The_panel_ends_with_the_two_rest_buttons()
    {
        var (cut, _) = await RenderAsync();

        Offers(cut, "Short rest").Should().BeTrue();
        Offers(cut, "Long rest").Should().BeTrue();
        cut.Find(".now-panel").LastElementChild!.ClassList.Should().Contain("rest-box");
    }

    [Theory]
    [InlineData(Viewer, false)]
    [InlineData(Owner, true)]
    public async Task A_viewer_or_a_hero_in_a_fight_has_no_rest_buttons(long reader, bool fight)
    {
        var (cut, _) = await RenderAsync(RestData.Read(RestData.Rest(open: RestData.Open()), inFight: fight), reader);

        cut.FindAll(".rest-box button").Should().BeEmpty();
        Offers(cut, "Long rest").Should().BeFalse();
    }

    [Fact]
    public async Task The_long_form_lists_what_comes_back_and_nothing_has_changed()
    {
        var gains = RestData.Gains(
            hp: 23, tempLost: 4, slots: [new SlotsLeft(1, 2, 4)], pact: 1, dice: new() { [10] = 3 }, exhaustion: 1);
        var (cut, _) = await RenderAsync(RestData.Read(RestData.Rest(gains, lastLong: RestData.Stamp.AddDays(-1))));

        Press(cut, "Long rest");

        cut.WaitForAssertion(() => Lines(cut).Should().Equal(
            "+23 HP", "2 level 1 slots", "1 warlock slot", "3 Hit Dice (d10)", "1 level of exhaustion",
            "temporary HP end"));
        Box(cut).Should().Contain("Last long rest: 2026-12-23");
        Offers(cut, "Take the long rest").Should().BeTrue();
        _source.RestCalls.Should().BeEmpty();

        Press(cut, "Cancel");
        cut.WaitForAssertion(() => cut.FindAll(".rest-gains").Should().BeEmpty());
    }

    [Fact]
    public async Task A_long_rest_that_gives_nothing_says_so()
    {
        var (cut, _) = await RenderAsync();

        Press(cut, "Long rest");

        cut.WaitForAssertion(() => Box(cut).Should().Contain("Nothing to give back."));
    }

    [Fact]
    public async Task A_refused_long_rest_shows_the_reason_and_is_locked()
    {
        var (cut, _) = await RenderAsync(RestData.Read(RestData.Rest(longRefusal: RestRefusal.NoHitPoints)));

        Press(cut, "Long rest");

        cut.WaitForAssertion(() => Box(cut).Should().Contain("No rest at 0 HP.").And.NotContain("Nothing to give back."));
        Locked(cut, "Take the long rest").Should().BeTrue();
    }

    [Fact]
    public async Task The_food_box_is_on_and_unticking_it_changes_the_list()
    {
        _source.Rest = o => o.AteAndDrank ? null : RestData.Rest(RestData.Gains(hp: 23));
        var fed = RestData.Rest(RestData.Gains(hp: 23, exhaustion: 1));
        var (cut, _) = await RenderAsync(RestData.Read(fed, RestData.Hero(exhaustion: 2)));
        Press(cut, "Long rest");
        cut.Find(".rest-box input[type=checkbox]").HasAttribute("checked").Should().BeTrue();

        cut.Do(() => cut.Find(".rest-box input[type=checkbox]").Change(false));

        cut.WaitForAssertion(() => Lines(cut).Should().Equal("+23 HP"));
        Box(cut).Should().Contain("Ate and drank");
    }

    [Fact]
    public async Task The_dice_choice_takes_the_place_of_the_Hit_Dice_line_and_locks_until_it_adds_up()
    {
        var rest = RestData.Rest(RestData.Gains(hp: 23, dice: new() { [10] = 3, [6] = 1 }), diceBack: 4);
        var (cut, _) = await RenderAsync(RestData.Read(
            rest, RestData.Hero(dice: [new HitDiceLeft(10, 2, 5), new HitDiceLeft(6, 0, 3)])));
        Press(cut, "Long rest");

        cut.WaitForAssertion(() => Lines(cut).Should().Equal("+23 HP"));
        Box(cut).Should().Contain("Choose which 4 Hit Dice come back").And.Contain("3 of 3 d10").And.Contain("1 of 3 d6");
        Locked(cut, "Take the long rest").Should().BeFalse();

        cut.Do(() => cut.Find(".rest-box button[aria-label='One d10 Hit Die less']").Click());

        cut.WaitForAssertion(() => Locked(cut, "Take the long rest").Should().BeTrue());
        Lines(cut).Should().Equal("+23 HP");
        cut.Find(".rest-box button[aria-label='One d10 Hit Die more']").HasAttribute("disabled").Should().BeFalse();
        cut.Find(".rest-box button[aria-label='One d6 Hit Die more']").HasAttribute("disabled").Should().BeFalse();
    }

    [Fact]
    public async Task One_die_to_choose_is_asked_in_the_singular()
    {
        var rest = RestData.Rest(RestData.Gains(dice: new() { [10] = 1 }), diceBack: 1);
        var (cut, _) = await RenderAsync(RestData.Read(
            rest, RestData.Hero(dice: [new HitDiceLeft(10, 4, 5), new HitDiceLeft(6, 2, 3)])));

        Press(cut, "Long rest");

        cut.WaitForAssertion(() => Box(cut).Should().Contain("Choose which Hit Die comes back"));
    }

    [Fact]
    public async Task The_long_form_says_an_open_short_rest_will_be_closed()
    {
        const string line = "A short rest is open. A long rest closes it.";
        var (cut, _) = await RenderAsync();
        Press(cut, "Long rest");
        Box(cut).Should().NotContain(line);

        var (open, _) = await RenderAsync(RestData.Read(RestData.Rest(open: RestData.Open())));
        Press(open, "Long rest");

        open.WaitForAssertion(() => open.Find(".rest-box .muted").TextContent.Should().Be(line));
    }

    [Fact]
    public async Task The_buttons_that_complete_a_rest_are_the_gold_ones()
    {
        static string[] Gold(IRenderedComponent<HeroNowPanel> cut) =>
            [.. cut.FindAll(".rest-box button.btn--primary").Select(b => b.TextContent.Trim())];

        var (cut, _) = await RenderAsync();
        Gold(cut).Should().BeEmpty();
        Press(cut, "Long rest");
        cut.WaitForAssertion(() => Gold(cut).Should().Equal("Take the long rest"));
        Press(cut, "Cancel");
        Press(cut, "Short rest");
        cut.WaitForAssertion(() => Gold(cut).Should().Equal("Start the short rest"));

        var (open, _) = await RenderAsync(RestData.Read(RestData.Rest(open: RestData.Open())));
        Gold(open).Should().Equal("Finish rest");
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

    [Theory]
    [InlineData(14, "Roll a d10 +2")]
    [InlineData(8, "Roll a d10 -1")]
    [InlineData(10, "Roll a d10")]
    [InlineData(0, "Roll a d10")] // a score nobody filled in
    public async Task The_roll_button_names_the_Constitution_modifier(int constitution, string button)
    {
        var (cut, _) = await RenderAsync(
            RestData.Read(RestData.Rest(open: RestData.Open())), constitution: constitution);

        Offers(cut, button).Should().BeTrue();
    }

    [Fact]
    public async Task An_open_rest_shows_by_itself_with_its_rolls()
    {
        var open = RestData.Open(new RolledHitDie(10, 7, 9), new RolledHitDie(6, 1, 3));
        var now = RestData.Hero(
            dice: [new HitDiceLeft(10, 4, 5), new HitDiceLeft(6, 0, 1)], unknown: ["Homebrew"]);
        var (cut, _) = await RenderAsync(
            RestData.Read(RestData.Rest(open: open, shortPreview: RestData.Gains(hp: 12, pact: 2)), now));

        Box(cut).Should().Contain("Hit Dice left: 4 of 5 (d10), 0 of 1 (d6)").And.Contain("rolled 7, +9 HP")
            .And.Contain("rolled 1, +3 HP").And.Contain("Homebrew: Hit Die unknown").And.Contain("Rolled HP stays.");
        Lines(cut).Should().Equal("2 warlock slots");
        Locked(cut, "Roll a d10 +2").Should().BeFalse();
        Locked(cut, "Roll a d6 +2").Should().BeTrue();

        Press(cut, "Roll a d10 +2");
        Press(cut, "Cancel rest");
        Press(cut, "Finish rest");

        cut.WaitForAssertion(() => _source.RestCalls.Should()
            .Equal($"roll {HeroId} d10", $"cancel {HeroId}", $"finish {HeroId}"));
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

    [Fact]
    public async Task A_refusal_is_an_alert_and_everything_locks_while_a_call_runs()
    {
        var (cut, _) = await RenderAsync(RestData.Read(RestData.Rest(open: RestData.Open())));
        var held = new TaskCompletionSource<RestResult>();
        _source.Rested = held.Task;

        Press(cut, "Roll a d10 +2");

        cut.WaitForAssertion(() => Locked(cut, "Roll a d10 +2").Should().BeTrue());
        Locked(cut, "Finish rest").Should().BeTrue();
        Locked(cut, "Cancel rest").Should().BeTrue();
        Locked(cut, "Long rest").Should().BeTrue();

        held.SetResult(new RestResult(null, RestRefusal.FullHp));

        cut.WaitForAssertion(() => cut.Find(".rest-box [role=alert]").TextContent.Should().Be("Already at full HP."));
        Locked(cut, "Roll a d10 +2").Should().BeFalse();
    }

    [Fact]
    public async Task The_panel_shows_the_new_hit_points_after_a_roll()
    {
        var (cut, _) = await RenderAsync(RestData.Read(RestData.Rest(open: RestData.Open())));
        var held = new TaskCompletionSource<RestResult>();
        _source.Rested = held.Task;
        Press(cut, "Roll a d10 +2");
        Answer(RestData.Read(RestData.Rest(open: RestData.Open(new RolledHitDie(10, 7, 9))), RestData.Hero(hp: 30)));

        held.SetResult(new RestResult(null, RestRefusal.None));

        cut.WaitForAssertion(() => cut.Find(".now-hp").TextContent.Should().Contain("30 / 44"));
    }

    [Fact]
    public async Task A_taken_rest_closes_the_form_and_says_what_came_back()
    {
        var (cut, _) = await RenderAsync();
        _source.Rested = Task.FromResult(new RestResult(null, RestRefusal.None, Gains: RestData.Gains(hp: 23)));
        Press(cut, "Long rest");

        Press(cut, "Take the long rest");

        cut.WaitForAssertion(() => cut.Find(".rest-box [role=status]").TextContent.Should().Be("Long rest taken: +23 HP."));
        Offers(cut, "Take the long rest").Should().BeFalse();
        Offers(cut, "Long rest").Should().BeTrue();
    }
}
