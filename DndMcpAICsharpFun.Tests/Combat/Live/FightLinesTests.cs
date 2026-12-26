using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;

namespace DndMcpAICsharpFun.Tests.Combat.Live;

/// <summary>Which lines a change of the fight gives its round, how they are numbered, and how undo takes them back.</summary>
public sealed class FightLinesTests
{
    private static readonly FightCaller Dm = new(1, CampaignRole.Owner);

    private static Fighter Mira(int hp = 20) => new(1, 9, 7, "Mira", null, false, true, 20, 0, 30, hp, null, [], 0);

    private static Fighter Goblin(int hp = 7) => new(2, null, null, "Goblin", null, false, false, 10, 0, 7, hp, null, [], 1);

    // Round 2, Mira's turn.
    private static FightState S(params Fighter[] fighters) =>
        new(10, 20, "Ambush", DndVersion.Edition2024, 2, 1, true, false, fighters, new HashSet<long>());

    private static FightState Pair() => S(Mira(), Goblin());

    private static ConditionTimer Prone(int? rounds = null) => new(Condition.Prone, rounds);

    private static string Short(FightLine line) =>
        $"r{line.Round} {line.Turn?.Name}: {line.Kind} {line.Who?.Name} {line.Amount}{line.Condition}".TrimEnd();

    private static IReadOnlyList<FightLine> After(FightState before, FightCommand command)
    {
        var (refusal, change) = FightRules.Decide(before, Dm, command);
        refusal.Should().Be(FightRefusal.None, command.ToString());
        change.Should().NotBeNull(command.ToString());
        return FightLines.Of(before, command, FightRules.Apply(before, change!));
    }

    [Fact]
    public void Each_change_gives_the_lines_of_what_happened_and_the_rest_gives_none()
    {
        var down = Mira(0);
        var saving = down with { DeathSaveRound = 2, DeathSavePending = true };
        var rows = new (string Name, FightState Before, FightCommand Command, string[] Lines)[]
        {
            ("a hit on a monster", Pair(), new AdjustHp(2, -3), ["r2 Mira: Hurt Goblin 3"]),
            ("more damage than it has is kept as typed", Pair(), new AdjustHp(2, -50),
                ["r2 Mira: Hurt Goblin 50", "r2 Mira: Down Goblin"]),
            ("a heal", Pair(), new AdjustHp(1, 40), ["r2 Mira: Healed Mira 40"]),
            ("a hero falls", Pair(), new AdjustHp(1, -20),
                ["r2 Mira: Hurt Mira 20", "r2 Mira: Down Mira", "r2 Mira: Gains Mira Prone"]),
            ("a hero is killed outright", Pair(), new AdjustHp(1, -60),
                ["r2 Mira: Hurt Mira 60", "r2 Mira: Down Mira", "r2 Mira: Dies Mira", "r2 Mira: Gains Mira Prone"]),
            ("the third failure from a hit", S(down with { DeathFailures = 2 }), new AdjustHp(1, -1),
                ["r2 Mira: Hurt Mira 1", "r2 Mira: Dies Mira"]),
            ("a death save that makes it stable", S(saving with { DeathSuccesses = 2 }), new CountDeathSave(1, 12, 12),
                ["r2 Mira: SaveMade Mira", "r2 Mira: Stable Mira"]),
            ("a death save that kills", S(saving with { DeathFailures = 1 }), new CountDeathSave(1, 1, 1),
                ["r2 Mira: SaveFailed Mira", "r2 Mira: Dies Mira"]),
            ("a natural 20", S(saving), new CountDeathSave(1, 20, 20), ["r2 Mira: SaveMade Mira"]),
            ("a condition put on", Pair(), new ToggleCondition(2, Condition.Prone), ["r2 Mira: Gains Goblin Prone"]),
            ("a condition taken off", S(Mira(), Goblin() with { Conditions = [Prone()] }),
                new ToggleCondition(2, Condition.Prone), ["r2 Mira: Loses Goblin Prone"]),
            ("a condition runs out with the new round",
                S(Mira(), Goblin() with { Conditions = [Prone(1)] }) with { CurrentTurnId = 2 }, new NextTurn(),
                ["r3 Mira: Loses Goblin Prone"]),
            ("a fighter leaves", Pair(), new RemoveFighter(2), ["r2 Mira: Leaves Goblin"]),

            ("the turn passes", Pair(), new NextTurn(), []),
            ("a new maximum", Pair(), new SetMaxHp(1, 10), []),
            ("an initiative", Pair(), new SetInitiative(2, 15), []),
            ("a name for players", Pair(), new SetPlayerName(2, "Shape"), []),
            ("hiding", Pair(), new SetHidden(2, true), []),
            ("a concentration", Pair(), new SetConcentration(1, "Bless"), []),
            ("show all", Pair(), new SetShowAll(true), []),
            ("temporary hit points", Pair(), new GainTempHp(1, 5), []),
            ("rounds on a condition", S(Mira(), Goblin() with { Conditions = [Prone()] }),
                new SetConditionRounds(2, Condition.Prone, 3), []),
            ("a death save only taken", S(down), new TakeDeathSave(1), []),
            ("death saves corrected", S(down), new SetDeathSaves(1, 3, null), []),
            ("a failure added by the DM", S(down), new AddDeathFailure(1), []),
            ("the third failure added by the DM", S(down with { DeathFailures = 2 }), new AddDeathFailure(1),
                ["r2 Mira: Dies Mira"]),
            ("an undo, also of the prone it added", S(down with { Conditions = [Prone()] }),
                new UndoHp(new HpStep(1, 20, 0, null, ProneAdded: true)), []),
        };

        using var _ = new AssertionScope();
        foreach (var (name, before, command, lines) in rows)
            After(before, command).Select(Short).Should().Equal(lines, name);

        // Adds and what changed outside the fight come without a command.
        var ogre = new Fighter(3, null, null, "Ogre", "Big one", true, false, 5, 0, 59, 59, null, [], 2);
        FightLines.Of(Pair(), null, S(Mira(), ogre)).Should().BeEquivalentTo(
            [
                new FightLine(0, 2, FightLineKind.Leaves, Name(Mira()), Name(Goblin())),
                new FightLine(0, 2, FightLineKind.Joins, Name(Mira()), Name(ogre)),
            ], o => o.WithStrictOrdering(), "names are kept as they are now");

        static FightLineName Name(Fighter f) => new(f.Id, f.Name, f.PlayerName, f.Hidden, f.IsPlayer);
    }

