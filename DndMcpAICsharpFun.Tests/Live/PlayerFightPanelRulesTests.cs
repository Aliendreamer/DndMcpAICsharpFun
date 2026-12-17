using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;

namespace DndMcpAICsharpFun.Tests.Live;

public sealed class PlayerFightPanelRulesTests
{
    private static PlayerFighter Fighter(
        long id = 1, string name = "Mira", bool mine = false, bool current = false, int? initiative = null,
        int? hp = null, int? max = null, int? ac = null, HealthState? state = null,
        IReadOnlyList<ConditionTimer>? conditions = null, bool setInit = false, bool change = false, bool end = false) =>
        new(id, name, mine, true, current, initiative, hp, max, ac, state, conditions ?? [], setInit, change, end);

    private static PlayerFightView View(params PlayerFighter[] fighters) => new("Ambush", 3, false, fighters);

    [Fact]
    public void Initiative_shows_a_dash_when_empty() =>
        PlayerFightPanelRules.InitiativeText(null).Should().Be("–");

    [Fact]
    public void Initiative_shows_the_number() =>
        PlayerFightPanelRules.InitiativeText(15).Should().Be("15");

    [Fact]
    public void Only_the_callers_own_fighter_is_marked_you()
    {
        PlayerFightPanelRules.NameText(Fighter(mine: true)).Should().Be("Mira (you)");
        PlayerFightPanelRules.NameText(Fighter(mine: false)).Should().Be("Mira");
    }

    [Fact]
    public void Numbers_show_as_current_over_max_and_no_state_word()
    {
        var f = Fighter(hp: 24, max: 31);
        PlayerFightPanelRules.StatusText(f).Should().Be("24/31");
        PlayerFightPanelRules.ShowsBar(f).Should().BeTrue();
    }

    [Theory]
    [InlineData(HealthState.Unhurt, "Unhurt")]
    [InlineData(HealthState.Hurt, "Hurt")]
    [InlineData(HealthState.Bloodied, "Bloodied")]
    [InlineData(HealthState.Down, "Down")]
    public void Without_numbers_the_state_word_shows_and_there_is_no_bar(HealthState state, string word)
    {
        var f = Fighter(state: state);
        PlayerFightPanelRules.StatusText(f).Should().Be(word);
        PlayerFightPanelRules.ShowsBar(f).Should().BeFalse();
    }

    [Fact]
    public void A_fighter_with_neither_numbers_nor_state_shows_nothing() =>
        PlayerFightPanelRules.StatusText(Fighter()).Should().BeEmpty();

    [Fact]
    public void A_fighter_without_a_maximum_shows_only_the_current_hp()
    {
        var f = Fighter(hp: 7, max: 0);
        PlayerFightPanelRules.StatusText(f).Should().Be("7 HP");
        PlayerFightPanelRules.ShowsBar(f).Should().BeFalse();
    }

    [Fact]
    public void Armor_class_shows_only_when_given()
    {
        PlayerFightPanelRules.AcText(Fighter(ac: 16)).Should().Be("AC 16");
        PlayerFightPanelRules.AcText(Fighter(ac: null)).Should().BeNull();
    }

    [Theory]
    [InlineData(null, "Prone")]
    [InlineData(1, "Prone (1 round)")]
    [InlineData(2, "Prone (2 rounds)")]
    public void Conditions_show_their_rounds(int? rounds, string text) =>
        PlayerFightPanelRules.ConditionText(new ConditionTimer(Condition.Prone, rounds)).Should().Be(text);

    [Theory]
    [InlineData("5", 5)]
    [InlineData("0", 1)]
    [InlineData("-3", 1)]
    [InlineData("", 1)]
    [InlineData(null, 1)]
    [InlineData("abc", 1)]
    [InlineData("99999999999", 1)]
    public void The_amount_is_at_least_one(string? raw, int expected) =>
        PlayerFightPanelRules.AmountFrom(raw).Should().Be(expected);

    [Fact]
    public void A_hit_is_negative_and_a_heal_positive()
    {
        PlayerFightPanelRules.Delta(hit: true, 4).Should().Be(-4);
        PlayerFightPanelRules.Delta(hit: false, 4).Should().Be(4);
    }

    [Fact]
    public void A_late_end_turn_says_it_is_not_your_turn_and_a_gone_fight_says_nothing()
    {
        PlayerFightPanelRules.RefusalText(FightRefusal.None).Should().BeNull();
        PlayerFightPanelRules.RefusalText(FightRefusal.NoFight).Should().BeNull();
        PlayerFightPanelRules.RefusalText(FightRefusal.NotYourTurn).Should().Be("It isn't your turn any more.");
        PlayerFightPanelRules.RefusalText(FightRefusal.NotAllowed).Should().Be("That didn't work. Try again.");
        PlayerFightPanelRules.RefusalText(FightRefusal.Invalid).Should().Be("That didn't work. Try again.");
    }

    [Theory]
    [InlineData(false, false, false)]
    [InlineData(true, false, true)]
    [InlineData(false, true, true)]
    public void Live_waits_for_a_write_or_a_typed_number(bool busy, bool typing, bool blocked) =>
        PlayerFightPanelRules.LiveBlocked(busy, typing).Should().Be(blocked);

