using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;

namespace DndMcpAICsharpFun.Tests.Combat.Live;

/// <summary>A hero's death saves: the pure rules, and what players see of them.</summary>
public sealed class FightDeathSaveRulesTests
{
    private const long MiraUser = 7;
    private static readonly FightCaller Dm = new(1, CampaignRole.Owner);
    private static readonly FightCaller CoDm = new(2, CampaignRole.CoDm);
    private static readonly FightCaller Mira = new(MiraUser, CampaignRole.Player);
    private static readonly FightCaller Other = new(8, CampaignRole.Player);
    private static readonly FightCaller Viewer = new(9, CampaignRole.Viewer);

    private static Fighter Hero(
        int hp = 0, int successes = 0, int failures = 0, int max = 12, int temp = 0, int? saved = null,
        bool pending = false, params ConditionTimer[] conditions) =>
        new(1, 100, MiraUser, "Mira", null, false, true, 20, 0, max, hp, null, conditions, 0, null, temp,
            DeathSuccesses: successes, DeathFailures: failures, DeathSaveRound: saved, DeathSavePending: pending);

    private static Fighter Ogre(int hp = 40) => new(2, null, null, "Ogre", null, false, false, 5, 0, 40, hp, null, [], 1);

    private static FightState S(params Fighter[] fighters) =>
        new(10, 20, "Ambush", DndVersion.Edition2024, 3, null, true, false, fighters, new HashSet<long>());

    private static FightState Run(FightState state, FightCaller caller, FightCommand command)
    {
        var (refusal, change) = FightRules.Decide(state, caller, command);
        refusal.Should().Be(FightRefusal.None);
        change.Should().NotBeNull();
        return FightRules.Apply(state, change!);
    }

    private static Fighter First(FightState state) => state.Fighters.Single(f => f.Id == 1);

    private static (int, int) Counts(Fighter f) => (f.DeathSuccesses, f.DeathFailures);

    private static bool Prone(Fighter f) => f.Conditions.Any(t => t.Condition == Condition.Prone);

    [Fact]
    public void Damage_and_healing_change_hit_points_and_death_saves()
    {
        (string Name, Fighter Hero, int Delta, int Hp, int Successes, int Failures, bool Prone)[] rows =
        [
            ("dropping to 0", Hero(hp: 6), -6, 0, 0, 0, true),
            ("left over one short of the maximum", Hero(hp: 6), -17, 0, 0, 0, true),
            ("massive damage", Hero(hp: 6), -18, 0, 0, 3, true),
            ("temporary hit points count before the left over", Hero(hp: 6, temp: 5), -22, 0, 0, 0, true),
            ("massive past temporary hit points", Hero(hp: 6, temp: 5), -23, 0, 0, 3, true),
            ("a hit at 0", Hero(failures: 1, successes: 1), -1, 0, 1, 2, false),
            ("never more than three", Hero(failures: 3), -1, 0, 0, 3, false),
            ("a hit of the maximum at 0", Hero(), -12, 0, 0, 3, false),
            ("temporary hit points take it all", Hero(temp: 5, successes: 3), -5, 0, 3, 0, false),
            ("only what is past them counts at 0", Hero(temp: 5), -16, 0, 0, 1, false),
            ("a stable hero hit", Hero(successes: 3), -1, 0, 0, 1, false),
            ("a heal", Hero(successes: 2, failures: 2, saved: 3, pending: true), 4, 4, 0, 0, false),
            ("no maximum, no death saves", Hero(hp: 6, max: 0), -99, 0, 0, 0, false),
        ];

        using var _ = new AssertionScope();
        foreach (var r in rows)
        {
            var (refusal, change) = FightRules.Decide(S(r.Hero), Dm, new AdjustHp(1, r.Delta));
            refusal.Should().Be(FightRefusal.None, r.Name);
            var after = change is null ? r.Hero : First(FightRules.Apply(S(r.Hero), change));

            (after.CurrentHp, after.DeathSuccesses, after.DeathFailures, Prone(after))
                .Should().Be((r.Hp, r.Successes, r.Failures, r.Prone), r.Name);
            if (after.CurrentHp > 0)
                (after.DeathSaveRound, after.DeathSavePending).Should().Be((r.Hero.DeathSaveRound, false), r.Name);
        }

        var down = First(Run(S(Hero(hp: 6)), Dm, new AdjustHp(1, -6)));
        down.Conditions.Should().Equal(new ConditionTimer(Condition.Prone));
        var marked = First(Run(S(Hero(hp: 6, conditions: new ConditionTimer(Condition.Prone, 2))), Dm, new AdjustHp(1, -6)));
        marked.Conditions.Should().Equal(new ConditionTimer(Condition.Prone, 2));
        var monster = Run(S(Ogre()), Dm, new AdjustHp(2, -999)).Fighters.Single();
        (monster.DeathFailures, Prone(monster)).Should().Be((0, false), "a monster makes no death saves");
    }

