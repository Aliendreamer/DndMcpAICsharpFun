using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Combat;

namespace DndMcpAICsharpFun.Tests.Live;

public sealed class FightEndReviewChangeTests
{
    private static Combatant Player(long id, int hp, int max = 20) =>
        new() { Id = id, Name = "P" + id, IsPlayer = true, HeroId = 100 + id, MaxHp = max, CurrentHp = hp };

    [Fact]
    public void The_hero_marked_dead_follows_the_typed_number()
    {
        var review = new FightEndReview();
        var down = Player(1, 0);
        review.Begin([down]);

        review.WillDie(down).Should().BeTrue();
        review.Set(1, 1);
        review.WillDie(down).Should().BeFalse();
        review.Set(1, 0);
        review.WillDie(down).Should().BeTrue();

        var unset = Player(2, 0, max: 0);
        review.WillDie(unset).Should().BeFalse("its hit points were never set");
    }

    [Fact]
    public void No_condition_is_offered_to_keep_where_nothing_is_saved()
    {
        var review = new FightEndReview();
        var unset = Player(2, 0, max: 0);
        var down = Player(1, 0);
        review.Begin([unset, down]);

        review.OffersConditions(unset).Should().BeFalse("its hit points were never set");
        review.OffersConditions(down).Should().BeTrue();
        review.Set(2, 4);
        review.OffersConditions(unset).Should().BeTrue("the typed hit points are saved, with the conditions");
    }

    [Fact]
    public void A_stable_hero_at_0_stays_alive()
    {
        var review = new FightEndReview();
        var stable = Player(1, 0);
        stable.DeathSuccesses = 3;
        review.Begin([stable]);

        review.WillDie(stable).Should().BeFalse();
        review.StaysAlive(stable).Should().BeTrue();
        review.Set(1, 2);
        review.StaysAlive(stable).Should().BeFalse("an HP above 0 needs no note");
    }

    [Fact]
    public void Conditions_without_a_round_count_are_ticked_and_a_change_keeps_the_dms_ticks()
    {
        static Combatant With(params ConditionTimer[] conditions)
        {
            var hero = Player(1, 9);
            hero.Conditions = [.. conditions];
            return hero;
        }

        var review = new FightEndReview();
        var first = With(new(Condition.Poisoned), new(Condition.Prone, 2));
        review.Begin([first]);
        review.KeptFor([first])[1].Should().Equal(Condition.Poisoned);
        review.SetKept(1, Condition.Poisoned, false);
        review.SetKept(1, Condition.Prone, true);

        var changed = With(new(Condition.Poisoned), new(Condition.Prone, 1), new(Condition.Blinded));
        review.ChangedSinceOpened([changed]).Should().BeTrue("a condition the DM has not seen");
        review.Refresh([changed]);

        review.ChangedSinceOpened([changed]).Should().BeFalse();
        review.KeptFor([changed])[1].Should().BeEquivalentTo([Condition.Prone, Condition.Blinded]);
    }

    [Fact]
    public void A_hero_no_longer_stable_is_a_change_and_one_that_will_die_keeps_nothing()
    {
        var review = new FightEndReview();
        var hero = Player(1, 0);
        hero.DeathSuccesses = 3;
        hero.Conditions = [new(Condition.Prone)];
        review.Begin([hero]);

        var hit = Player(1, 0);
        hit.DeathFailures = 1;
        hit.Conditions = [new(Condition.Prone)];

        review.ChangedSinceOpened([hit]).Should().BeTrue();
        review.Refresh([hit]);
        review.KeptFor([hit])[1].Should().BeEmpty();
    }

    [Fact]
    public void An_unchanged_fight_is_not_a_change()
    {
        var review = new FightEndReview();
        review.Begin([Player(1, 20), Player(2, 9)]);

        review.ChangedSinceOpened([Player(1, 20), Player(2, 9)]).Should().BeFalse();
    }

    [Fact]
    public void A_players_hp_that_differs_is_a_change()
    {
        var review = new FightEndReview();
        review.Begin([Player(1, 20)]);

        review.ChangedSinceOpened([Player(1, 8)]).Should().BeTrue();
    }

    [Fact]
    public void A_player_who_joined_or_left_is_a_change()
    {
        var review = new FightEndReview();
        review.Begin([Player(1, 20), Player(2, 9)]);

        review.ChangedSinceOpened([Player(1, 20), Player(2, 9), Player(3, 5)]).Should().BeTrue();
        review.ChangedSinceOpened([Player(1, 20)]).Should().BeTrue();
    }

    [Fact]
    public void A_monster_changing_is_not_a_change()
    {
        var review = new FightEndReview();
        review.Begin([Player(1, 20)]);
        var goblin = new Combatant { Id = 9, IsPlayer = false, CurrentHp = 3 };

        review.ChangedSinceOpened([Player(1, 20), goblin]).Should().BeFalse();
    }

    [Fact]
    public void Refreshing_keeps_typed_numbers_and_sets_untouched_ones_to_the_new_hp()
    {
        var review = new FightEndReview();
        review.Begin([Player(1, 20), Player(2, 9)]);
        review.Set(2, 4); // the DM typed this one

        var now = new[] { Player(1, 8), Player(2, 6), Player(3, 30) };
        review.Refresh(now);

        review.HpFor(now[0]).Should().Be(8);   // untouched: follows the new HP
        review.HpFor(now[1]).Should().Be(4);   // typed: kept
        review.HpFor(now[2]).Should().Be(30);  // joined: current HP
        review.ChangedSinceOpened(now).Should().BeFalse("the review now starts from what is true");
    }

    [Fact]
    public void Refreshing_forgets_a_player_who_left()
    {
        var review = new FightEndReview();
        review.Begin([Player(1, 20), Player(2, 9)]);
        review.Set(2, 4);

        review.Refresh([Player(1, 20)]);

        review.Approved.Should().NotContainKey(2);
    }

    private static Combatant Monster(int hp) => new() { Id = 9, Name = "Ogre", MaxHp = 59, CurrentHp = hp };

    [Fact]
    public void The_defeated_box_starts_ticked_only_when_the_monsters_are_down()
    {
        var review = new FightEndReview();
        review.Begin([Player(1, 20), Monster(0)]);
        review.Defeated.Should().BeTrue();

        review.Begin([Player(1, 20), Monster(5)]);
        review.Defeated.Should().BeFalse();
    }

    [Fact]
    public void An_untouched_box_that_no_longer_fits_the_monsters_is_stale_and_follows_them()
    {
        var review = new FightEndReview();
        review.Begin([Player(1, 20), Monster(0)]);

        review.DefeatedIsStale([Player(1, 20), Monster(9)]).Should().BeTrue();
        review.Refresh([Player(1, 20), Monster(9)]);

        review.Defeated.Should().BeFalse();
    }

    [Fact]
    public void A_box_the_dm_touched_keeps_their_choice()
    {
        var review = new FightEndReview();
        review.Begin([Player(1, 20), Monster(5)]);
        review.SetDefeated(true);

        review.Refresh([Player(1, 3), Monster(5)]);

        review.Defeated.Should().BeTrue();
        review.DefeatedIsStale([Player(1, 3), Monster(0)]).Should().BeFalse();
    }
}