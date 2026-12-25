using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;
using DndMcpAICsharpFun.Features.Campaigns.State;

using static DndMcpAICsharpFun.Tests.Components.HeroPageData;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>"Give magic item" on the hero page.</summary>
public sealed class HeroPageModelGiftTests
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private readonly FakeHeroPageSource _source = new();

    private async Task<HeroPageModel> OpenedAsync(
        long reader, HeroStanding standing = HeroStanding.Active, bool archived = false, bool inFight = false)
    {
        var read = Read(HeroId, Player, AccessFor(reader, archived), sheet: 1);
        _source.Access = AccessFor(reader, archived);
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(read with { Hero = read.Hero with { Standing = standing } });
        _source.Nows[HeroId] = Task.FromResult<HeroNowRead?>(
            new(new HeroNow(10, 30, 0, [], null, [], [], 0, new HeroFeatures([], [])), inFight, CampaignId));
        var model = new HeroPageModel(_source, new FakeHeroPagePanels(), reader, new ListLogger());
        await model.OpenAsync(HeroId, Ct);
        return model;
    }

    [Fact]
    public async Task Only_a_dm_gives_and_only_to_an_active_hero_outside_a_fight()
    {
        using var scope = new AssertionScope();
        (await OpenedAsync(Owner)).CanGive.Should().BeTrue();
        (await OpenedAsync(CoDm)).CanGive.Should().BeTrue();
        (await OpenedAsync(Player)).CanGive.Should().BeFalse("not even to their own hero");
        (await OpenedAsync(Viewer)).CanGive.Should().BeFalse();
        (await OpenedAsync(Owner, archived: true)).CanGive.Should().BeFalse();
        (await OpenedAsync(Owner, HeroStanding.Dead)).CanGive.Should().BeFalse();
        (await OpenedAsync(Owner, inFight: true)).CanGive.Should().BeFalse();
    }

    [Fact]
    public async Task A_refused_gift_keeps_the_form_and_says_why_and_a_given_one_closes_it()
    {
        var model = await OpenedAsync(Owner);
        await model.StartGiftAsync();
        await model.GiveAsync();
        _source.Gifts.Should().BeEmpty("no item was picked");

        model.GiftForm!.Pick("Cloak of Protection");
        _source.GiftResult = GiftResult.InFight;
        await model.GiveAsync();
        model.GiveAction.Message.Should().Be(HeroNowPanelRules.InFightText);
        model.GiftForm.Should().NotBeNull();

        _source.GiftResult = GiftResult.Given;
        await model.GiveAsync();
        _source.Gifts.Should().Equal((HeroId, "Cloak of Protection"), (HeroId, "Cloak of Protection"));
        model.GiftForm.Should().BeNull();
        model.GiftDone.Should().Contain("Cloak of Protection");
    }
}