using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;

namespace DndMcpAICsharpFun.Tests.Combat.Live;

/// <summary>The fight rules without actors: the DM does what the tracker does, a Player only on their own hero.</summary>
public sealed class FightRulesTests
{
    private const long MiraUser = 7;
    private const long OtherUser = 8;
    private static readonly FightCaller Dm = new(1, CampaignRole.Owner);
    private static readonly FightCaller CoDm = new(2, CampaignRole.CoDm);
    private static readonly FightCaller Mira = new(MiraUser, CampaignRole.Player);

    private static Fighter F(long id, int? roll = null, int mod = 0, bool player = false, int added = 0, int max = 0, int hp = 0,
        long? heroId = null, long? owner = null, params ConditionTimer[] conditions) =>
        new(id, heroId, owner, $"F{id}", null, false, player, roll, mod, max, hp, null, conditions, added);

    private static FightState S(params Fighter[] fighters) => S(1, null, false, fighters);

    private static FightState S(int round, long? current, bool passed, params Fighter[] fighters) =>
        new(10, 20, "Ambush", DndVersion.Edition2024, round, current, passed, false, fighters, new HashSet<long>());

    private static FightState Run(FightState state, FightCaller caller, FightCommand command)
    {
        var (refusal, change) = FightRules.Decide(state, caller, command);
        refusal.Should().Be(FightRefusal.None);
        change.Should().NotBeNull();
        return FightRules.Apply(state, change!);
    }

    private static Fighter Of(FightState s, long id) => s.Fighters.Single(f => f.Id == id);

    private static void Refused(FightState state, FightCaller caller, FightCommand command, FightRefusal expected)
    {
        var (refusal, change) = FightRules.Decide(state, caller, command);
        refusal.Should().Be(expected);
        change.Should().BeNull();
    }

    // ---- taking a hit or heal back ----

    private static FightState Concentrating(int hp, params ConditionTimer[] conditions) =>
        S(F(1, max: 30, hp: hp, conditions: conditions) with { Concentration = "Bless" });

    [Fact]
    public void Undo_gives_back_the_hit_points_before_the_hit()
    {
        var s = Run(S(F(1, max: 30, hp: 22)), Dm, new UndoHp(new HpStep(1, 29, 22, null)));

        Of(s, 1).CurrentHp.Should().Be(29);
    }

    [Fact]
    public void Undoing_a_heal_from_zero_ends_concentration()
    {
        var s = Run(S(F(1, max: 30, hp: 5) with { Concentration = "Bless" }), Dm, new UndoHp(new HpStep(1, 0, 5, null)));

        Of(s, 1).CurrentHp.Should().Be(0);
        Of(s, 1).Concentration.Should().BeNull();
    }

    [Fact]
    public void Undo_gives_back_a_concentration_the_hit_ended()
    {
        var hit = Run(Concentrating(10), Dm, new AdjustHp(1, -10));
        Of(hit, 1).Concentration.Should().BeNull();

        var s = Run(hit, CoDm, new UndoHp(new HpStep(1, 10, 0, "Bless")));

        Of(s, 1).CurrentHp.Should().Be(10);
        Of(s, 1).Concentration.Should().Be("Bless");
    }

    [Fact]
    public void Undo_leaves_a_concentration_the_dm_ended_after_a_hit_that_did_not()
    {
        var s = Run(S(F(1, max: 30, hp: 5)), Dm, new UndoHp(new HpStep(1, 10, 5, "Bless")));

        Of(s, 1).CurrentHp.Should().Be(10);
        Of(s, 1).Concentration.Should().BeNull();
    }

