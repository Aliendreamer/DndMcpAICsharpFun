using AwesomeAssertions;
using AwesomeAssertions.Execution;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Combat;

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

    [Fact]
    public async Task A_reader_sees_the_numbers_and_has_nothing_to_press()
    {
        var (cut, _) = await RenderAsync(reader: Viewer);

        cut.FindAll("button").Should().BeEmpty();
        cut.FindAll("input").Should().BeEmpty();
        cut.FindAll(".now-coins").Should().ContainSingle("a viewer reads the coins");
        cut.FindAll(".now-coins select").Should().BeEmpty();
        (await RenderAsync(reader: Player)).Item1.FindAll(".now-coins").Should().BeEmpty("another player doesn't");
        cut.Find("[aria-label='Level 1 slot, 3 of 4 left']").TextContent.Should().Be("●●●○");
        cut.Markup.Should().Contain("21 / 44").And.Contain("d10 4 of 5");
    }

    [Fact]
    public async Task In_a_fight_the_hit_points_are_locked_and_the_rest_stays()
    {
        var (cut, _) = await RenderAsync(inFight: true, hpFromFight: true);

        cut.Markup.Should().Contain("In a fight: HP changes on the Game table.");
        cut.Find($"a[href='/campaigns/{CampaignId}/table']").TextContent.Should().Be("Open the Game table");
        cut.FindAll(".now-change input").Should().BeEmpty();
        cut.FindAll(".now-coins input").Should().ContainSingle("coins change in a fight too");
        cut.FindAll("button").Should().NotContain(b => b.TextContent.Trim() == "Damage");
        cut.FindAll("button[aria-label^='Level 1 slot']").Should().HaveCount(4);
        cut.FindAll("button[aria-label='Raise exhaustion']").Should().ContainSingle();

        // Without the fight's own number the panel says the HP is from before it.
        var (before, _) = await RenderAsync(inFight: true);

        before.Markup.Should().Contain("In a fight: this is the HP from before it. HP changes on the Game table.");
    }

    [Fact]
    public async Task Only_a_dm_outside_a_fight_changes_conditions_and_a_toggle_sends_the_whole_set()
    {
        var poisoned = Full() with { Conditions = [Condition.Poisoned] };
        static IEnumerable<AngleSharp.Dom.IElement> Add(IRenderedComponent<HeroNowPanel> cut) =>
            cut.FindAll("button.now-add-cond");

        var (player, _) = await RenderAsync(poisoned, reader: Player);
        Add(player).Should().BeEmpty("the player only reads the conditions");
        player.Find(".now-conditions").TextContent.Should().Contain("Poisoned");

        var (fighting, _) = await RenderAsync(poisoned, reader: CoDm, inFight: true, hpFromFight: true);
        Add(fighting).Should().BeEmpty("a running fight holds the conditions");

        var (cut, _) = await RenderAsync(poisoned, reader: CoDm);
        await Add(cut).Single().ClickAsync(new());
        cut.FindAll(".now-conditions .cond").Should().HaveCount(14);
        await cut.FindAll(".now-conditions .cond").Single(b => b.TextContent.Trim() == "Prone").ClickAsync(new());

        _source.Steps.Select(s => s.Step).OfType<HeroStep.SetCondition>().Single()
            .Should().Be(new HeroStep.SetCondition(Condition.Prone, true));
    }

}