    [Fact]
    public void A_DMs_change_of_the_counts_starts_from_what_the_fight_holds()
    {
        (string Name, Fighter Hero, FightCommand Command, int Successes, int Failures)[] rows =
        [
            ("one failure more", Hero(successes: 1, failures: 1), new AddDeathFailure(1), 1, 2),
            ("a stable hero starts again", Hero(successes: 3), new AddDeathFailure(1), 0, 1),
            ("successes alone leave the failures", Hero(successes: 1, failures: 2), new SetDeathSaves(1, 2, null), 2, 2),
            ("three successes leave none", Hero(failures: 2), new SetDeathSaves(1, 3, null), 3, 0),
            ("failures alone leave the successes", Hero(successes: 2), new SetDeathSaves(1, null, 3), 2, 3),
            ("a failure ends stable", Hero(successes: 3), new SetDeathSaves(1, null, 1), 0, 1),
        ];

        using var _ = new AssertionScope();
        foreach (var r in rows) Counts(First(Run(S(r.Hero), CoDm, r.Command))).Should().Be((r.Successes, r.Failures), r.Name);
        FightRules.Decide(S(Hero(successes: 3)), Dm, new SetDeathSaves(1, null, 0)).Change.Should().BeNull("still stable");
        FightRules.Decide(S(Hero(failures: 3)), Dm, new AddDeathFailure(1)).Refusal.Should().Be(FightRefusal.Invalid);
        FightRules.Decide(S(Hero()), Mira, new AddDeathFailure(1)).Refusal.Should().Be(FightRefusal.NotAllowed);
    }

    [Fact]
    public void Healing_does_not_give_the_turns_death_save_back()
    {
        var taken = S(Hero(saved: 3, pending: true), Ogre());
        (string Name, FightState Up)[] rows =
        [
            ("healed", Run(taken, Dm, new AdjustHp(1, 4))),
            ("a 20 on the save", Run(taken, Mira, new CountDeathSave(1, 20, 20))),
        ];

        using var _ = new AssertionScope();
        foreach (var (name, up) in rows)
        {
            var downAgain = Run(up, Dm, new AdjustHp(1, -40));
            var again = Run(downAgain, Dm, new SetDeathSaves(1, 0, 0));
            FightRules.Decide(again, Mira, new TakeDeathSave(1)).Refusal.Should().Be(FightRefusal.NotYourTurn, name);
        }
    }

    [Fact]
    public void Undo_takes_back_the_counts_and_only_the_prone_the_hit_added()
    {
        static FightState Undone(FightState before, int delta)
        {
            var command = new AdjustHp(1, delta);
            var (_, change) = FightRules.Decide(before, Dm, command);
            var step = FightRules.StepOf(before, command, change!);
            return Run(FightRules.Apply(before, change!), Dm, new UndoHp(step));
        }

        (string Name, Fighter Before, int Delta)[] rows =
        [
            ("a hit at 0 returns a step", Hero(successes: 2, failures: 1), -3),
            ("a hit on a stable hero", Hero(successes: 3), -3),
            ("the drop", Hero(hp: 6), -18),
            ("the drop of a hero already prone", Hero(hp: 6, conditions: new ConditionTimer(Condition.Prone)), -6),
            ("a heal from 0", Hero(successes: 1, failures: 2, saved: 3), 5),
        ];

        using var _ = new AssertionScope();
        foreach (var (name, before, delta) in rows)
        {
            var after = First(Undone(S(before), delta));

            after.Should().BeEquivalentTo(before, name);
        }

        // The counts changed since the hit: nothing is taken back.
        var hit = Run(S(Hero()), Dm, new AdjustHp(1, -1));
        var corrected = Run(hit, Dm, new SetDeathSaves(1, 1, 1));
        FightRules.Decide(corrected, Dm, new UndoHp(new HpStep(1, 0, 0, null, DeathFailuresAfter: 1)))
            .Refusal.Should().Be(FightRefusal.HpChanged);
    }

