using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Live;

using static DndMcpAICsharpFun.Tests.Components.HeroPageData;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>Feature uses in the rest texts and the choices at the end of a short rest.</summary>
public sealed class RestCountersTests : IAsyncDisposable
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private static readonly LiveChange Party = new(CampaignPart.Party, HeroId);

    private static readonly SlotChoice Arcane = new("wizard.arcane-recovery", "Arcane Recovery", 3, 5);
    private static readonly PointChoice Sorcery = new("s.restoration", "Sorcerous Restoration", "Sorcery Points", 3);
    private static readonly ExtraDieChoice Song = new("Song of Rest", 6);

    private readonly BunitContext _ctx = new();
    private readonly FakeHeroPageSource _source = new();

    public ValueTask DisposeAsync() => _ctx.DisposeAsync();

    private static CounterBack Back(string name, int back = 1) => new(name, name, back);

    private void Answer(HeroRestRead rest, params SlotsLeft[] slots) =>
        _source.Nows[HeroId] = Task.FromResult<HeroNowRead?>(RestData.Read(
            rest, RestData.Hero() with { Slots = slots }));

    private async Task<(IRenderedComponent<HeroNowPanel> Cut, HeroPageModel Model)> RenderAsync()
    {
        _source.Access = AccessFor(Owner);
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Read(HeroId, Owner, AccessFor(Owner)));
        var model = new HeroPageModel(_source, new FakeHeroPagePanels(), Owner, new ListLogger());
        await model.OpenAsync(HeroId, Ct);
        return (_ctx.Render<HeroNowPanel>(p => p.Add(c => c.Model, model)), model);
    }

    private static HeroRestRead Open(
        SlotChoice[]? slots = null, PointChoice[]? points = null, ExtraDieChoice? die = null,
        params RolledHitDie[] rolls) =>
        RestData.Rest(open: RestData.Open(rolls), slotChoices: slots, pointChoices: points, extraDie: die);

    private static void Press(IRenderedComponent<HeroNowPanel> cut, string label) =>
        cut.Do(() => cut.Find($"button[aria-label='{label}']").Click());

    private static void Finish(IRenderedComponent<HeroNowPanel> cut) =>
        cut.Do(() => cut.FindAll(".rest-box button").Single(b => b.TextContent.Trim() == "Finish rest").Click());

    private static void Tick(IRenderedComponent<HeroNowPanel> cut, string label) =>
        cut.Do(() => cut.FindAll("label.rest-check").Single(l => l.TextContent.Trim() == label)
            .QuerySelector("input")!.Change(true));

    [Fact]
    public void The_lines_of_a_rest_name_the_feature_uses_and_the_hit_points_of_the_extra_die()
    {
        var gains = RestData.Gains(hp: 5, uses: [Back("Second Wind"), Back("Rage", 3)], extraHp: 4);

        RestTexts.Gains(gains).Should().Equal("+5 HP", "+4 HP (extra die)", "Second Wind +1", "Rage +3");
    }

    [Fact]
    public void In_one_line_many_feature_uses_are_counted_instead_of_listed()
    {
        var gains = RestData.Gains(uses: [Back("A"), Back("B"), Back("C"), Back("D"), Back("E"), Back("F")]);
        var rest = RestData.Rest(longPreview: gains, shortPreview: gains);

        RestTexts.Done(RestKind.Long, gains).Should().Be("Long rest taken: A +1, B +1, C +1, 3 more.");
        RestTexts.PartyPreview("Alda", rest).Should().Be("Alda: A +1, B +1, C +1, 3 more");
        RestTexts.PartyOpen("Alda", rest).Should().Be("Alda: A +1, B +1, C +1, 3 more when finished");
    }

    [Fact]
    public void Feature_uses_alone_are_not_nothing_to_give_back()
    {
        var rest = RestData.Rest(longPreview: RestData.Gains(uses: [Back("Rage")]));

        RestTexts.PartyPreview("Alda", rest).Should().Be("Alda: Rage +1");
    }

    [Fact]
    public async Task Slots_are_chosen_up_to_the_levels_and_go_with_the_finish()
    {
        Answer(Open(slots: [Arcane]), new SlotsLeft(1, 2, 4), new SlotsLeft(2, 0, 3), new SlotsLeft(3, 2, 2));
        var (cut, _) = await RenderAsync();
        cut.Find(".rest-box").TextContent.Should().Contain("Arcane Recovery: levels left: 3")
            .And.NotContain("Level 3 slot");

        Press(cut, "One level 2 slot more for Arcane Recovery");
        cut.WaitForAssertion(() => cut.Find(".rest-box").TextContent.Should().Contain("levels left: 1"));
        cut.Find("button[aria-label='One level 2 slot more for Arcane Recovery']").HasAttribute("disabled")
            .Should().BeTrue();
        Press(cut, "One level 1 slot more for Arcane Recovery");
        cut.WaitForAssertion(() => cut.Find(".rest-box").TextContent.Should().Contain("levels left: 0"));
        Finish(cut);

        cut.WaitForAssertion(() => _source.Finishes.Should().ContainSingle());
        _source.Finishes[0].Slots!["wizard.arcane-recovery"].Should().BeEquivalentTo(
            new Dictionary<int, int> { [1] = 1, [2] = 1 });
    }

    [Fact]
    public async Task A_live_reload_keeps_the_choices_and_drops_what_no_longer_fits()
    {
        Answer(Open(slots: [Arcane], points: [Sorcery]), new SlotsLeft(1, 2, 4));
        var (cut, model) = await RenderAsync();
        Press(cut, "One level 1 slot more for Arcane Recovery");
        Press(cut, "One level 1 slot more for Arcane Recovery");
        Tick(cut, "Sorcerous Restoration: 3 Sorcery Points back");
        Answer(Open(slots: [Arcane], points: [Sorcery]), new SlotsLeft(1, 3, 4));

        await cut.InvokeAsync(() => model.OnLiveAsync(Party));
        cut.Render();
        Finish(cut);

        cut.WaitForAssertion(() => _source.Finishes.Should().ContainSingle());
        _source.Finishes[0].Slots!["wizard.arcane-recovery"][1].Should().Be(1);
        _source.Finishes[0].Points.Should().Equal("s.restoration");
    }

    [Fact]
    public async Task The_extra_die_waits_for_a_rolled_Hit_Die()
    {
        Answer(Open(die: Song));
        var (cut, _) = await RenderAsync();

        var box = cut.Find(".rest-box");
        box.TextContent.Should().Contain("Song of Rest: add a d6").And.Contain("Roll a Hit Die first.");
        box.QuerySelector("input[type=checkbox]")!.HasAttribute("disabled").Should().BeTrue();
    }

    [Fact]
    public async Task The_extra_die_is_sent_once_ticked()
    {
        Answer(Open(die: Song, rolls: new RolledHitDie(10, 4, 6)));
        var (cut, _) = await RenderAsync();
        Tick(cut, "Song of Rest: add a d6");

        Finish(cut);

        cut.WaitForAssertion(() => _source.Finishes.Should().ContainSingle().Which.ExtraDie.Should().BeTrue());
    }

    [Fact]
    public async Task A_choice_that_no_longer_fits_is_said_and_the_rest_stays_open()
    {
        Answer(Open(slots: [Arcane]), new SlotsLeft(1, 2, 4));
        _source.Rested = Task.FromResult(new RestResult(null, RestRefusal.WrongSlots));
        var (cut, _) = await RenderAsync();
        Press(cut, "One level 1 slot more for Arcane Recovery");

        Finish(cut);

        cut.WaitForAssertion(() => cut.Find("[role=alert]").TextContent.Should()
            .Be("That choice no longer fits. Look again."));
        cut.Find(".rest-box").TextContent.Should().Contain("levels left: 2");
        _source.NowReads.Should().Be(2);
    }
}
