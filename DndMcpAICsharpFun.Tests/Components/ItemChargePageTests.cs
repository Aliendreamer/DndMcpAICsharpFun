using AwesomeAssertions;
using AwesomeAssertions.Execution;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Live;

using static DndMcpAICsharpFun.Tests.Components.HeroPageData;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>Item charges on the hero page: the counters, the last charge, rests and "Give to…".</summary>
public sealed class ItemChargePageTests : IAsyncDisposable
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private const string Wand = "Wand of Testing";

    private readonly BunitContext _ctx = new();
    private readonly FakeHeroPageSource _source = new();

    public ValueTask DisposeAsync() => _ctx.DisposeAsync();

    private static ItemCounter Copy(int copy, int left, bool secret = false, bool gone = false) =>
        new(Wand, secret, copy, 7, left, gone, false, "1d6+1");

    private void Answer(bool inFight, params ItemCounter[] items) =>
        _source.Nows[HeroId] = Task.FromResult<HeroNowRead?>(new HeroNowRead(
            new HeroNow(21, 44, 0, [], null, [], [], 0, new([], [])) { Items = items }, inFight, CampaignId));

    private async Task<HeroPageModel> OpenAsync(long reader, params EquipmentLine[] lines)
    {
        _source.Access = AccessFor(reader);
        var read = Read(HeroId, Player, AccessFor(reader));
        read.Hero.LatestSnapshot = read.Hero.LatestSnapshot! with
        {
            Sheet = new CharacterSheet { Equipment = [.. lines] },
        };
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(read);
        var model = new HeroPageModel(_source, new FakeHeroPagePanels(), reader, new ListLogger());
        await model.OpenAsync(HeroId, Ct);
        return model;
    }

    [Fact]
    public async Task The_sentence_of_the_last_charge_stays_over_a_live_reload()
    {
        const string sentence = "On a 1, the wand crumbles into ashes and is destroyed.";
        Answer(inFight: false, Copy(1, 1), Copy(2, 7));
        _source.Step = Task.FromResult(new HeroStepResult(
            null, StepRefusal.None, Charge: new ChargeRoll(1, ChargeOutcome.Destroyed, 0, sentence)));
        var model = await OpenAsync(Player);
        var cut = _ctx.Render<HeroNowPanel>(p => p.Add(c => c.Model, model));

        cut.Do(() => cut.Find($"button[aria-label='Spend one charge of {Wand} (copy 1)']").Click());
        Answer(inFight: false, Copy(1, 0, gone: true), Copy(2, 7));
        await cut.InvokeAsync(() => model.OnLiveAsync(new LiveChange(CampaignPart.Party, HeroId)));
        cut.Render();

        using var scope = new AssertionScope();
        cut.Markup.Should().Contain(sentence);
        _source.Steps.Select(s => s.Step).Should().Equal(new HeroStep.SpendCharge(Wand, false, 1) { Left = 1 });
        cut.FindAll($"button[aria-label*='{Wand} (copy 1)']").Should().BeEmpty("a destroyed copy takes nothing");
        cut.FindAll($"button[aria-label*='{Wand} (copy 2)']").Should().NotBeEmpty();
    }

    [Fact]
    public async Task Only_who_may_change_the_hero_has_charge_buttons()
    {
        using var scope = new AssertionScope();
        foreach (var (reader, inFight, buttons) in new[]
                 {
                     (Player, false, true), (Owner, false, true), (CoDm, false, true), (Viewer, false, false),
                     (Player, true, false), (Owner, true, false),
                 })
        {
            Answer(inFight, Copy(1, 3));
            var model = await OpenAsync(reader);
            var cut = _ctx.Render<HeroNowPanel>(p => p.Add(c => c.Model, model));

            cut.Markup.Should().Contain(Wand, $"reader {reader} sees the counter");
            cut.FindAll($"button[aria-label*='charge of {Wand}']").Count
                .Should().Be(buttons ? 2 : 0, $"reader {reader}, in a fight {inFight}");
        }
    }

    [Fact]
    public async Task A_typed_number_of_charges_is_spent_and_more_than_the_copy_has_is_said()
    {
        Answer(inFight: false, Copy(1, 3));
        _source.Step = Task.FromResult(new HeroStepResult(null, StepRefusal.NothingLeft));
        var model = await OpenAsync(Player);

        model.TypeChargeAmount(Copy(1, 3), "5");
        await model.SpendChargeAsync(Copy(1, 3));

        using var scope = new AssertionScope();
        _source.Steps.Select(s => s.Step).Should().Equal(new HeroStep.SpendCharge(Wand, false, 1, 5) { Left = 3 });
        model.NowAction.Message.Should().Be(HeroCounterTexts.NotEnoughText);
        model.ChargeNotice.Should().BeNull();
    }

    [Fact]
    public void The_give_form_asks_which_copy_only_when_they_differ_and_not_all_are_given()
    {
        using var scope = new AssertionScope();
        var two = new EquipmentLine(Wand, 2);
        foreach (var (copies, number, asked, row) in new (ItemCounter[], int, int, string)[]
                 {
                     ([Copy(1, 7), Copy(2, 2)], 1, 2, "they differ"),
                     ([Copy(1, 7), Copy(2, 0, gone: true)], 1, 2, "one is destroyed"),
                     ([Copy(1, 2), Copy(2, 2)], 1, 0, "they are the same"),
                     ([Copy(1, 7), Copy(2, 2)], 2, 0, "all are given"),
                     ([Copy(1, 7), Copy(1, 2, secret: true)], 1, 0, "the other one is secret"),
                     ([Copy(1, 7) with { Uncounted = 1 }], 1, 0, "the one without a counter is full too"),
                     ([Copy(1, 2) with { Uncounted = 1 }], 1, 1, "the one without a counter is full"),
                 })
        {
            new HandOverForm(two, []).CopyChoices(copies, number).Should().HaveCount(asked, row);
        }
    }

    [Fact]
    public async Task The_picked_copy_goes_with_the_item_and_none_is_sent_until_one_is_picked()
    {
        var line = new EquipmentLine(Wand, 3);
        Answer(inFight: false, Copy(1, 7), Copy(2, 2), Copy(3, 7));
        var model = await OpenAsync(Player, line);
        await model.StartHandOverAsync(line);
        var form = model.HandOverForm!;

        using var scope = new AssertionScope();
        await model.HandOverAsync();
        _source.HandedItems.Should().BeEmpty("nobody picked which");
        model.HandOverAction.Message.Should().NotBeNull();

        form.Picked.Add(2);
        await model.HandOverAsync();
        _source.HandedCopies.Should().ContainSingle().Which.Should().Equal([1], "the database counts from 0");
    }

    [Fact]
    public void A_rest_that_only_recharges_lists_the_item_and_names_dice_not_rolled()
    {
        var none = new RestGains(0, 0, [], 0, new Dictionary<int, int>(), 0, [], 0);

        var preview = RestTexts.Gains(none with { Items = [new ItemBack(Wand, false, 1, null, "1d6+1")] });
        var rested = RestTexts.Gains(none with { Items = [new ItemBack(Wand, false, 1, 4, "1d6+1")] });

        using var scope = new AssertionScope();
        preview.Should().ContainSingle().Which.Should().Contain(Wand).And.Contain("1d6+1");
        rested.Should().ContainSingle().Which.Should().Contain(Wand).And.Contain("4").And.NotContain("1d6");
    }
}