    [Fact]
    public void A_death_save_is_taken_once_in_the_heros_own_turn_by_its_player_or_a_dm()
    {
        var down = S(Hero(), Ogre());
        (string Name, FightState State, FightCaller Caller, FightRefusal Refusal)[] rows =
        [
            ("its player", down, Mira, FightRefusal.None),
            ("a co-dm", down, CoDm, FightRefusal.None),
            ("another player", down, Other, FightRefusal.NotAllowed),
            ("a viewer", down, Viewer, FightRefusal.NotAllowed),
            ("in the next round", S(Hero(saved: 2), Ogre()), Mira, FightRefusal.None),
            ("twice in a turn", S(Hero(saved: 3), Ogre()), Dm, FightRefusal.NotYourTurn),
            ("another's turn", down with { CurrentTurnId = 2 }, Dm, FightRefusal.NotYourTurn),
            ("above 0", S(Hero(hp: 1)), Mira, FightRefusal.Invalid),
            ("stable", S(Hero(successes: 3)), Mira, FightRefusal.Invalid),
            ("three failures", S(Hero(failures: 3)), Mira, FightRefusal.Invalid),
            ("no maximum", S(Hero(max: 0)), Mira, FightRefusal.Invalid),
        ];

        using var _ = new AssertionScope();
        foreach (var r in rows)
        {
            var (refusal, change) = FightRules.Decide(r.State, r.Caller, new TakeDeathSave(1));

            refusal.Should().Be(r.Refusal, r.Name);
            (change is not null).Should().Be(r.Refusal == FightRefusal.None, r.Name);
        }

        var taken = First(Run(down, Mira, new TakeDeathSave(1)));
        (taken.DeathSaveRound, taken.DeathSavePending).Should().Be((3, true));
    }

    [Fact]
    public void The_rolled_numbers_count_as_the_books_say()
    {
        (string Name, int Successes, int Failures, int Face, int Total, int Hp, int SuccessesAfter, int FailuresAfter)[] rows =
        [
            ("10 is a success", 0, 0, 10, 10, 0, 1, 0),
            ("9 is a failure", 0, 0, 9, 9, 0, 0, 1),
            ("the total counts, not the face", 0, 0, 9, 11, 0, 1, 0),
            ("a total under 10", 0, 0, 12, 8, 0, 0, 1),
            ("a 1 is two failures", 1, 0, 1, 5, 0, 1, 2),
            ("a 1 stops at three", 0, 2, 1, 1, 0, 0, 3),
            ("third success is stable", 2, 2, 15, 15, 0, 3, 0),
            ("third failure", 2, 2, 2, 2, 0, 2, 3),
            ("a 20 gives 1 hit point", 2, 2, 20, 18, 1, 0, 0),
        ];

        using var _ = new AssertionScope();
        foreach (var r in rows)
        {
            var state = S(Hero(successes: r.Successes, failures: r.Failures, saved: 3, pending: true));

            var after = First(Run(state, Mira, new CountDeathSave(1, r.Face, r.Total)));

            (after.CurrentHp, after.DeathSuccesses, after.DeathFailures, after.DeathSavePending)
                .Should().Be((r.Hp, r.SuccessesAfter, r.FailuresAfter, false), r.Name);
        }
    }

