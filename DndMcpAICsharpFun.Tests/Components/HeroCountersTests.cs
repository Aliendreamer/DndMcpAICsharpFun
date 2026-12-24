using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Live;

using static DndMcpAICsharpFun.Tests.Components.HeroPageData;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The counters of the "Now" panel, over a model with a fake source.</summary>
public sealed class HeroCountersTests : IAsyncDisposable
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private static readonly LiveChange Party = new(CampaignPart.Party, HeroId);

    private readonly BunitContext _ctx = new();
    private readonly FakeHeroPageSource _source = new();

    public ValueTask DisposeAsync() => _ctx.DisposeAsync();

    private static readonly UsesBack None = new(), All = new(All: true);

    private static HeroCounter Counter(
        string name, int left, int? max, string source = "Barbarian", bool own = false, int waitRests = 0,
        int? waitDays = null, bool canWait = false, UsesBack? shortRest = null, UsesBack? longRest = null) =>
        new($"k.{name}", name, own ? "" : source, left, max, shortRest ?? None, longRest ?? All, own, waitRests,
            waitDays, canWait);

    private void Answer(HeroCounter[] counters, params string[] withoutCount) =>
        _source.Nows[HeroId] = Task.FromResult<HeroNowRead?>(new HeroNowRead(
            new HeroNow(21, 44, 0, [], null, [], [], 0, new(counters, withoutCount)), false, CampaignId));

    private async Task<(IRenderedComponent<HeroNowPanel> Cut, HeroPageModel Model)> RenderAsync(long reader = Owner)
    {
        _source.Access = AccessFor(reader);
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Read(HeroId, Owner, AccessFor(reader)));
        var model = new HeroPageModel(_source, new FakeHeroPagePanels(), reader, new ListLogger());
        await model.OpenAsync(HeroId, Ct);
        return (_ctx.Render<HeroNowPanel>(p => p.Add(c => c.Model, model)), model);
    }

    private async Task LiveAsync(IRenderedComponent<HeroNowPanel> cut, HeroPageModel model)
    {
        await cut.InvokeAsync(() => model.OnLiveAsync(Party));
        cut.Render();
    }

    // The page's gaps are CSS, so lines are compared without blanks.
    private static string Squash(string text) => string.Concat(text.Where(c => !char.IsWhiteSpace(c)));

    private static string[] Lines(IRenderedComponent<HeroNowPanel> cut) =>
        [.. cut.FindAll(".counter-line").Select(l => Squash(l.TextContent))];

    private static void Press(IRenderedComponent<HeroNowPanel> cut, string label) =>
        cut.Do(() => cut.Find($"button[aria-label='{label}']").Click());

    private static void PressText(IRenderedComponent<HeroNowPanel> cut, string text) =>
        cut.Do(() => cut.FindAll("button").Single(b => b.TextContent.Trim() == text).Click());

    private static void Type(IRenderedComponent<HeroNowPanel> cut, string label, string value) =>
        cut.Do(() => cut.Find($"[aria-label='{label}']").Change(value));

    private static string? Value(IRenderedComponent<HeroNowPanel> cut, string label) =>
        cut.Find($"[aria-label='{label}']").GetAttribute("value");

    private static bool Disabled(IRenderedComponent<HeroNowPanel> cut, string label) =>
        cut.Find($"button[aria-label='{label}']").HasAttribute("disabled");

    private IEnumerable<HeroStep> Steps => _source.Steps.Select(s => s.Step);

    [Fact]
    public async Task Each_counter_is_one_line_with_its_numbers_and_what_a_rest_gives_back()
    {
        Answer(
        [
            Counter("Rage", 2, 3),
            Counter("Second Wind", 0, 2, "Fighter", shortRest: new UsesBack(Number: 1)),
            Counter("Lucky", 3, 3, "Lucky"),
            Counter("Wild Shape", 0, null, "Druid", shortRest: All),
            Counter("Moon Blessing", 1, 2, own: true, longRest: None),
        ]);

        var (cut, _) = await RenderAsync();

        Lines(cut).Should().Equal(new[]
        {
            "Rage Barbarian 2 of 3 − + long rest: all",
            "Second Wind Fighter 0 of 2 − + short rest: 1, long rest: all",
            "Lucky 3 of 3 − + long rest: all",
            "Wild Shape Druid unlimited short rest: all, long rest: all",
            "Moon Blessing own 1 of 2 − + no rest gives it back Edit Remove",
        }.Select(Squash));
        Disabled(cut, "Use one Second Wind").Should().BeTrue();
        Disabled(cut, "Give back one Lucky").Should().BeTrue();
    }

    [Fact]
    public async Task The_buttons_spend_and_give_back_one_use()
    {
        Answer([Counter("Rage", 2, 3)]);
        var (cut, _) = await RenderAsync();

        Press(cut, "Use one Rage");
        Press(cut, "Give back one Rage");

        cut.WaitForAssertion(() => Steps.Should().Equal(
            new HeroStep.SpendUse("k.Rage"), new HeroStep.RestoreUse("k.Rage")));
    }

    [Fact]
    public async Task A_large_counter_takes_a_typed_amount_that_a_live_reload_keeps()
    {
        Answer([Counter("Lay on Hands", 25, 25, "Paladin")]);
        var (cut, model) = await RenderAsync();
        Type(cut, "Amount for Lay on Hands", "7");

        await LiveAsync(cut, model);

        Value(cut, "Amount for Lay on Hands").Should().Be("7");
        Press(cut, "Use Lay on Hands");
        cut.WaitForAssertion(() => Steps.Should().Equal(new HeroStep.SpendUse("k.Lay on Hands", 7)));
        cut.WaitForAssertion(() => (Value(cut, "Amount for Lay on Hands") ?? "").Should().BeEmpty());
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("0")]
    public async Task A_typed_amount_that_is_no_number_of_uses_is_refused_without_a_call(string typed)
    {
        Answer([Counter("Lay on Hands", 25, 25, "Paladin")]);
        var (cut, _) = await RenderAsync();
        Type(cut, "Amount for Lay on Hands", typed);

        Press(cut, "Use Lay on Hands");

        cut.WaitForAssertion(() => cut.Find("[role=alert]").TextContent.Should().Be("Enter a number from 1 to 9999."));
        Steps.Should().BeEmpty();
    }

    [Fact]
    public async Task More_than_is_left_says_that_it_is_not_enough()
    {
        Answer([Counter("Lay on Hands", 3, 25, "Paladin")]);
        _source.Step = Task.FromResult(new HeroStepResult(null, StepRefusal.NothingLeft));
        var (cut, _) = await RenderAsync();
        Type(cut, "Amount for Lay on Hands", "7");

        Press(cut, "Use Lay on Hands");

        cut.WaitForAssertion(() => cut.Find("[role=alert]").TextContent.Should().Be("Not enough left."));
    }

    [Theory]
    [InlineData(5, null, "back after 5 long rests")]
    [InlineData(1, null, "back after 1 long rest")]
    [InlineData(0, 7, "back after 7 days")]
    public async Task A_waiting_counter_says_how_long_and_can_still_be_given_back(int rests, int? days, string text)
    {
        Answer([Counter("Divine Intervention", 0, 1, "Cleric", waitRests: rests, waitDays: days)]);

        var (cut, _) = await RenderAsync();

        Lines(cut).Single().Should().Contain(Squash(text));
        Disabled(cut, "Give back one Divine Intervention").Should().BeFalse();
        cut.Markup.Should().NotContain("strongest form");
    }

    [Fact]
    public async Task The_strongest_form_starts_the_wait()
    {
        Answer([Counter("Divine Intervention", 1, 1, "Cleric", canWait: true)]);
        var (cut, _) = await RenderAsync();

        Press(cut, "Divine Intervention: used its strongest form");

        cut.WaitForAssertion(() => Steps.Should().Equal(new HeroStep.StartWait("k.Divine Intervention")));
    }

    [Fact]
    public async Task A_reader_sees_the_numbers_and_has_nothing_to_press()
    {
        Answer(
            [Counter("Lay on Hands", 25, 25), Counter("Moon Blessing", 1, 2, own: true, canWait: true)],
            "Signature Trick");

        var (cut, _) = await RenderAsync(Viewer);

        cut.FindAll("button").Should().BeEmpty();
        cut.FindAll("input").Should().BeEmpty();
        Lines(cut).Should().HaveCount(3);
        cut.Markup.Should().Contain("25 of 25").And.Contain("Signature Trick: count not in the books");
    }

    [Fact]
    public async Task A_feature_without_a_count_offers_an_own_counter_with_its_name()
    {
        Answer([], "Signature Trick");
        var (cut, _) = await RenderAsync();
        Lines(cut).Should().Equal(Squash("Signature Trick: count not in the books Add a counter"));

        Press(cut, "Add a counter for Signature Trick");

        cut.WaitForAssertion(() => Value(cut, "Counter name").Should().Be("Signature Trick"));
    }

    [Fact]
    public async Task A_new_own_counter_comes_back_on_a_long_rest_unless_said_otherwise()
    {
        Answer([]);
        var (cut, model) = await RenderAsync();
        PressText(cut, "+ Own counter");
        Type(cut, "Counter name", "Moon Blessing");
        Type(cut, "Counter uses", "2");

        PressText(cut, "Save");

        cut.WaitForAssertion(() => Steps.Should().Equal(new HeroStep.AddOwnCounter("Moon Blessing", 2, None, All)));
        cut.WaitForAssertion(() => cut.FindAll(".counter-form").Should().BeEmpty());
    }

    [Fact]
    public async Task What_each_rest_gives_back_can_be_a_number_and_a_live_reload_keeps_the_form()
    {
        Answer([]);
        var (cut, model) = await RenderAsync();
        PressText(cut, "+ Own counter");
        Type(cut, "Counter name", "Moon Blessing");
        Type(cut, "Counter uses", "4");
        Type(cut, "Short rest gives back", "Number");
        Type(cut, "Uses back on a short rest", "2");
        Type(cut, "Long rest gives back", "Nothing");

        await LiveAsync(cut, model);

        Value(cut, "Counter name").Should().Be("Moon Blessing");
        Value(cut, "Uses back on a short rest").Should().Be("2");
        PressText(cut, "Save");
        cut.WaitForAssertion(() => Steps.Should().Equal(
            new HeroStep.AddOwnCounter("Moon Blessing", 4, new UsesBack(Number: 2), None)));
    }

    [Theory]
    [InlineData("", "2", "Give a name of 1 to 60 characters.")]
    [InlineData("Moon", "0", "Enter a number from 1 to 99.")]
    [InlineData("Moon", "100", "Enter a number from 1 to 99.")]
    public async Task A_form_that_cannot_be_saved_says_why_and_stays(string name, string uses, string why)
    {
        Answer([]);
        var (cut, _) = await RenderAsync();
        PressText(cut, "+ Own counter");
        Type(cut, "Counter name", name);
        Type(cut, "Counter uses", uses);

        PressText(cut, "Save");

        cut.WaitForAssertion(() => cut.Find("[role=alert]").TextContent.Should().Be(why));
        cut.FindAll(".counter-form").Should().ContainSingle();
        Steps.Should().BeEmpty();
    }

    [Fact]
    public async Task A_refused_save_keeps_what_was_typed()
    {
        Answer([]);
        _source.Step = Task.FromResult(new HeroStepResult(null, StepRefusal.TooMany));
        var (cut, _) = await RenderAsync();
        PressText(cut, "+ Own counter");
        Type(cut, "Counter name", "Moon");
        Type(cut, "Counter uses", "1");

        PressText(cut, "Save");

        cut.WaitForAssertion(() => cut.Find("[role=alert]").TextContent.Should().Be("At most 20 own counters."));
        Value(cut, "Counter name").Should().Be("Moon");
    }

    [Fact]
    public async Task Editing_fills_the_form_and_saves_a_change()
    {
        Answer([Counter("Moon Blessing", 1, 2, own: true, shortRest: new UsesBack(Number: 1))]);
        var (cut, _) = await RenderAsync();
        Press(cut, "Edit Moon Blessing");
        Value(cut, "Counter uses").Should().Be("2");
        Value(cut, "Uses back on a short rest").Should().Be("1");
        Type(cut, "Counter uses", "3");

        PressText(cut, "Save");

        cut.WaitForAssertion(() => Steps.Should().Equal(new HeroStep.ChangeOwnCounter(
            "k.Moon Blessing", "Moon Blessing", 3, new UsesBack(Number: 1), All)));
    }

    [Fact]
    public async Task A_counter_removed_by_someone_else_while_edited_is_named_and_the_text_stays()
    {
        Answer([Counter("Moon Blessing", 1, 2, own: true)]);
        var (cut, model) = await RenderAsync();
        Press(cut, "Edit Moon Blessing");
        Type(cut, "Counter name", "Moon Gift");
        Answer([]);

        await LiveAsync(cut, model);

        cut.Markup.Should().Contain("This counter was removed meanwhile. Save adds it as a new one.");
        Value(cut, "Counter name").Should().Be("Moon Gift");
        PressText(cut, "Save");
        cut.WaitForAssertion(() => Steps.Should().Equal(new HeroStep.AddOwnCounter("Moon Gift", 2, None, All)));
    }

    [Fact]
    public async Task Removing_asks_once()
    {
        Answer([Counter("Moon Blessing", 1, 2, own: true)]);
        var (cut, _) = await RenderAsync();

        Press(cut, "Remove Moon Blessing");

        cut.Markup.Should().Contain("Remove Moon Blessing?");
        Steps.Should().BeEmpty();
        PressText(cut, "Keep");
        cut.WaitForAssertion(() => cut.Markup.Should().NotContain("Remove Moon Blessing?"));

        Press(cut, "Remove Moon Blessing");
        PressText(cut, "Remove");

        cut.WaitForAssertion(() => Steps.Should().Equal(new HeroStep.RemoveOwnCounter("k.Moon Blessing")));
    }
}
