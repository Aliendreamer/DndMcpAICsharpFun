using AwesomeAssertions;
using AwesomeAssertions.Execution;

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
    public void A_name_is_struck_for_a_hero_at_three_failures_and_for_anyone_else_when_down()
    {
        using var scope = new AssertionScope();
        PlayerFightPanelRules.StrikesName(Fighter(state: HealthState.Down)).Should().BeTrue("a monster");
        PlayerFightPanelRules.StrikesName(Fighter(hp: 0, max: 20) with { DeathFailures = 2 }).Should().BeFalse("dying");
        PlayerFightPanelRules.StrikesName(Fighter(hp: 0, max: 20) with { DeathFailures = 3 }).Should().BeTrue("dead");
    }

    [Fact]
    public void The_status_is_numbers_or_a_state_word_and_the_bar_needs_both_numbers()
    {
        (PlayerFighter Fighter, string Text, bool Bar)[] rows =
        [
            (Fighter(hp: 24, max: 31), "24/31", true),
            (Fighter(state: HealthState.Unhurt), "Unhurt", false),
            (Fighter(state: HealthState.Hurt), "Hurt", false),
            (Fighter(state: HealthState.Bloodied), "Bloodied", false),
            (Fighter(state: HealthState.Down), "Down", false),
            (Fighter(), "", false),
            (Fighter(hp: 7, max: 0), "7 HP", false),
        ];

        using var _ = new AssertionScope();
        foreach (var (fighter, text, bar) in rows)
        {
            PlayerFightPanelRules.StatusText(fighter).Should().Be(text, $"that is {fighter}");
            PlayerFightPanelRules.ShowsBar(fighter).Should().Be(bar, $"that is {fighter}");
        }
    }

    [Fact]
    public void The_amount_is_at_least_one()
    {
        (string? Raw, int Expected)[] rows =
        [
            ("5", 5), ("0", 1), ("-3", 1), ("", 1), (null, 1), ("abc", 1), ("99999999999", 1),
        ];

        using var _ = new AssertionScope();
        foreach (var (raw, expected) in rows)
            PlayerFightPanelRules.AmountFrom(raw).Should().Be(expected, $"typed {raw ?? "null"}");
    }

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
    public void End_my_turn_sends_the_round_that_was_drawn_with_the_row()
    {
        var drawn = View(Fighter(id: 4, end: true)) with { Round = 3 };
        // the screen moved on to round 4 before the press was handled
        var command = PlayerFightPanelRules.EndTurn(drawn.Fighters[0], drawn.Round);

        command.Should().Be(new EndMyTurn(4, 3));
    }

    [Fact]
    public void The_initiative_field_sets_clears_or_changes_nothing()
    {
        PlayerFightPanelRules.InitiativeCommand(Fighter(id: 2), "12").Should().Be(new SetInitiative(2, 12));
        PlayerFightPanelRules.InitiativeCommand(Fighter(id: 2), "-1").Should().Be(new SetInitiative(2, -1));
        PlayerFightPanelRules.InitiativeCommand(Fighter(id: 2), "  ").Should().Be(new SetInitiative(2, null));
        PlayerFightPanelRules.InitiativeCommand(Fighter(id: 2), "99999999999").Should().BeNull();
    }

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
}