    [Fact]
    public void Undo_keeps_a_newer_concentration_and_gives_none_to_a_fighter_who_cannot_hold_one()
    {
        var newer = S(F(1, max: 30, hp: 0) with { Concentration = "Haste" });
        Of(Run(newer, Dm, new UndoHp(new HpStep(1, 10, 0, "Bless"))), 1).Concentration.Should().Be("Haste");

        var stunned = S(F(1, max: 30, hp: 0, conditions: new ConditionTimer(Condition.Stunned, null)));
        Of(Run(stunned, Dm, new UndoHp(new HpStep(1, 10, 0, "Bless"))), 1).Concentration.Should().BeNull();
    }

    [Fact]
    public void Undo_is_refused_when_the_hit_points_changed_since()
    {
        var s = Run(S(F(1, max: 30, hp: 30)), Dm, new AdjustHp(1, -7));
        s = Run(s, CoDm, new AdjustHp(1, -2));

        Refused(s, Dm, new UndoHp(new HpStep(1, 30, 23, null)), FightRefusal.HpChanged);
    }

    [Fact]
    public void Undo_never_passes_a_maximum_lowered_since()
    {
        var s = Run(S(F(1, max: 20, hp: 15)), Dm, new UndoHp(new HpStep(1, 30, 15, null)));

        Of(s, 1).CurrentHp.Should().Be(20);
    }

    [Fact]
    public void Undo_is_the_dms_and_needs_the_fighter()
    {
        var s = S(F(1, max: 30, hp: 22, player: true, heroId: 5, owner: MiraUser));

        Refused(s, Mira, new UndoHp(new HpStep(1, 29, 22, null)), FightRefusal.NotAllowed);
        Refused(s, Dm, new UndoHp(new HpStep(9, 29, 22, null)), FightRefusal.Invalid);
    }

    // ---- HP (ported from the repository's hp tests) ----

    [Fact]
    public void Hits_and_heals_add_to_the_hp_the_fight_holds_now()
    {
        var s = S(F(1, max: 30, hp: 30));
        s = Run(s, Dm, new AdjustHp(1, -5));
        s = Run(s, CoDm, new AdjustHp(1, -3));
        Of(s, 1).CurrentHp.Should().Be(22);
    }

    [Fact]
    public void Hp_stays_between_zero_and_the_maximum()
    {
        var s = S(F(1, max: 24, hp: 10));
        s = Run(s, Dm, new AdjustHp(1, -999));
        Of(s, 1).CurrentHp.Should().Be(0);
        s = Run(s, Dm, new AdjustHp(1, 4));
        Of(s, 1).CurrentHp.Should().Be(4);
        s = Run(s, Dm, new AdjustHp(1, 20));
        Of(s, 1).CurrentHp.Should().Be(24);
    }

    [Fact]
    public void Hp_without_a_maximum_only_stops_at_zero()
    {
        var s = S(F(1, max: 0, hp: 5));
        s = Run(s, Dm, new AdjustHp(1, 100));
        Of(s, 1).CurrentHp.Should().Be(105);
        s = Run(s, Dm, new AdjustHp(1, -500));
        Of(s, 1).CurrentHp.Should().Be(0);
    }

    [Fact]
    public void Huge_amounts_clamp()
    {
        var s = S(F(1, max: 30, hp: 10), F(2, max: 0, hp: 10));
        Of(Run(s, Dm, new AdjustHp(1, int.MinValue)), 1).CurrentHp.Should().Be(0);
        Of(Run(s, Dm, new AdjustHp(1, int.MaxValue)), 1).CurrentHp.Should().Be(30);
        Of(Run(s, Dm, new AdjustHp(2, int.MaxValue)), 2).CurrentHp.Should().Be(int.MaxValue);
        Of(Run(s, Dm, new AdjustHp(2, int.MinValue)), 2).CurrentHp.Should().Be(0);
    }

    [Fact]
    public void Max_hp_on_a_freshly_drafted_fighter_sets_current_to_full()
    {
        var s = Run(S(F(1, max: 0, hp: 0)), Dm, new SetMaxHp(1, 30));
        Of(s, 1).MaxHp.Should().Be(30);
        Of(s, 1).CurrentHp.Should().Be(30);
    }