    [Fact]
    public void Rounds_stay_in_order_also_when_a_removal_passes_the_turn_on()
    {
        // The goblin is last and has the turn: removing it starts round 3, where Mira's prone runs out.
        var state = S(Mira() with { Conditions = [Prone(1)] }, Goblin()) with { CurrentTurnId = 2 };
        var down = new FightLineName(2, "Goblin", null, false, false);
        FightLine At(int seq, int round) => new(seq, round, FightLineKind.Down, null, down);

        using var _ = new AssertionScope();
        After(state, new RemoveFighter(2)).Select(l => (l.Round, l.Kind)).Should().Equal(
            (2, FightLineKind.Leaves), (3, FightLineKind.Loses));
        FightLineTexts.ForDm([At(1, 3), At(2, 2), At(3, 3)]).Select(r => (r.Round, r.Lines.Count))
            .Should().Equal((2, 1), (3, 2));
    }

    [Fact]
    public void Undo_drops_the_lines_of_that_hit_and_keeps_the_others()
    {
        var goblin = new FightLineName(2, "Goblin", null, false, false);
        var state = Pair() with
        {
            Fighters = [Mira(), Goblin(4)],
            Lines =
            [
                new FightLine(1, 2, FightLineKind.Hurt, null, goblin, 3),
                new FightLine(2, 2, FightLineKind.Hurt, null, new FightLineName(1, "Mira", null, false, true), 2),
            ],
        };

        // A number that now belongs to another fighter's line stays.
        var (refusal, change) = FightRules.Decide(state, Dm, new UndoHp(new HpStep(2, 7, 4, null, Lines: [1, 2])));

        refusal.Should().Be(FightRefusal.None);
        FightRules.Apply(state, change!).Lines!.Select(l => l.Seq).Should().Equal(2);
    }

    [Fact]
    public void Lines_are_numbered_on_and_after_the_last_kept_one_a_single_line_says_so()
    {
        var made = Enumerable.Repeat(new FightLine(0, 1, FightLineKind.Down, null, null), 3).ToList();
        var kept = Enumerable.Range(1, FightLines.MaxLines - 1)
            .Select(i => new FightLine(i, 1, FightLineKind.Down, null, null)).ToList();

        using var _ = new AssertionScope();
        FightLines.Number(null, made)!.Select(l => l.Seq).Should().Equal(1, 2, 3);
        var last = FightLines.Number(kept, made)!;
        last.Select(l => (l.Seq, l.Kind)).Should().Equal(
            (FightLines.MaxLines, FightLineKind.Down), (FightLines.MaxLines + 1, FightLineKind.Text));
        // Also after an undo made room: a list with a hole would read as whole.
        FightLines.Number([.. kept.Skip(100), .. last], made).Should().BeNull();
    }
}
