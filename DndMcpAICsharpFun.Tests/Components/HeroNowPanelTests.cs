using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.State;

using static DndMcpAICsharpFun.Tests.Components.HeroPageData;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The "Now" panel, over a model with a fake source.</summary>
public sealed class HeroNowPanelTests : IAsyncDisposable
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private readonly BunitContext _ctx = new();
    private readonly FakeHeroPageSource _source = new();

    public ValueTask DisposeAsync() => _ctx.DisposeAsync();

    private static HeroNow Full(int exhaustion = 0) => new(
        21, 44, 5,
        [new SlotsLeft(1, 3, 4), new SlotsLeft(2, 0, 2)],
        new SlotsLeft(3, 1, 2),
        [new HitDiceLeft(10, 4, 5), new HitDiceLeft(6, 2, 2)],
        ["Homebrew"],
        exhaustion, new([], []));

    private async Task<(IRenderedComponent<HeroNowPanel> Cut, HeroPageModel Model)> RenderAsync(
        HeroNow? now = null, long reader = Owner, bool inFight = false, bool hpFromFight = false)
    {
        _source.Access = AccessFor(reader);
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Read(HeroId, Owner, AccessFor(reader)));
        _source.Nows[HeroId] = Task.FromResult<HeroNowRead?>(new HeroNowRead(now ?? Full(), inFight, CampaignId, hpFromFight));
        var model = new HeroPageModel(_source, new FakeHeroPagePanels(), reader, new ListLogger());
        await model.OpenAsync(HeroId, Ct);
        return (_ctx.Render<HeroNowPanel>(p => p.Add(c => c.Model, model)), model);
    }

    private static AngleSharp.Dom.IElement Labelled(IRenderedComponent<HeroNowPanel> cut, string label) =>
        cut.FindAll($"[aria-label='{label}']")[0];

    private static AngleSharp.Dom.IElement Button(IRenderedComponent<HeroNowPanel> cut, string text) =>
        cut.FindAll("button").Single(b => b.TextContent.Trim() == text);

    [Fact]
    public async Task Each_slot_is_a_dot_with_a_label_and_full_and_empty_differ_in_shape()
    {
        var (cut, _) = await RenderAsync();

        var first = cut.FindAll("button[aria-label^='Level 1 slot']");
        first.Select(b => b.TextContent.Trim()).Should().Equal("●", "●", "●", "○");
        first[0].GetAttribute("aria-label").Should().Be("Level 1 slot, 3 of 4 left: spend one");
        first[3].GetAttribute("aria-label").Should().Be("Level 1 slot, 3 of 4 left: give one back");
        cut.FindAll("button[aria-label^='Level 3 warlock slot']").Should().HaveCount(2);
    }

    [Fact]
    public async Task A_full_dot_spends_and_an_empty_one_gives_back()
    {
        var (cut, _) = await RenderAsync();

        await Labelled(cut, "Level 1 slot, 3 of 4 left: spend one").ClickAsync(new());
        await Labelled(cut, "Level 2 slot, 0 of 2 left: give one back").ClickAsync(new());
        await Labelled(cut, "Level 3 warlock slot, 1 of 2 left: spend one").ClickAsync(new());
        await Labelled(cut, "Level 3 warlock slot, 1 of 2 left: give one back").ClickAsync(new());

        _source.Steps.Select(s => s.Step).Should().Equal(
            new HeroStep.SpendSlot(1), new HeroStep.RestoreSlot(2), new HeroStep.SpendPactSlot(), new HeroStep.RestorePactSlot());
    }

    [Fact]
    public async Task Hit_points_and_Hit_Dice_are_shown_and_a_class_without_a_die_is_named()
    {
        var (cut, _) = await RenderAsync();

        cut.Find(".now-hp").TextContent.Should().Contain("21 / 44").And.Contain("Temp 5");
        cut.Markup.Should().Contain("d10 4 of 5").And.Contain("d6 2 of 2").And.Contain("Homebrew: Hit Die unknown");
        Labelled(cut, "Give back one d6 Hit Die").HasAttribute("disabled").Should().BeTrue();

        await Labelled(cut, "Spend one d10 Hit Die").ClickAsync(new());
        await Labelled(cut, "Give back one d10 Hit Die").ClickAsync(new());

        _source.Steps.Select(s => s.Step).Should().Equal(new HeroStep.SpendHitDie(10), new HeroStep.RestoreHitDie(10));
    }

    [Theory]
    [InlineData("Damage")]
    [InlineData("Heal")]
    [InlineData("Temp HP")]
    public async Task The_number_field_and_its_button_change_the_hit_points(string button)
    {
        var (cut, model) = await RenderAsync();

        cut.Do(() => cut.Find("input[aria-label='Amount']").Change("8"));
        await Button(cut, button).ClickAsync(new());

        HeroStep expected = button switch
        {
            "Damage" => new HeroStep.Damage(8),
            "Heal" => new HeroStep.Heal(8),
            _ => new HeroStep.GainTempHp(8),
        };
        _source.Steps.Select(s => s.Step).Should().Equal(expected);
        model.Amount.Should().BeEmpty();
        (cut.Find("input[aria-label='Amount']").GetAttribute("value") ?? "").Should().BeEmpty();
    }

    [Fact]
    public async Task A_refusal_is_shown_as_an_alert()
    {
        var (cut, _) = await RenderAsync();
        _source.Step = Task.FromResult(new HeroStepResult(null, StepRefusal.NothingLeft));

        await Labelled(cut, "Level 1 slot, 3 of 4 left: spend one").ClickAsync(new());

        cut.Find("[role=alert]").TextContent.Should().Be("None left.");
    }

    [Fact]
    public async Task A_second_click_while_the_first_is_saving_does_nothing()
    {
        var (cut, _) = await RenderAsync();
        var held = new TaskCompletionSource<HeroStepResult>();
        _source.Step = held.Task;

        var first = Labelled(cut, "Level 1 slot, 3 of 4 left: spend one").ClickAsync(new());
        var second = Labelled(cut, "Level 1 slot, 3 of 4 left: spend one").ClickAsync(new());
        await cut.InvokeAsync(() => { });
        _source.Steps.Should().ContainSingle();
        held.SetResult(new HeroStepResult(null, StepRefusal.None));
        await first;
        await second;
    }

    [Theory]
    [InlineData(0, true, false)]
    [InlineData(3, false, false)]
    [InlineData(6, false, true)]
    public async Task Exhaustion_stops_at_its_ends(int level, bool noLower, bool noRaise)
    {
        var (cut, _) = await RenderAsync(Full(level));

        cut.Find(".now-exhaustion .data").TextContent.Should().Be(level.ToString());
        cut.Markup.Contains("dies at exhaustion 6").Should().Be(level == 6);
        Labelled(cut, "Lower exhaustion").HasAttribute("disabled").Should().Be(noLower);
        Labelled(cut, "Raise exhaustion").HasAttribute("disabled").Should().Be(noRaise);
    }

    [Theory]
    [InlineData(false, false, true)]  // out of a fight: the shown maximum is the worked-out one
    [InlineData(true, false, false)]  // the fight's maximum, typed by the DM or from an older fight
    [InlineData(true, true, true)]
    public async Task The_exhaustion_note_stands_beside_a_halved_maximum_only(bool hpFromFight, bool halved, bool noted)
    {
        _source.Access = AccessFor(Owner);
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Read(HeroId, Owner, AccessFor(Owner)));
        _source.Nows[HeroId] = Task.FromResult<HeroNowRead?>(
            new HeroNowRead(Full(4), hpFromFight, CampaignId, hpFromFight, FightMaxHalved: halved));
        var model = new HeroPageModel(_source, new FakeHeroPagePanels(), Owner, new ListLogger());
        await model.OpenAsync(HeroId, Ct);
        // The note speaks of the 2014 maximum.
        model.Edition.Should().Be(DndVersion.Edition2014);

        var cut = _ctx.Render<HeroNowPanel>(p => p.Add(c => c.Model, model));

        cut.Find(".now-hp").TextContent.Contains("Exhaustion 4").Should().Be(noted);
    }

    [Fact]
    public async Task A_reader_sees_the_numbers_and_has_nothing_to_press()
    {
        var (cut, _) = await RenderAsync(reader: Viewer);

        cut.FindAll("button").Should().BeEmpty();
        cut.FindAll("input").Should().BeEmpty();
        cut.Find("[aria-label='Level 1 slot, 3 of 4 left']").TextContent.Should().Be("●●●○");
        cut.Markup.Should().Contain("21 / 44").And.Contain("d10 4 of 5");
    }

    [Fact]
    public async Task In_a_fight_the_hit_points_are_locked_and_the_rest_stays()
    {
        var (cut, _) = await RenderAsync(inFight: true, hpFromFight: true);

        cut.Markup.Should().Contain("In a fight: HP changes on the Game table.");
        cut.Find($"a[href='/campaigns/{CampaignId}/table']").TextContent.Should().Be("Open the Game table");
        cut.FindAll("input").Should().BeEmpty();
        cut.FindAll("button").Should().NotContain(b => b.TextContent.Trim() == "Damage");
        cut.FindAll("button[aria-label^='Level 1 slot']").Should().HaveCount(4);
        cut.FindAll("button[aria-label='Raise exhaustion']").Should().ContainSingle();
    }

    [Fact]
    public async Task Hit_points_from_before_the_fight_are_named_as_such()
    {
        var (cut, _) = await RenderAsync(inFight: true);

        cut.Markup.Should().Contain("In a fight: this is the HP from before it. HP changes on the Game table.");
    }

    [Fact]
    public async Task A_press_refused_by_a_fight_says_the_line_once()
    {
        var (cut, _) = await RenderAsync();
        _source.Step = Task.FromResult(new HeroStepResult(null, StepRefusal.InFight));
        _source.Nows[HeroId] = Task.FromResult<HeroNowRead?>(new HeroNowRead(Full(), true, CampaignId));
        cut.Do(() => cut.Find("input[aria-label='Amount']").Change("2"));

        await Button(cut, "Damage").ClickAsync(new());

        cut.FindAll("p").Count(p => p.TextContent.Contains("In a fight:")).Should().Be(1);
    }

    [Fact]
    public async Task A_state_that_cannot_be_read_is_one_sentence()
    {
        _source.Access = AccessFor(Owner);
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Read(HeroId, Owner, AccessFor(Owner)));
        _source.Nows[HeroId] = Task.FromException<HeroNowRead?>(new InvalidOperationException("down"));
        var model = new HeroPageModel(_source, new FakeHeroPagePanels(), Owner, new ListLogger());
        await model.OpenAsync(HeroId, Ct);

        var cut = _ctx.Render<HeroNowPanel>(p => p.Add(c => c.Model, model));

        cut.Find("p").TextContent.Should().Be("The hit points and slots couldn't be read.");
        cut.FindAll("button").Should().BeEmpty();
    }
}