    [Fact]
    public void Typing_in_the_initiative_field_ends_when_that_field_is_gone()
    {
        var typing = new TypingIn(1, PlayerField.Initiative);
        PlayerFightPanelRules.KeepsTyping(typing, null).Should().BeFalse();
        PlayerFightPanelRules.KeepsTyping(typing, View(Fighter(setInit: true))).Should().BeTrue();
        // the amount field of the same fighter is still there, but it is not the field being typed in
        PlayerFightPanelRules.KeepsTyping(typing, View(Fighter(change: true))).Should().BeFalse();
        // another fighter has the field
        PlayerFightPanelRules.KeepsTyping(typing, View(Fighter(id: 2, setInit: true))).Should().BeFalse();
    }

    [Fact]
    public void Typing_in_the_amount_field_ends_when_that_field_is_gone()
    {
        var typing = new TypingIn(1, PlayerField.Amount);
        PlayerFightPanelRules.KeepsTyping(typing, View(Fighter(change: true))).Should().BeTrue();
        PlayerFightPanelRules.KeepsTyping(typing, View(Fighter(setInit: true, end: true))).Should().BeFalse();
        PlayerFightPanelRules.KeepsTyping(typing, View(Fighter(id: 2, change: true))).Should().BeFalse();
        PlayerFightPanelRules.KeepsTyping(typing, null).Should().BeFalse();
    }

    [Fact]
    public void Nothing_typed_stays_nothing_typed() =>
        PlayerFightPanelRules.KeepsTyping(null, View(Fighter(setInit: true, change: true))).Should().BeFalse();

    [Fact]
    public void End_my_turn_sends_the_round_that_was_drawn_with_the_row()
    {
        var drawn = View(Fighter(id: 4, end: true)) with { Round = 3 };
        // the screen moved on to round 4 before the press was handled
        var command = PlayerFightPanelRules.EndTurn(drawn.Fighters[0], drawn.Round);

        command.Should().Be(new EndMyTurn(4, 3));
    }

    [Theory]
    [InlineData("12", 12)]
    [InlineData("-1", -1)]
    public void A_number_in_the_initiative_field_is_set(string raw, int roll) =>
        PlayerFightPanelRules.InitiativeCommand(Fighter(id: 2), raw).Should().Be(new SetInitiative(2, roll));

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(null)]
    public void An_empty_initiative_field_clears_it(string? raw) =>
        PlayerFightPanelRules.InitiativeCommand(Fighter(id: 2), raw).Should().Be(new SetInitiative(2, null));

    [Theory]
    [InlineData("99999999999")]
    [InlineData("abc")]
    [InlineData("1.5e9999")]
    public void Text_that_is_not_a_valid_number_changes_nothing(string raw) =>
        PlayerFightPanelRules.InitiativeCommand(Fighter(id: 2), raw).Should().BeNull();

    [Fact]
    public void A_failed_first_read_shows_the_error_and_not_the_no_fight_line()
    {
        PlayerFightPanelRules.ShowsNoFight(null, null).Should().BeTrue();
        PlayerFightPanelRules.ShowsNoFight(null, FightTrackerRules.ReadFailedText).Should().BeFalse();
        PlayerFightPanelRules.ShowsNoFight(View(Fighter()), null).Should().BeFalse();
    }

    [Fact]
    public void Typed_amounts_of_a_fight_that_ended_or_was_replaced_go_away()
    {
        var amounts = new Dictionary<long, int> { [1] = 5, [2] = 9 };

        PlayerFightPanelRules.ForgetOldFight(amounts, View(Fighter(id: 1)));
        amounts.Should().Equal(new Dictionary<long, int> { [1] = 5 });

        PlayerFightPanelRules.ForgetOldFight(amounts, View(Fighter(id: 7)));
        amounts.Should().BeEmpty();

        amounts[1] = 3;
        PlayerFightPanelRules.ForgetOldFight(amounts, null);
        amounts.Should().BeEmpty();
    }

    [Fact]
    public void The_panel_scrolls_when_the_turn_moves_to_someone_else()
    {
        var before = View(Fighter(id: 1, current: true), Fighter(id: 2));
        var after = View(Fighter(id: 1), Fighter(id: 2, current: true));

        PlayerFightPanelRules.TurnMoved(before, after).Should().BeTrue();
        PlayerFightPanelRules.TurnMoved(after, after).Should().BeFalse();
        PlayerFightPanelRules.TurnMoved(null, after).Should().BeTrue();
        PlayerFightPanelRules.TurnMoved(after, null).Should().BeFalse();
    }

    [Fact]
    public void The_dm_line_names_no_fighter() =>
        PlayerFightPanelRules.DmIsActingText.Should().Be("The DM is acting.");

    [Fact]
    public void The_current_row_is_marked_by_a_word_for_screen_readers_and_a_class_for_the_eye()
    {
        PlayerFightPanelRules.RowClass(Fighter(current: true, state: HealthState.Down)).Should().Be("pf-row current down");
        PlayerFightPanelRules.RowClass(Fighter()).Should().Be("pf-row");
        PlayerFightPanelRules.CurrentWord(Fighter(current: true)).Should().Be("Current turn: ");
        PlayerFightPanelRules.CurrentWord(Fighter()).Should().BeEmpty();
    }
}