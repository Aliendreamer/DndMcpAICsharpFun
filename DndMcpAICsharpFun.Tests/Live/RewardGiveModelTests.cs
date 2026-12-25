using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Encounters.Treasure;

namespace DndMcpAICsharpFun.Tests.Live;

public sealed class RewardGiveModelTests
{
    private const long Aria = 1, Bran = 2;

    // Items by position: 0 a cloak, 1 an open one.
    private static readonly EncounterReward Reward = new(
        RewardKind.Hoard, new Coins(Gold: 101), [new("Quartz", 50, 2)],
        [new("Cloak of Protection", true), new("+1 Weapon", false)], null);

    private static RewardOffer Offer(EncounterReward? reward = null, params RewardHero[] heroes)
    {
        var shown = reward ?? Reward;
        IReadOnlyList<RewardHero> who = heroes.Length > 0 ? heroes : [new(Aria, "Aria"), new(Bran, "Bran")];
        return new(5, 6, "Ambush", shown, who, TreasureRules.Split(shown.Coins, who.Count), DndVersion.Edition2014, []);
    }

    [Fact]
    public void The_coins_are_proposed_split_and_more_than_the_reward_is_refused()
    {
        var model = new RewardGiveModel(Offer());

        using var _ = new AssertionScope();
        model.Kinds.Should().Equal(Coin.Gold);
        (model.CoinsOf(Aria, Coin.Gold), model.CoinsOf(Bran, Coin.Gold)).Should().Be((51, 50));
        model.Problem.Should().BeNull();

        model.SetCoins(Aria, Coin.Gold, 90);
        model.Problem.Should().NotBeNull();
        model.Left(Coin.Gold).Should().Be(-39);

        model.SetCoins(Aria, Coin.Gold, 51);
        model.Problem.Should().BeNull();
        model.Shares().Should().BeEquivalentTo(
            new[]
            {
                new HeroShare(Aria, new Coins(Gold: 51), [], []), new HeroShare(Bran, new Coins(Gold: 50), [], []),
            });
    }

    [Fact]
    public void An_item_goes_to_nobody_until_picked_and_an_open_one_to_nobody_at_all()
    {
        var model = new RewardGiveModel(Offer());

        using var _ = new AssertionScope();
        model.HolderOf(0).Should().BeNull();

        model.Give(1, Aria);
        model.HolderOf(1).Should().BeNull("the exact item has to be picked first");

        model.Give(0, 99);
        model.HolderOf(0).Should().BeNull("that hero is not offered");

        model.Give(0, Bran);
        model.SetSecret(0, true);
        var bran = model.Shares().Single(s => s.HeroId == Bran);
        bran.Items.Should().Equal(0);
        bran.SecretItems.Should().Equal(0);
    }

    [Fact]
    public void What_is_left_without_a_hero_is_named_before_the_give()
    {
        var model = new RewardGiveModel(Offer());
        model.SetCoins(Aria, Coin.Gold, 41);

        using var _ = new AssertionScope();
        model.Confirmation.Should().Contain("10 gp").And.Contain("Cloak of Protection").And.Contain("+1 Weapon");

        model.SetCoins(Aria, Coin.Gold, 0);
        model.SetCoins(Bran, Coin.Gold, 0);
        model.Confirmation.Should().Contain("Nothing is given");

        var all = new RewardGiveModel(Offer(Reward with { Items = [new("Cloak of Protection", true)] }));
        all.Give(0, Aria);
        all.Confirmation.Should().BeNull();
    }

    [Fact]
    public void Typed_coins_stay_over_a_changed_reward_and_too_many_is_said()
    {
        var start = Reward with { Coins = new Coins(Gold: 101, Silver: 10) };
        var model = new RewardGiveModel(Offer(start));
        model.SetCoins(Aria, Coin.Gold, 7);

        model.Update(Offer(start with { Coins = new Coins(Gold: 10, Silver: 30) }));

        using var _ = new AssertionScope();
        (model.CoinsOf(Aria, Coin.Gold), model.CoinsOf(Bran, Coin.Gold)).Should().Be((7, 50), "the DM divided the gold");
        (model.CoinsOf(Aria, Coin.Silver), model.CoinsOf(Bran, Coin.Silver)).Should().Be((15, 15), "untouched coins follow");
        model.Problem.Should().NotBeNull();

        model.Update(Offer(start with { Coins = new Coins(Silver: 30) }));
        model.Kinds.Should().Contain(Coin.Gold, "typed gold the reward no longer holds is shown, not dropped");
        model.Problem.Should().NotBeNull();
    }

    [Fact]
    public void A_chosen_hero_stays_with_the_item_and_equal_items_do_not_swap()
    {
        RewardItem cloak = new("Cloak of Protection", true), potion = new("Potion of Healing", true);
        var model = new RewardGiveModel(Offer(Reward with { Items = [cloak, potion, potion] }));
        model.Give(0, Aria);
        model.Give(1, Aria);
        model.Give(2, Bran);
        model.SetSecret(2, true);

        using var _ = new AssertionScope();
        model.Update(Offer(Reward with { Items = [potion, potion, cloak] }));
        (model.HolderOf(0), model.HolderOf(1), model.HolderOf(2)).Should().Be((Aria, Bran, Aria));
        (model.IsSecret(0), model.IsSecret(1)).Should().Be((false, true));

        model.Update(Offer(Reward with { Items = [potion, potion] }));
        (model.HolderOf(0), model.HolderOf(1)).Should().Be((Aria, Bran), "the cloak is gone");

        // An open line in front is picked as the same item as a later one.
        model.Update(Offer(Reward with { Items = [new("+1 Weapon", false), cloak] }));
        model.Give(1, Bran);
        model.Update(Offer(Reward with { Items = [cloak, cloak] }));
        (model.HolderOf(0), model.HolderOf(1)).Should().Be(((long?)null, Bran));
    }

    [Fact]
    public void A_reload_keeps_what_was_typed_unless_what_it_was_typed_about_is_gone()
    {
        var model = new RewardGiveModel(Offer());
        model.SetCoins(Aria, Coin.Gold, 7);
        model.Give(0, Bran);
        model.SetSecret(0, true);

        using var _ = new AssertionScope();
        model.Update(Offer());
        (model.CoinsOf(Aria, Coin.Gold), model.HolderOf(0), model.IsSecret(0)).Should().Be((7, Bran, true));

        // The exact item of the open line was picked: what is typed stays.
        model.Update(Offer(Reward with { Items = [Reward.Items[0], new("Longsword +1", true)] }));
        (model.CoinsOf(Aria, Coin.Gold), model.HolderOf(0)).Should().Be((7, Bran));

        model.Give(0, Bran);
        model.Update(Offer(null, new RewardHero(Aria, "Aria")));
        (model.CoinsOf(Aria, Coin.Gold), model.HolderOf(0)).Should().Be((7, (long?)null), "Bran is gone");
    }
}