    [Fact]
    public void Only_a_reserved_save_is_counted_and_only_once()
    {
        var reserved = S(Hero(saved: 3, pending: true), Ogre());
        (string Name, FightState State, FightCaller Caller, int Face, FightRefusal Refusal)[] rows =
        [
            ("the turn passed on", reserved with { CurrentTurnId = 2 }, Mira, 12, FightRefusal.None),
            ("the round just left", reserved with { Round = 4 }, Dm, 12, FightRefusal.None),
            ("two rounds later", reserved with { Round = 5 }, Dm, 12, FightRefusal.Invalid),
            ("none reserved", S(Hero()), Dm, 12, FightRefusal.Invalid),
            ("counted already", Run(reserved, Mira, new CountDeathSave(1, 12, 12)), Mira, 12, FightRefusal.Invalid),
            ("healed meanwhile", S(Hero(hp: 3, saved: 3, pending: true)), Mira, 12, FightRefusal.Invalid),
            ("made stable meanwhile", S(Hero(successes: 3, saved: 3, pending: true)), Mira, 12, FightRefusal.Invalid),
            ("three failures meanwhile", S(Hero(failures: 3, saved: 3, pending: true)), Mira, 12, FightRefusal.Invalid),
            ("no such face", reserved, Mira, 21, FightRefusal.Invalid),
            ("another player", reserved, Other, 12, FightRefusal.NotAllowed),
        ];

        using var _ = new AssertionScope();
        foreach (var r in rows)
            FightRules.Decide(r.State, r.Caller, new CountDeathSave(1, r.Face, r.Face)).Refusal.Should().Be(r.Refusal, r.Name);
    }

    [Fact]
    public void Only_a_dm_corrects_the_counts_of_a_hero_at_0()
    {
        Counts(First(Run(S(Hero()), CoDm, new SetDeathSaves(1, 2, 1)))).Should().Be((2, 1));
        Counts(First(Run(S(Hero()), Dm, new SetDeathSaves(1, 3, 2)))).Should().Be((3, 0), "three successes are stable");

        (string Name, Fighter Hero, FightCaller Caller, int Successes, int Failures, FightRefusal Refusal)[] rows =
        [
            ("its player", Hero(), Mira, 1, 0, FightRefusal.NotAllowed),
            ("above 0", Hero(hp: 2), Dm, 1, 0, FightRefusal.Invalid),
            ("both three", Hero(), Dm, 3, 3, FightRefusal.Invalid),
            ("too many", Hero(), Dm, 4, 0, FightRefusal.Invalid),
            ("negative", Hero(), Dm, 0, -1, FightRefusal.Invalid),
            ("no maximum", Hero(max: 0), Dm, 1, 0, FightRefusal.Invalid),
        ];

        using var _ = new AssertionScope();
        foreach (var r in rows)
            FightRules.Decide(S(r.Hero), r.Caller, new SetDeathSaves(1, r.Successes, r.Failures))
                .Refusal.Should().Be(r.Refusal, r.Name);
    }

    [Fact]
    public void Three_failures_get_no_turn()
    {
        var dead = S(Hero(failures: 3), Ogre()) with { CurrentTurnId = 2 };
        var down = S(Hero(failures: 2), Ogre()) with { CurrentTurnId = 2 };

        Run(dead, Dm, new NextTurn()).CurrentTurnId.Should().Be(2);
        Run(down, Dm, new NextTurn()).CurrentTurnId.Should().Be(1);
    }

    [Fact]
    public void Players_see_the_counts_of_heroes_only_and_roll_for_their_own()
    {
        var state = S(Hero(successes: 1, failures: 2), Ogre(hp: 0));

        var own = PlayerFightViews.For(state, Mira).Fighters;
        var others = PlayerFightViews.For(state, Other).Fighters;

        own.Select(f => (f.DeathSuccesses, f.DeathFailures, f.CanRollDeathSave))
            .Should().Equal((1, 2, true), (null, null, false));
        others.Select(f => (f.DeathSuccesses, f.DeathFailures, f.CanRollDeathSave))
            .Should().Equal((1, 2, false), (null, null, false));
        PlayerFightViews.For(S(Hero(saved: 3)), Mira).Fighters.Single().CanRollDeathSave.Should().BeFalse("it is used up");
    }
}