    [Fact]
    public void Max_hp_lower_than_current_clamps_current_and_a_negative_max_is_zero()
    {
        var s = Run(S(F(1, max: 30, hp: 25)), Dm, new SetMaxHp(1, 10));
        Of(s, 1).CurrentHp.Should().Be(10);
        s = Run(s, Dm, new SetMaxHp(1, -4));
        Of(s, 1).MaxHp.Should().Be(0);
        Of(s, 1).CurrentHp.Should().Be(0);
    }

    // ---- initiative and conditions (ported from the field-write tests) ----

    [Fact]
    public void Clearing_the_initiative_writes_no_roll()
    {
        var s = Run(S(F(1, roll: 15)), Dm, new SetInitiative(1, null));
        Of(s, 1).InitiativeRoll.Should().BeNull();
    }

    [Fact]
    public void Setting_initiative_changes_only_the_roll()
    {
        var s = Run(S(F(1, max: 20, hp: 7, conditions: new ConditionTimer(Condition.Prone))), Dm, new SetInitiative(1, 12));
        Of(s, 1).InitiativeRoll.Should().Be(12);
        Of(s, 1).CurrentHp.Should().Be(7);
        Of(s, 1).Conditions.Should().ContainSingle(t => t.Condition == Condition.Prone);
    }

    [Fact]
    public void Toggling_a_condition_puts_it_on_and_takes_it_off()
    {
        var s = Run(S(F(1)), Dm, new ToggleCondition(1, Condition.Poisoned));
        Of(s, 1).Conditions.Should().Equal(new ConditionTimer(Condition.Poisoned, null));
        s = Run(s, Dm, new ToggleCondition(1, Condition.Poisoned));
        Of(s, 1).Conditions.Should().BeEmpty();
    }

    [Fact]
    public void Setting_the_rounds_of_a_condition_changes_only_that_condition()
    {
        var s = S(F(1, conditions: [new ConditionTimer(Condition.Prone), new ConditionTimer(Condition.Poisoned)]));
        s = Run(s, Dm, new SetConditionRounds(1, Condition.Poisoned, 3));
        Of(s, 1).Conditions.Should().Equal(new ConditionTimer(Condition.Prone, null), new ConditionTimer(Condition.Poisoned, 3));
    }

    [Fact]
    public void Rounds_of_a_condition_that_is_gone_are_not_brought_back()
    {
        var (refusal, change) = FightRules.Decide(S(F(1)), Dm, new SetConditionRounds(1, Condition.Poisoned, 3));
        refusal.Should().Be(FightRefusal.None);
        change.Should().BeNull();
    }

    // ---- turn (ported from the combatant tests) ----

    [Fact]
    public void Next_turn_moves_to_next_in_order_and_wraps_incrementing_round()
    {
        var s = S(F(1, roll: 20), F(2, roll: 10));
        FightRules.CurrentId(s).Should().Be(1); // before the first pass: the top of the order

        s = Run(s, Dm, new NextTurn());
        s.CurrentTurnId.Should().Be(2);
        s.Round.Should().Be(1);
        s.FirstTurnPassed.Should().BeTrue();

        s = Run(s, Dm, new NextTurn());
        s.CurrentTurnId.Should().Be(1);
        s.Round.Should().Be(2);
    }

    [Fact]
    public void Next_turn_skips_monsters_at_zero_hp()
    {
        var s = S(1, 1, true, F(1, roll: 20, max: 10, hp: 10), F(2, roll: 15, max: 7, hp: 0), F(3, roll: 10, max: 7, hp: 0), F(4, roll: 5, max: 7, hp: 7));
        s = Run(s, Dm, new NextTurn());
        s.CurrentTurnId.Should().Be(4);
        s.Round.Should().Be(1);
    }

