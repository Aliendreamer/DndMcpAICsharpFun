using AwesomeAssertions;
using AwesomeAssertions.Execution;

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
    public void Undo_gives_back_the_hit_points_and_only_the_concentration_the_hit_ended()
    {
        var hit = Run(Concentrating(10), Dm, new AdjustHp(1, -10));
        Of(hit, 1).Concentration.Should().BeNull();

        var rows = new (string Name, FightState State, FightCaller Caller, HpStep Step, int Hp, string? Concentration)[]
        {
            ("the hit points before the hit", S(F(1, max: 30, hp: 22)), Dm, new HpStep(1, 29, 22, null), 29, null),
            ("a heal from zero undone ends concentration", S(F(1, max: 30, hp: 5) with { Concentration = "Bless" }), Dm,
                new HpStep(1, 0, 5, null), 0, null),
            ("gives back what the hit ended", hit, CoDm, new HpStep(1, 10, 0, "Bless"), 10, "Bless"),
            ("ended by the dm after a hit that did not", S(F(1, max: 30, hp: 5)), Dm, new HpStep(1, 10, 5, "Bless"), 10, null),
            ("keeps a newer concentration", S(F(1, max: 30, hp: 0) with { Concentration = "Haste" }), Dm,
                new HpStep(1, 10, 0, "Bless"), 10, "Haste"),
            ("none for a fighter who cannot hold one", S(F(1, max: 30, hp: 0, conditions: new ConditionTimer(Condition.Stunned, null))), Dm,
                new HpStep(1, 10, 0, "Bless"), 10, null),
            ("never passes a maximum lowered since", S(F(1, max: 20, hp: 15)), Dm, new HpStep(1, 30, 15, null), 20, null),
        };

        using var _ = new AssertionScope();
        foreach (var (name, state, caller, step, hp, concentration) in rows)
        {
            var after = Of(Run(state, caller, new UndoHp(step)), 1);
            after.CurrentHp.Should().Be(hp, name);
            after.Concentration.Should().Be(concentration, name);
        }
    }

    [Fact]
    public void Undo_is_the_dms_and_is_refused_when_the_hit_points_changed_since()
    {
        var s = Run(S(F(1, max: 30, hp: 30)), Dm, new AdjustHp(1, -7));
        s = Run(s, CoDm, new AdjustHp(1, -2));
        Refused(s, Dm, new UndoHp(new HpStep(1, 30, 23, null)), FightRefusal.HpChanged);

        var hero = S(F(1, max: 30, hp: 22, player: true, heroId: 5, owner: MiraUser));
        Refused(hero, Mira, new UndoHp(new HpStep(1, 29, 22, null)), FightRefusal.NotAllowed);
        Refused(hero, Dm, new UndoHp(new HpStep(9, 29, 22, null)), FightRefusal.Invalid);
    }

    // ---- HP (ported from the repository's hp tests) ----

    [Fact]
    public void Hp_adds_to_what_the_fight_holds_and_stays_between_zero_and_the_maximum()
    {
        var rows = new (string Name, Fighter Fighter, (FightCaller Caller, int Delta, int Hp)[] Steps)[]
        {
            ("hits add up", F(1, max: 30, hp: 30), [(Dm, -5, 25), (CoDm, -3, 22)]),
            ("between zero and the maximum", F(1, max: 24, hp: 10), [(Dm, -999, 0), (Dm, 4, 4), (Dm, 20, 24)]),
            ("no maximum only stops at zero", F(1, max: 0, hp: 5), [(Dm, 100, 105), (Dm, -500, 0)]),
            ("huge hit", F(1, max: 30, hp: 10), [(Dm, int.MinValue, 0)]),
            ("huge heal", F(1, max: 30, hp: 10), [(Dm, int.MaxValue, 30)]),
            ("huge heal without a maximum", F(1, max: 0, hp: 10), [(Dm, int.MaxValue, int.MaxValue)]),
            ("huge hit without a maximum", F(1, max: 0, hp: 10), [(Dm, int.MinValue, 0)]),
        };

        using var _ = new AssertionScope();
        foreach (var (name, fighter, steps) in rows)
        {
            var s = S(fighter);
            foreach (var (caller, delta, hp) in steps)
            {
                s = Run(s, caller, new AdjustHp(1, delta));
                Of(s, 1).CurrentHp.Should().Be(hp, $"{name}: {delta}");
            }
        }
    }

    [Fact]
    public void Setting_the_maximum_fills_a_drafted_fighter_and_clamps_the_current_hp()
    {
        var fresh = Of(Run(S(F(1, max: 0, hp: 0)), Dm, new SetMaxHp(1, 30)), 1);
        fresh.MaxHp.Should().Be(30);
        fresh.CurrentHp.Should().Be(30);

        var s = Run(S(F(1, max: 30, hp: 25)), Dm, new SetMaxHp(1, 10));
        Of(s, 1).CurrentHp.Should().Be(10);
        s = Run(s, Dm, new SetMaxHp(1, -4));
        Of(s, 1).MaxHp.Should().Be(0);
        Of(s, 1).CurrentHp.Should().Be(0);
    }

    // ---- initiative and conditions (ported from the field-write tests) ----

    [Fact]
    public void Conditions_toggle_and_their_rounds_change_one_at_a_time()
    {
        var toggled = Run(S(F(1)), Dm, new ToggleCondition(1, Condition.Poisoned));
        Of(toggled, 1).Conditions.Should().Equal(new ConditionTimer(Condition.Poisoned, null));
        toggled = Run(toggled, Dm, new ToggleCondition(1, Condition.Poisoned));
        Of(toggled, 1).Conditions.Should().BeEmpty();

        var s = S(F(1, conditions: [new ConditionTimer(Condition.Prone), new ConditionTimer(Condition.Poisoned)]));
        s = Run(s, Dm, new SetConditionRounds(1, Condition.Poisoned, 3));
        Of(s, 1).Conditions.Should().Equal(new ConditionTimer(Condition.Prone, null), new ConditionTimer(Condition.Poisoned, 3));

        // Rounds of a condition that is gone are not brought back.
        var (refusal, change) = FightRules.Decide(S(F(1)), Dm, new SetConditionRounds(1, Condition.Poisoned, 3));
        refusal.Should().Be(FightRefusal.None);
        change.Should().BeNull();
    }

    // ---- turn (ported from the combatant tests) ----

    [Fact]
    public void The_turn_goes_to_the_right_fighter_and_round()
    {
        var rows = new (string Name, FightState State, FightCaller Caller, FightCommand Command, long? Current, int Round)[]
        {
            ("skips monsters at zero hp",
                S(1, 1, true, F(1, roll: 20, max: 10, hp: 10), F(2, roll: 15, max: 7, hp: 0), F(3, roll: 10, max: 7, hp: 0), F(4, roll: 5, max: 7, hp: 7)),
                Dm, new NextTurn(), 4, 1),
            ("stops at a player at zero hp who rolls death saves",
                S(1, 1, true, F(1, roll: 20, max: 10, hp: 10), F(2, roll: 15, player: true, max: 20, hp: 0)), Dm, new NextTurn(), 2, 1),
            ("stops at a monster whose hp was never set",
                S(1, 1, true, F(1, roll: 20, max: 10, hp: 10), F(2, roll: 15, max: 0, hp: 0)), Dm, new NextTurn(), 2, 1),
            ("moves one step when every monster is dead",
                S(1, 1, true, F(1, roll: 20, max: 7, hp: 0), F(2, roll: 15, max: 7, hp: 0)), Dm, new NextTurn(), 2, 1),
            ("a player ending their turn skips dead monsters too",
                S(1, 1, true, F(1, roll: 20, player: true, max: 20, hp: 20, heroId: 3, owner: MiraUser), F(2, roll: 15, max: 7, hp: 0), F(3, roll: 10, max: 7, hp: 7)),
                Mira, new EndMyTurn(1, 1), 3, 1),
            ("removing the current fighter passes over dead monsters",
                S(1, 1, true, F(1, roll: 20), F(2, roll: 15, max: 7, hp: 0), F(3, roll: 10, max: 7, hp: 7)), Dm, new RemoveFighter(1), 3, 1),
            ("a tracked fighter that is gone re-anchors to the top without a new round",
                S(2, 99, true, F(1, roll: 20), F(2, roll: 10)), Dm, new NextTurn(), 1, 2),
            ("removing the current fighter moves to the next in order",
                S(1, 2, true, F(1, roll: 20), F(2, roll: 15), F(3, roll: 10)), Dm, new RemoveFighter(2), 3, 1),
            ("removing the current last fighter starts a new round",
                S(3, 3, true, F(1, roll: 20), F(2, roll: 10), F(3, roll: 5)), Dm, new RemoveFighter(3), 1, 4),
            ("removing the current fighter with only dead monsters after it starts a new round",
                S(3, 2, true, F(1, roll: 20), F(2, roll: 10), F(3, roll: 5, max: 7, hp: 0)), Dm, new RemoveFighter(2), 1, 4),
            ("removing the last fighter on another one's turn changes nothing",
                S(3, 1, true, F(1, roll: 20), F(2, roll: 10)), Dm, new RemoveFighter(2), 1, 3),
            ("removing the only fighter clears the turn", S(1, 1, true, F(1, roll: 20)), Dm, new RemoveFighter(1), null, 1),
        };

        using var _ = new AssertionScope();
        foreach (var (name, state, caller, command, current, round) in rows)
        {
            var s = Run(state, caller, command);
            s.CurrentTurnId.Should().Be(current, name);
            s.Round.Should().Be(round, name);
        }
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
    public void A_new_round_after_a_removal_ticks_the_conditions_of_those_who_stay()
    {
        var s = S(1, 3, true, F(1, roll: 20, conditions: new ConditionTimer(Condition.Poisoned, 3)),
            F(2, roll: 15, conditions: new ConditionTimer(Condition.Prone, 1)), F(3, roll: 10, conditions: new ConditionTimer(Condition.Blinded, 2)));
        s = Run(s, Dm, new RemoveFighter(3));
        Of(s, 1).Conditions.Should().Equal(new ConditionTimer(Condition.Poisoned, 2));
        Of(s, 2).Conditions.Should().BeEmpty();
        s.Fighters.Select(f => f.Id).Should().Equal(1, 2);
    }

    [Fact]
    public void A_removed_fighter_is_gone_for_good_and_does_not_drift_the_turn()
    {
        var gone = F(1, roll: 20);
        var s = Run(S(1, 2, true, gone, F(2, roll: 15), F(3, roll: 10)), Dm, new RemoveFighter(1));
        s.CurrentTurnId.Should().Be(2);
        s.Fighters.Select(f => f.Id).Should().Equal(2, 3);
        s.RemovedIds.Should().BeEquivalentTo(new long[] { 1 });
        FightRules.Apply(s, new FightChanged([gone], null, null, null)).Fighters.Select(f => f.Id).Should().Equal(2, 3);
        Run(s, Dm, new NextTurn()).CurrentTurnId.Should().Be(3);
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
    public void Move_swaps_tied_fighters_only_and_keeps_the_current_turn()
    {
        var tied = S(1, 1, true, F(1, roll: 15, added: 0), F(2, roll: 15, added: 1));
        CombatantOrder.Sort(Run(tied, Dm, new MoveFighter(2, Up: true)).Fighters).Select(f => f.Id).Should().Equal(2, 1);
        Run(tied, Dm, new MoveFighter(1, Up: false)).CurrentTurnId.Should().Be(1);

        // A remove and an add leave a gap in the added order.
        var s = Run(tied, Dm, new RemoveFighter(1));
        s = FightRules.Apply(s, new FightChanged([F(3, roll: 15, added: 2)], null, null, null));
        s = Run(s, Dm, new MoveFighter(3, Up: true));
        CombatantOrder.Sort(s.Fighters).Select(f => f.Id).Should().Equal(3, 2);

        var apart = S(F(1, roll: 20), F(2, roll: 10));
        Refused(apart, Dm, new MoveFighter(2, Up: true), FightRefusal.None);
        Refused(apart, Dm, new MoveFighter(1, Up: true), FightRefusal.None);
        Refused(apart, Dm, new MoveFighter(2, Up: false), FightRefusal.None);
    }

    // ---- who may do what ----

    [Fact]
    public void Viewer_and_no_role_change_nothing()
    {
        var s = S(1, 1, false, F(1, heroId: 5, owner: MiraUser, max: 20, hp: 20));
        using var _ = new AssertionScope();
        foreach (var role in new CampaignRole?[] { null, CampaignRole.Viewer })
        {
            foreach (var command in AllCommands(1))
                Refused(s, new FightCaller(MiraUser, role), command, FightRefusal.NotAllowed);
        }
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
    public void End_my_turn_passes_the_turn_exactly_like_next_turn_and_only_once()
    {
        var s = S(1, 1, true, F(1, roll: 20, heroId: 5, owner: MiraUser, player: true), F(2, roll: 10));
        var viaPlayer = Run(s, Mira, new EndMyTurn(1, 1));
        var viaDm = Run(s, Dm, new NextTurn());
        viaPlayer.CurrentTurnId.Should().Be(viaDm.CurrentTurnId).And.Be(2);
        viaPlayer.Round.Should().Be(viaDm.Round);

        Refused(viaPlayer, Mira, new EndMyTurn(1, 1), FightRefusal.NotYourTurn);
        viaPlayer.CurrentTurnId.Should().Be(2);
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
    public void End_my_turn_of_another_round_or_out_of_turn_is_refused()
    {
        var nextRound = S(2, 1, true, F(1, roll: 20, heroId: 5, owner: MiraUser, player: true), F(2, roll: 10));
        Refused(nextRound, Mira, new EndMyTurn(1, 1), FightRefusal.NotYourTurn);
        Refused(nextRound, Mira, new EndMyTurn(1, 3), FightRefusal.NotYourTurn);

        var theirs = S(1, 2, true, F(1, roll: 20, heroId: 5, owner: MiraUser, player: true), F(2, roll: 10));
        Refused(theirs, Mira, new EndMyTurn(1, 1), FightRefusal.NotYourTurn);
    }

    // ---- names, hidden, show all ----

    [Fact]
    public void A_player_name_is_trimmed_limited_and_free_of_nul()
    {
        var s = Run(S(F(1)), Dm, new SetPlayerName(1, "  Cloaked figure "));
        Of(s, 1).PlayerName.Should().Be("Cloaked figure");
        s = Run(s, Dm, new SetPlayerName(1, "   "));
        Of(s, 1).PlayerName.Should().BeNull();

        Refused(S(F(1)), Dm, new SetPlayerName(1, new string('a', 101)), FightRefusal.Invalid);
        FightRules.Decide(S(F(1)), Dm, new SetPlayerName(1, new string('a', 100))).Refusal.Should().Be(FightRefusal.None);
        FightRules.Decide(S(F(1)), Dm, new SetPlayerName(1, " " + new string('a', 100) + " ")).Refusal.Should().Be(FightRefusal.None);

        Refused(S(F(1)), Dm, new SetPlayerName(1, "a\0b"), FightRefusal.Invalid);
        Refused(S(F(1)), Dm, new SetConcentration(1, "Hex\0"), FightRefusal.Invalid);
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

    private static FightCommand[] AllCommands(long id) =>
    [
        new SetInitiative(id, 5), new AdjustHp(id, -1), new SetMaxHp(id, 10), new ToggleCondition(id, Condition.Prone),
        new SetConditionRounds(id, Condition.Prone, 2), new RemoveFighter(id), new MoveFighter(id, true), new NextTurn(),
        new EndMyTurn(id, 1), new SetPlayerName(id, "x"), new SetHidden(id, true), new SetShowAll(true),
        new GainTempHp(id, 5),
    ];
}