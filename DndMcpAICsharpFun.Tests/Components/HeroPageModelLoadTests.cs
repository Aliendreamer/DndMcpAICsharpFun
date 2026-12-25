using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using static DndMcpAICsharpFun.Tests.Components.HeroPageData;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The hero page's carried weight and coins.</summary>
public sealed class HeroPageModelLoadTests
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private readonly FakeHeroPageSource _source = new();
    private readonly FakeHeroPagePanels _panels = new();

    private static readonly WeightBook Weights = new(
        [new ItemWeightRow { Edition = nameof(DndVersion.Edition2014), Name = "Rope", Pounds = 10 }]);

    private static HeroNowRead State(int gold = 0) => new(
        new HeroNow(20, 44, 0, [], null, [], [], 0, new([], [])) { Coins = new Coins(Gold: gold) },
        InFight: false, CampaignId, Weights: Weights);

    private static HeroRead Hero(long id, bool variant)
    {
        var read = Read(id, Owner, AccessFor(Owner) with { UsesEncumbrance = variant }, sheet: id);
        read.Hero.LatestSnapshot = Sheet(id, id) with
        {
            Sheet = new CharacterSheet { Strength = 10, Equipment = [new EquipmentLine("Rope", 2)] },
        };
        return read;
    }

    private async Task<HeroPageModel> OpenedAsync(bool variant = false, int gold = 0)
    {
        _source.Access = AccessFor(Owner) with { UsesEncumbrance = variant };
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Hero(HeroId, variant));
        _source.Nows[HeroId] = Task.FromResult<HeroNowRead?>(State(gold));
        var model = new HeroPageModel(_source, _panels, Owner, new ListLogger());
        await model.OpenAsync(HeroId, Ct);
        return model;
    }

    [Fact]
    public async Task A_typed_quantity_stays_through_a_live_reload_and_the_total_follows_the_edit()
    {
        var model = await OpenedAsync(gold: 50);
        await model.SyncEditorAsync(true);
        var lines = model.Editor.Sheet.Equipment;
        lines[0] = lines[0] with { Quantity = 7 };

        await model.OnLiveAsync(new LiveChange(CampaignPart.Party, HeroId));

        using var scope = new AssertionScope();
        model.Editor.Sheet.Equipment.Should().Equal(new EquipmentLine("Rope", 7));
        model.LoadFor(model.Editor.Sheet)!.Pounds.Should().Be(71, "seven ropes and fifty coins");
        model.LoadFor(model.Hero!.LatestSnapshot!.Sheet)!.Pounds.Should().Be(21);
    }

    [Fact]
    public async Task The_variant_follows_the_campaign_and_an_old_or_unreadable_sheet_is_left_alone()
    {
        var model = await OpenedAsync(variant: true, gold: 5000);
        var sheet = model.Hero!.LatestSnapshot!.Sheet;
        var on = model.LoadFor(sheet)!;
        var old = model.LoadFor(sheet, current: false)!;

        _source.Access = AccessFor(Owner);
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Hero(HeroId, variant: false));
        await model.OnLiveAsync(new LiveChange(null, null));

        using var scope = new AssertionScope();
        on.Band.Should().Be(LoadBand.HeavilyEncumbered);
        (old.Pounds, old.Variant).Should().Be((20m, false), "the coins and the weight's rules are the hero's of now");
        model.LoadFor(sheet)!.Variant.Should().BeFalse();
        model.LoadFor(new CharacterSheet { Strength = 10, Unreadable = true }).Should().BeNull();
    }

    [Fact]
    public async Task Another_player_sees_neither_the_coins_nor_the_total_that_gives_them_away()
    {
        (long HeroOwner, long Reader, bool Archived, bool Sees)[] rows =
        [
            (Player, Player, false, true),
            (Player, Player, true, true),
            (Player, Owner, false, true),
            (Player, CoDm, true, true),
            (Owner, Player, false, false),
            (Player, Viewer, false, true),
        ];

        using var _ = new AssertionScope();
        foreach (var (heroOwner, reader, archived, sees) in rows)
        {
            var access = AccessFor(reader, archived);
            _source.Access = access;
            var read = Read(HeroId, heroOwner, access);
            read.Hero.LatestSnapshot = Hero(HeroId, variant: false).Hero.LatestSnapshot;
            _source.Reads[HeroId] = Task.FromResult<HeroRead?>(read);
            _source.Nows[HeroId] = Task.FromResult<HeroNowRead?>(State(gold: 50));
            var model = new HeroPageModel(_source, _panels, reader, new ListLogger());
            await model.OpenAsync(HeroId, Ct);

            var sheet = model.Hero!.LatestSnapshot!.Sheet;
            (model.CanSeeCoins, model.CarriedShown(sheet) is not null).Should().Be((sees, sees), $"hero of {heroOwner}, read by {reader}");
            model.LoadFor(sheet)!.Pounds.Should().Be(21, "the speed still counts the coins for everyone");
        }
    }

    [Fact]
    public async Task Coins_are_refused_with_the_reason_and_the_typed_amount_stays()
    {
        var model = await OpenedAsync(gold: 3);

        model.CoinKind = Coin.Gold;
        model.CoinAmount = "1000001";
        await model.TakeCoinsAsync();
        var outOfRange = model.NowAction.Message;
        model.CoinAmount = "0";
        await model.AddCoinsAsync();
        var zero = model.NowAction.Message;
        _source.Steps.Should().BeEmpty();

        _source.Step = Task.FromResult(new HeroStepResult(null, StepRefusal.NotEnough));
        model.CoinAmount = "5";
        await model.TakeCoinsAsync();

        using var scope = new AssertionScope();
        outOfRange.Should().Be(HeroNowPanelRules.InvalidCoinAmountText);
        zero.Should().Be(HeroNowPanelRules.InvalidCoinAmountText);
        model.NowAction.Message.Should().Be(HeroNowPanelRules.NotEnoughCoinsText);
        model.CoinAmount.Should().Be("5");
        _source.Steps.Select(s => s.Step).Should().Equal(new HeroStep.TakeCoins(Coin.Gold, 5));

        _source.Step = Task.FromResult(new HeroStepResult(null, StepRefusal.None));
        await model.AddCoinsAsync();
        model.CoinAmount.Should().BeEmpty();
        _source.Steps[^1].Step.Should().Be(new HeroStep.AddCoins(Coin.Gold, 5));
    }

    [Fact]
    public async Task A_state_that_answers_after_another_hero_was_opened_is_dropped()
    {
        _source.Access = AccessFor(Owner);
        var slow = new TaskCompletionSource<HeroNowRead?>();
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Hero(HeroId, false));
        _source.Reads[OtherHeroId] = Task.FromResult<HeroRead?>(Hero(OtherHeroId, false));
        _source.Nows[HeroId] = slow.Task;
        _source.Nows[OtherHeroId] = Task.FromResult<HeroNowRead?>(State(gold: 100));
        var model = new HeroPageModel(_source, _panels, Owner, new ListLogger());

        var first = model.OpenAsync(HeroId, Ct);
        await model.OpenAsync(OtherHeroId, Ct);
        slow.SetResult(State(gold: 5000));
        await first;

        model.LoadFor(model.Hero!.LatestSnapshot!.Sheet)!.Pounds.Should().Be(22);
    }
}