    [Fact]
    public void Next_turn_stops_at_a_player_at_zero_hp_who_rolls_death_saves()
    {
        var s = Run(S(1, 1, true, F(1, roll: 20, max: 10, hp: 10), F(2, roll: 15, player: true, max: 20, hp: 0)), Dm, new NextTurn());
        s.CurrentTurnId.Should().Be(2);
    }

    [Fact]
    public void Next_turn_stops_at_a_monster_whose_hp_was_never_set()
    {
        var s = Run(S(1, 1, true, F(1, roll: 20, max: 10, hp: 10), F(2, roll: 15, max: 0, hp: 0)), Dm, new NextTurn());
        s.CurrentTurnId.Should().Be(2);
    }

    [Fact]
    public void Skipping_dead_monsters_past_the_end_starts_one_new_round_and_ticks_conditions_once()
    {
        var s = S(1, 2, true, F(1, roll: 20, max: 7, hp: 0), F(2, roll: 15, max: 10, hp: 10, conditions: new ConditionTimer(Condition.Poisoned, 3)),
            F(3, roll: 10, max: 7, hp: 0));
        s = Run(s, Dm, new NextTurn());
        s.CurrentTurnId.Should().Be(2); // the only one standing goes again
        s.Round.Should().Be(2);
        Of(s, 2).Conditions.Should().Equal(new ConditionTimer(Condition.Poisoned, 2));
    }

    [Fact]
    public void Next_turn_still_moves_one_step_when_every_monster_is_dead()
    {
        var s = Run(S(1, 1, true, F(1, roll: 20, max: 7, hp: 0), F(2, roll: 15, max: 7, hp: 0)), Dm, new NextTurn());
        s.CurrentTurnId.Should().Be(2);
        s.Round.Should().Be(1);
    }

    [Fact]
    public void A_player_ending_their_turn_skips_dead_monsters_too()
    {
        var s = S(1, 1, true, F(1, roll: 20, player: true, max: 20, hp: 20, heroId: 3, owner: MiraUser), F(2, roll: 15, max: 7, hp: 0), F(3, roll: 10, max: 7, hp: 7));
        Run(s, Mira, new EndMyTurn(1, 1)).CurrentTurnId.Should().Be(3);
    }

    [Fact]
    public void Removing_the_current_fighter_passes_the_turn_over_dead_monsters()
    {
        var s = Run(S(1, 1, true, F(1, roll: 20), F(2, roll: 15, max: 7, hp: 0), F(3, roll: 10, max: 7, hp: 7)), Dm, new RemoveFighter(1));
        s.CurrentTurnId.Should().Be(3);
        s.Round.Should().Be(1);
    }

    [Fact]
    public void Next_turn_with_nobody_in_the_fight_changes_nothing() =>
        Refused(S(), Dm, new NextTurn(), FightRefusal.None);

    [Fact]
    public void A_tracked_fighter_that_is_gone_re_anchors_to_the_top_without_a_new_round()
    {
        var s = Run(S(2, 99, true, F(1, roll: 20), F(2, roll: 10)), Dm, new NextTurn());
        s.CurrentTurnId.Should().Be(1);
        s.Round.Should().Be(2);
    }

    [Fact]
    public void Removing_a_fighter_before_the_current_one_does_not_drift_the_turn()
    {
        var s = S(1, 2, true, F(1, roll: 20), F(2, roll: 15), F(3, roll: 10));
        s = Run(s, Dm, new RemoveFighter(1));
        s.CurrentTurnId.Should().Be(2);
        s = Run(s, Dm, new NextTurn());
        s.CurrentTurnId.Should().Be(3);
    }

    [Fact]
    public void Removing_a_fighter_deletes_only_that_one_and_remembers_it()
    {
        var s = Run(S(F(1, roll: 20), F(2, roll: 10)), Dm, new RemoveFighter(1));
        s.Fighters.Select(f => f.Id).Should().Equal(2);
        s.RemovedIds.Should().BeEquivalentTo(new long[] { 1 });
    }

