using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Encounters.Treasure;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.Extensions.Logging.Abstractions;

namespace DndMcpAICsharpFun.Tests.Live;

public sealed class RewardEditModelTests
{
    private const DndVersion Old = DndVersion.Edition2014;
    private readonly FakeTreasure _treasure = new();
    private readonly RewardEditModel _model;
    // The panel changes its one list in place.
    private readonly List<EncounterMonster> _lines = [Goblins(2)];

    public RewardEditModelTests() =>
        _model = new(_treasure, FakeTreasure.Catalog(), new CryptoRandomSource(), NullLogger.Instance);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static EncounterMonster Goblins(int count) => new("goblin", "Goblin", count, 0.25, 50);

    private Task ShowAsync() => _model.SetMonstersAsync(Old, _lines, Ct);

    private Task CountAsync(int count)
    {
        _lines[0] = Goblins(count);
        return ShowAsync();
    }

    private static EncounterReward Saved(int gold) =>
        new(RewardKind.Individual, new Coins(Gold: gold), [], [], TreasureRules.Key(Old, [Goblins(2)]));

    [Fact]
    public async Task An_unedited_reward_follows_the_monsters_and_an_edited_one_stays_and_says_so()
    {
        await ShowAsync();
        _model.Reward!.Coins.Gold.Should().Be(10, "a new encounter rolls what each monster carries");

        await CountAsync(3);
        _model.Reward!.Coins.Gold.Should().Be(15);

        _model.SetCoins(Coin.Gold, 40);
        await CountAsync(4);

        using var _ = new AssertionScope();
        _model.Reward!.Coins.Gold.Should().Be(40);
        _model.ForOtherMonsters.Should().BeTrue();

        await _model.RollAsync(Ct);
        _model.Reward!.Coins.Gold.Should().Be(20, "\"Roll again\" replaces an edit");
        _model.ForOtherMonsters.Should().BeFalse();
    }

    [Fact]
    public async Task Another_kind_rolls_again_and_no_reward_stays_none()
    {
        await ShowAsync();
        await _model.SetKindAsync(RewardKind.Hoard, Ct);
        _model.Reward!.Coins.Gold.Should().Be(100);

        await _model.SetKindAsync(RewardKind.None, Ct);
        await CountAsync(5);

        _model.ToSave!.IsEmpty.Should().BeTrue();
        _model.ToSave.Kind.Should().Be(RewardKind.None);
    }

    [Fact]
    public async Task A_saved_reward_is_shown_as_it_is_and_one_without_waits_for_a_press()
    {
        _model.Load(Saved(7), Old, _lines);
        await ShowAsync();
        _model.Reward!.Coins.Gold.Should().Be(7);
        await CountAsync(3);
        _model.Reward!.Coins.Gold.Should().Be(15, "an unedited one follows the monsters from here on");

        _model.Load(null, Old, _lines);
        await CountAsync(4);
        _model.Reward.Should().BeNull();
        await _model.RollAsync(Ct);
        _model.Reward!.Coins.Gold.Should().Be(20);

        _model.SetCoins(Coin.Gold, 99);
        _model.Reset();
        await ShowAsync();
        _model.Reward!.Coins.Gold.Should().Be(20, "Clear and Fill start anew");
    }

    [Fact]
    public async Task A_roll_that_finishes_after_a_newer_change_is_dropped()
    {
        var first = _treasure.Gate = new TaskCompletionSource();
        var slow = ShowAsync();
        _model.Pending.Should().BeTrue();

        _treasure.Gate = null;
        await CountAsync(3);
        first.SetResult();
        await slow;

        _model.Reward!.Coins.Gold.Should().Be(15);
        _model.Pending.Should().BeFalse();

        var second = _treasure.Gate = new TaskCompletionSource();
        var late = CountAsync(4);
        _model.Load(Saved(7), Old, _lines);
        _model.Pending.Should().BeFalse();
        second.SetResult();
        await late;

        _model.Reward!.Coins.Gold.Should().Be(7, "the loaded reward is the newer change");
    }

    [Fact]
    public async Task Missing_tables_are_named_and_leave_nothing_to_save()
    {
        await ShowAsync();

        await _model.SetMonstersAsync(DndVersion.Edition2024, _lines, Ct);

        using var _ = new AssertionScope();
        _model.Problem.Should().Contain("2024");
        _model.ToSave.Should().BeNull();
        _model.Pending.Should().BeFalse();
    }

    [Fact]
    public async Task The_dm_takes_lines_out_and_picks_the_exact_item_of_an_open_one()
    {
        await _model.SetKindAsync(RewardKind.Hoard, Ct);
        await ShowAsync();
        _model.Reward!.Items.Should().Equal(new RewardItem("+1 Weapon", false));

        await _model.OpenPickerAsync(0, Ct);
        _model.Picker!.Shown.Select(i => i.Name).Should().Equal("Longsword +1");
        _model.Picker.Pick("Longsword +1");
        _model.TakePicked();
        _model.RemoveValuable(0);
        _model.SetCoins(Coin.Silver, -3);

        using var _ = new AssertionScope();
        _model.Picker.Should().BeNull();
        _model.Reward!.Items.Should().Equal(new RewardItem("Longsword +1", true));
        _model.Reward.Valuables.Should().BeEmpty();
        _model.Reward.Coins.Silver.Should().Be(0);
        _model.Reward.Edited.Should().BeTrue();

        await _model.OpenPickerAsync(null, Ct);
        _model.Picker!.Pick("Cloak of Protection");
        _model.TakePicked();
        _model.Reward!.Items.Should().HaveCount(2);
        _model.RemoveItem(0);
        _model.Reward!.Items.Should().Equal(new RewardItem("Cloak of Protection", true));
    }
}