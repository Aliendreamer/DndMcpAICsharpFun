using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Live;

using static DndMcpAICsharpFun.Tests.Components.HeroPageData;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>"Give to…" on the hero page.</summary>
public sealed class HeroPageModelHandOverTests
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private static readonly EquipmentLine Arrows = new("Arrow", 20);

    private readonly FakeHeroPageSource _source = new();

    private void Serve(
        long reader, long version = 1, HeroStanding standing = HeroStanding.Active, bool archived = false,
        bool practice = false, bool unreadable = false, params EquipmentLine[] lines)
    {
        var read = practice ? Practice(HeroId, Player) : Read(HeroId, Player, AccessFor(reader, archived), sheet: version);
        var sheet = new CharacterSheet { Unreadable = unreadable, Equipment = [.. lines] };
        read.Hero.LatestSnapshot = read.Hero.LatestSnapshot! with { Sheet = sheet };
        _source.Access = AccessFor(reader, archived);
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(read with { Hero = read.Hero with { Standing = standing } });
    }

    private async Task<HeroPageModel> OpenedAsync(
        long reader, HeroStanding standing = HeroStanding.Active, bool archived = false, bool inFight = false,
        bool practice = false, bool unreadable = false)
    {
        Serve(reader, standing: standing, archived: archived, practice: practice, unreadable: unreadable, lines: Arrows);
        _source.Nows[HeroId] = Task.FromResult<HeroNowRead?>(
            new(new HeroNow(10, 30, 0, [], null, [], [], 0, new HeroFeatures([], [])), inFight, CampaignId));
        var model = new HeroPageModel(_source, new FakeHeroPagePanels(), reader, new ListLogger());
        await model.OpenAsync(HeroId, Ct);
        return model;
    }

    [Fact]
    public async Task Who_may_give_and_when()
    {
        using var scope = new AssertionScope();
        (await OpenedAsync(Player)).CanHandOver.Should().BeTrue("their own active hero");
        (await OpenedAsync(Player, HeroStanding.Former)).CanHandOver.Should().BeFalse();
        (await OpenedAsync(Player, HeroStanding.Dead)).CanHandOver.Should().BeFalse();
        foreach (var dm in new[] { Owner, CoDm })
        {
            (await OpenedAsync(dm)).CanHandOver.Should().BeTrue();
            (await OpenedAsync(dm, HeroStanding.Former)).CanHandOver.Should().BeTrue();
            (await OpenedAsync(dm, HeroStanding.Dead)).CanHandOver.Should().BeTrue();
        }
        (await OpenedAsync(Viewer)).CanHandOver.Should().BeFalse();
        (await OpenedAsync(Player, practice: true)).CanHandOver.Should().BeFalse();
        (await OpenedAsync(Owner, archived: true)).CanHandOver.Should().BeFalse();
        (await OpenedAsync(Owner, inFight: true)).CanHandOver.Should().BeFalse();
        (await OpenedAsync(Owner, unreadable: true)).CanHandOver.Should().BeFalse();

        var editing = await OpenedAsync(Player);
        await editing.SyncEditorAsync(true);
        editing.CanHandOver.Should().BeFalse("the editor is open");

        var old = await OpenedAsync(Player);
        _source.OldSheets[9] = Task.FromResult<HeroSnapshot?>(Sheet(9));
        await old.ViewSnapshotAsync(9);
        old.CanHandOver.Should().BeFalse("an old version is shown");

        _source.Takers = [];
        (await OpenedAsync(Player)).CanHandOver.Should().BeFalse("there is nobody to give to");
    }

    [Fact]
    public async Task The_version_shown_the_line_and_the_number_or_the_coins_are_sent_and_too_many_are_not()
    {
        var model = await OpenedAsync(Player);
        using var scope = new AssertionScope();
        await model.StartHandOverAsync(Arrows);
        model.HandOverForm!.Quantity = "21";
        await model.HandOverAsync();
        _source.HandedItems.Should().BeEmpty("too many are not sent");
        model.HandOverAction.Message.Should().Be(HandOverForm.NotEnoughText, "too many");

        model.HandOverForm!.Quantity = "5";
        await model.HandOverAsync();

        _source.HandedItems.Should().Equal([(HeroId, OtherHeroId, 1L, Arrows, 5)], "a line");
        model.HandOverForm.Should().BeNull("a line was sent");
        model.HandOverDone.Should().Be("5 × Arrow went to Tom.", "a line");
        _source.Calls.Last().Should().Be("hero", "the hero is read again");

        await model.StartHandOverAsync(null);
        model.HandOverForm!.Coin = Coin.Silver;
        model.HandOverForm.Quantity = "7";
        await model.HandOverAsync();

        _source.HandedCoins.Should().Equal([(HeroId, OtherHeroId, Coin.Silver, 7)], "coins go by kind and amount");
        model.HandOverForm.Should().BeNull("coins were sent");
    }

    [Fact]
    public async Task A_refusal_keeps_the_form_and_what_was_typed()
    {
        var model = await OpenedAsync(Player);
        await model.StartHandOverAsync(Arrows);
        model.HandOverForm!.Quantity = "3";
        _source.HandOver = Task.FromResult(HandOverResult.InFight);
        await model.HandOverAsync();

        model.HandOverAction.Message.Should().Be(HeroNowPanelRules.InFightText);
        model.HandOverForm!.Quantity.Should().Be("3");
        model.HandOverForm.TakerId.Should().Be(OtherHeroId);
        model.HandOverDone.Should().BeNull();
    }

    [Fact]
    public async Task Another_hero_opened_while_the_call_runs_shows_nothing_of_the_answer()
    {
        var model = await OpenedAsync(Player);
        await model.StartHandOverAsync(Arrows);
        var answer = new TaskCompletionSource<HandOverResult>();
        _source.HandOver = answer.Task;
        var giving = model.HandOverAsync();

        _source.Reads[OtherHeroId] = Task.FromResult<HeroRead?>(Read(OtherHeroId, Player, AccessFor(Player)));
        await model.OpenAsync(OtherHeroId, Ct);
        answer.SetResult(HandOverResult.InFight);
        await giving;

        model.HandOverForm.Should().BeNull();
        model.HandOverDone.Should().BeNull();
        model.HandOverAction.Message.Should().BeNull();
    }

    [Fact]
    public async Task A_live_reload_keeps_the_form_until_its_line_is_gone()
    {
        var model = await OpenedAsync(Player);
        await model.StartHandOverAsync(Arrows);
        model.HandOverForm!.Quantity = "4";

        Serve(Player, version: 2, lines: new EquipmentLine("Arrow", 12));
        await model.OnLiveAsync(new LiveChange(CampaignPart.Party, HeroId));

        model.HandOverForm!.Quantity.Should().Be("4");
        model.HandOverForm.Line!.Quantity.Should().Be(12);

        Serve(Player, version: 3, lines: new EquipmentLine("Rope"));
        await model.OnLiveAsync(new LiveChange(CampaignPart.Party, HeroId));

        model.HandOverForm.Should().BeNull();
        model.HandOverDone.Should().Be(HandOverForm.GoneText);
    }
}