    [Fact]
    public void A_removed_fighter_does_not_come_back_through_a_later_set()
    {
        var gone = F(1, roll: 20);
        var s = Run(S(gone, F(2, roll: 10)), Dm, new RemoveFighter(1));
        s = FightRules.Apply(s, new FightChanged([gone], null, null, null));
        s.Fighters.Select(f => f.Id).Should().Equal(2);
    }

    [Fact]
    public void Removing_the_current_fighter_moves_the_turn_to_the_next_in_order()
    {
        var s = Run(S(1, 2, true, F(1, roll: 20), F(2, roll: 15), F(3, roll: 10)), Dm, new RemoveFighter(2));
        s.CurrentTurnId.Should().Be(3);
        s.Round.Should().Be(1);
    }

    [Fact]
    public void Removing_the_current_last_fighter_wraps_to_the_first_without_a_new_round()
    {
        var s = Run(S(3, 3, true, F(1, roll: 20), F(2, roll: 10), F(3, roll: 5)), Dm, new RemoveFighter(3));
        s.CurrentTurnId.Should().Be(1);
        s.Round.Should().Be(3);
    }

    [Fact]
    public void Removing_the_only_fighter_clears_the_current_turn()
    {
        var s = Run(S(1, 1, true, F(1, roll: 20)), Dm, new RemoveFighter(1));
        s.CurrentTurnId.Should().BeNull();
        s.Fighters.Should().BeEmpty();
    }

    [Fact]
    public void Removing_a_non_current_fighter_leaves_the_turn_untouched()
    {
        var s = Run(S(1, 1, true, F(1, roll: 20), F(2, roll: 10)), Dm, new RemoveFighter(2));
        s.CurrentTurnId.Should().Be(1);
    }

    [Fact]
    public void Round_rollover_ticks_and_expires_timed_conditions_for_everyone()
    {
        var s = S(
            F(1, roll: 20, conditions: [new ConditionTimer(Condition.Paralyzed, 2), new ConditionTimer(Condition.Prone, null)]),
            F(2, roll: 10, conditions: new ConditionTimer(Condition.Poisoned, 1)));

        s = Run(s, Dm, new NextTurn()); // within the round: no tick
        Of(s, 1).Conditions.Should().Contain(t => t.Condition == Condition.Paralyzed && t.RoundsRemaining == 2);

        s = Run(s, Dm, new NextTurn()); // wraps: tick
        s.Round.Should().Be(2);
        Of(s, 1).Conditions.Should().Equal(new ConditionTimer(Condition.Paralyzed, 1), new ConditionTimer(Condition.Prone, null));
        Of(s, 2).Conditions.Should().BeEmpty();
    }

    // ---- order (ported) ----

    [Fact]
    public void Move_swaps_two_tied_fighters()
    {
        var s = S(F(1, roll: 15, added: 0), F(2, roll: 15, added: 1));
        s = Run(s, Dm, new MoveFighter(2, Up: true));
        CombatantOrder.Sort(s.Fighters).Select(f => f.Id).Should().Equal(2, 1);
    }

    [Fact]
    public void Move_still_works_after_a_remove_then_add_leaves_a_gap_in_the_added_order()
    {
        var s = S(F(1, roll: 15, added: 0), F(2, roll: 15, added: 1));
        s = Run(s, Dm, new RemoveFighter(1));
        s = FightRules.Apply(s, new FightChanged([F(3, roll: 15, added: 2)], null, null, null));
        s = Run(s, Dm, new MoveFighter(3, Up: true));
        CombatantOrder.Sort(s.Fighters).Select(f => f.Id).Should().Equal(3, 2);
    }

    [Fact]
    public void Move_against_a_non_tied_neighbour_and_at_the_edge_changes_nothing()
    {
        var s = S(F(1, roll: 20), F(2, roll: 10));
        Refused(s, Dm, new MoveFighter(2, Up: true), FightRefusal.None);
        Refused(s, Dm, new MoveFighter(1, Up: true), FightRefusal.None);
        Refused(s, Dm, new MoveFighter(2, Up: false), FightRefusal.None);
    }

    [Fact]
    public void Reordering_does_not_change_the_current_turn()
    {
        var s = S(1, 1, true, F(1, roll: 15, added: 0), F(2, roll: 15, added: 1));
        s = Run(s, Dm, new MoveFighter(1, Up: false));
        s.CurrentTurnId.Should().Be(1);
    }

    [Fact]
    public void The_fighter_order_breaks_ties_like_the_combatant_order()
    {
        var order = CombatantOrder.Sort([
            F(1, roll: 15, mod: 2, added: 2), F(2, roll: 15, mod: 2, player: true, added: 3),
            F(3, roll: 15, mod: 4, added: 4), F(4, roll: null), F(5, roll: 15, mod: 2, added: 1)]);
        order.Select(f => f.Id).Should().Equal(3, 2, 5, 1, 4);
    }

    // ---- who may do what ----

    [Theory]
    [InlineData(null)]
    [InlineData(CampaignRole.Viewer)]
    public void Viewer_and_no_role_change_nothing(CampaignRole? role)
    {
        var caller = new FightCaller(MiraUser, role);
        var s = S(1, 1, false, F(1, heroId: 5, owner: MiraUser, max: 20, hp: 20));
        foreach (var command in AllCommands(1))
            Refused(s, caller, command, FightRefusal.NotAllowed);
    }

    [Fact]
    public void Player_changes_only_their_own_heros_fighter()
    {
        var s = S(1, 1, false,
            F(1, heroId: 5, owner: MiraUser, player: true, max: 20, hp: 20),
            F(2, max: 20, hp: 20),                                     // monster
            F(3, heroId: 6, owner: OtherUser, player: true, max: 20, hp: 20), // someone else's hero
            F(4, player: true, max: 20, hp: 20));                      // player-style, no hero

        Of(Run(s, Mira, new AdjustHp(1, -4)), 1).CurrentHp.Should().Be(16);
        foreach (var id in new long[] { 2, 3, 4 })
        {
            Refused(s, Mira, new AdjustHp(id, -4), FightRefusal.NotAllowed);
            Refused(s, Mira, new SetInitiative(id, 9), FightRefusal.NotAllowed);
            Refused(s, Mira, new EndMyTurn(id, 1), FightRefusal.NotAllowed);
        }
    }

    [Fact]
    public void A_hero_less_fighter_is_never_owned()
    {
        // Even if an owner id were set by mistake, no hero link means no player control.
        var s = S(F(1, heroId: null, owner: MiraUser, player: true, max: 20, hp: 20));
        Refused(s, Mira, new AdjustHp(1, -1), FightRefusal.NotAllowed);
    }

    [Fact]
    public void An_unknown_fighter_is_not_allowed_for_a_player_and_invalid_for_the_dm()
    {
        var s = S(F(1));
        Refused(s, Mira, new AdjustHp(99, -1), FightRefusal.NotAllowed);
        Refused(s, Mira, new SetInitiative(99, 1), FightRefusal.NotAllowed);
        Refused(s, Dm, new AdjustHp(99, -1), FightRefusal.Invalid);
        Refused(s, Dm, new SetInitiative(99, 1), FightRefusal.Invalid);
        Refused(s, Dm, new RemoveFighter(99), FightRefusal.Invalid);
    }

    [Fact]
    public void Player_may_send_only_initiative_hp_and_end_turn()
    {
        var s = S(1, 1, false, F(1, heroId: 5, owner: MiraUser, player: true, max: 20, hp: 20));
        var allowed = new FightCommand[] { new SetInitiative(1, 5), new AdjustHp(1, -1), new GainTempHp(1, 5), new EndMyTurn(1, 1) };
        foreach (var command in AllCommands(1).Where(c => !allowed.Any(a => a.GetType() == c.GetType())))
            Refused(s, Mira, command, FightRefusal.NotAllowed);
        foreach (var command in allowed)
            FightRules.Decide(s, Mira, command).Refusal.Should().Be(FightRefusal.None);
    }

    [Fact]
    public void The_dm_may_send_everything_except_end_my_turn()
    {
        var s = S(1, 1, false, F(1, heroId: 5, owner: MiraUser, max: 20, hp: 20));
        Refused(s, Dm, new EndMyTurn(1, 1), FightRefusal.NotAllowed);
        Refused(s, CoDm, new EndMyTurn(1, 1), FightRefusal.NotAllowed);
        foreach (var command in AllCommands(1).Where(c => c is not EndMyTurn))
            FightRules.Decide(s, CoDm, command).Refusal.Should().Be(FightRefusal.None);
    }

    [Fact]
    public void Player_sets_initiative_while_empty_or_before_the_first_pass()
    {
        static Fighter Hero(int? roll) => F(1, roll: roll, heroId: 5, owner: MiraUser, player: true);

        // Empty: allowed even after the first pass.
        Of(Run(S(2, 1, true, Hero(null)), Mira, new SetInitiative(1, 14)), 1).InitiativeRoll.Should().Be(14);
        // Set, but the first turn is not passed: allowed.
        Of(Run(S(1, null, false, Hero(10)), Mira, new SetInitiative(1, 14)), 1).InitiativeRoll.Should().Be(14);
        // Set and the first turn passed: the DM changes it.
        Refused(S(1, 1, true, Hero(10)), Mira, new SetInitiative(1, 14), FightRefusal.NotAllowed);
        Of(Run(S(1, 1, true, Hero(10)), Dm, new SetInitiative(1, 14)), 1).InitiativeRoll.Should().Be(14);
    }

    [Fact]
    public void End_my_turn_passes_the_turn_exactly_like_next_turn()
    {
        var s = S(1, 1, true, F(1, roll: 20, heroId: 5, owner: MiraUser, player: true), F(2, roll: 10));
        var viaPlayer = Run(s, Mira, new EndMyTurn(1, 1));
        var viaDm = Run(s, Dm, new NextTurn());
        viaPlayer.CurrentTurnId.Should().Be(viaDm.CurrentTurnId).And.Be(2);
        viaPlayer.Round.Should().Be(viaDm.Round);
    }

    [Fact]
    public void End_my_turn_before_the_first_pass_uses_the_top_of_the_order_and_marks_the_pass()
    {
        var s = S(F(1, roll: 20, heroId: 5, owner: MiraUser, player: true), F(2, roll: 10));
        s = Run(s, Mira, new EndMyTurn(1, 1));
        s.CurrentTurnId.Should().Be(2);
        s.FirstTurnPassed.Should().BeTrue();
    }

    [Fact]
    public void End_my_turn_twice_passes_once()
    {
        var s = S(1, 1, true, F(1, roll: 20, heroId: 5, owner: MiraUser, player: true), F(2, roll: 10));
        s = Run(s, Mira, new EndMyTurn(1, 1));
        Refused(s, Mira, new EndMyTurn(1, 1), FightRefusal.NotYourTurn);
        s.CurrentTurnId.Should().Be(2);
    }

    [Fact]
    public void End_my_turn_of_an_earlier_round_is_refused()
    {
        var s = S(2, 1, true, F(1, roll: 20, heroId: 5, owner: MiraUser, player: true), F(2, roll: 10));
        Refused(s, Mira, new EndMyTurn(1, 1), FightRefusal.NotYourTurn);
        Refused(s, Mira, new EndMyTurn(1, 3), FightRefusal.NotYourTurn);
    }

    [Fact]
    public void End_my_turn_when_it_is_someone_elses_turn_is_refused()
    {
        var s = S(1, 2, true, F(1, roll: 20, heroId: 5, owner: MiraUser, player: true), F(2, roll: 10));
        Refused(s, Mira, new EndMyTurn(1, 1), FightRefusal.NotYourTurn);
    }

    // ---- names, hidden, show all ----

    [Fact]
    public void Player_name_is_trimmed_and_blank_clears_it()
    {
        var s = Run(S(F(1)), Dm, new SetPlayerName(1, "  Cloaked figure "));
        Of(s, 1).PlayerName.Should().Be("Cloaked figure");
        s = Run(s, Dm, new SetPlayerName(1, "   "));
        Of(s, 1).PlayerName.Should().BeNull();
    }

    [Fact]
    public void Blank_player_name_clears_it()
    {
        var s = Run(S(F(1) with { PlayerName = "Ghost" }), Dm, new SetPlayerName(1, ""));
        Of(s, 1).PlayerName.Should().BeNull();
    }

    [Fact]
    public void Player_name_over_100_characters_is_Invalid()
    {
        Refused(S(F(1)), Dm, new SetPlayerName(1, new string('a', 101)), FightRefusal.Invalid);
        FightRules.Decide(S(F(1)), Dm, new SetPlayerName(1, new string('a', 100))).Refusal.Should().Be(FightRefusal.None);
        FightRules.Decide(S(F(1)), Dm, new SetPlayerName(1, " " + new string('a', 100) + " ")).Refusal.Should().Be(FightRefusal.None);
    }

    [Fact]
    public void A_nul_character_in_a_player_name_or_a_concentration_is_Invalid()
    {
        Refused(S(F(1)), Dm, new SetPlayerName(1, "a\0b"), FightRefusal.Invalid);
        Refused(S(F(1)), Dm, new SetConcentration(1, "Hex\0"), FightRefusal.Invalid);
    }

    [Fact]
    public void Hidden_and_show_all_are_set_by_the_dm()
    {
        var s = Run(S(F(1)), Dm, new SetHidden(1, true));
        Of(s, 1).Hidden.Should().BeTrue();
        s = Run(s, Dm, new SetShowAll(true));
        s.ShowAll.Should().BeTrue();
    }

    // ---- no change ----

    [Fact]
    public void A_command_that_changes_nothing_returns_no_change()
    {
        var s = S(F(1, roll: 10, max: 20, hp: 20, conditions: new ConditionTimer(Condition.Prone)));
        Refused(s, Dm, new SetInitiative(1, 10), FightRefusal.None);
        Refused(s, Dm, new AdjustHp(1, 0), FightRefusal.None);
        Refused(s, Dm, new AdjustHp(1, 5), FightRefusal.None); // already full
        Refused(s, Dm, new SetMaxHp(1, 20), FightRefusal.None);
        Refused(s, Dm, new SetConditionRounds(1, Condition.Prone, null), FightRefusal.None);
        Refused(s, Dm, new SetHidden(1, false), FightRefusal.None);
        Refused(s, Dm, new SetShowAll(false), FightRefusal.None);
        Refused(s, Dm, new SetPlayerName(1, null), FightRefusal.None);
    }

    [Fact]
    public void Apply_leaves_the_old_state_alone()
    {
        var s = S(F(1, max: 20, hp: 20));
        Run(s, Dm, new AdjustHp(1, -5));
        Of(s, 1).CurrentHp.Should().Be(20);
    }

    private static FightCommand[] AllCommands(long id) =>
    [
        new SetInitiative(id, 5), new AdjustHp(id, -1), new SetMaxHp(id, 10), new ToggleCondition(id, Condition.Prone),
        new SetConditionRounds(id, Condition.Prone, 2), new RemoveFighter(id), new MoveFighter(id, true), new NextTurn(),
        new EndMyTurn(id, 1), new SetPlayerName(id, "x"), new SetHidden(id, true), new SetShowAll(true),
        new GainTempHp(id, 5),
    ];
}