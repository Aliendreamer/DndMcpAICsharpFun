using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;

namespace DndMcpAICsharpFun.Tests.Combat.Live;

/// <summary>What everyone reads of a fight's rounds holds no secret; what the DM reads holds everything.</summary>
public sealed class FightLineTextsTests
{
    private static readonly FightLineName Mira = new(1, "Mira", null, false, true);
    private static readonly FightLineName Goblin = new(2, "Goblin", null, false, false);
    private static readonly FightLineName Assassin = new(3, "Assassin", null, false, false);
    private static readonly FightLineName Unseen = Assassin with { Hidden = true };

    private static Combatant Row(FightLineName name, bool? hidden = null, string? playerName = null) => new()
    {
        Id = name.Id!.Value,
        Name = name.Name,
        PlayerName = playerName ?? name.PlayerName,
        Hidden = hidden ?? name.Hidden,
        IsPlayer = name.IsPlayer,
    };

    private static FightLine Line(
        FightLineKind kind, FightLineName? who, int? amount = null, FightLineName? turn = null, int round = 1,
        FightLineName? by = null, string? text = null, bool dmOnly = false, Condition? condition = null) =>
        new(0, round, kind, turn, who, amount, condition, text, by, dmOnly);

    private static List<FightLine> Numbered(params FightLine[] lines) => [.. lines.Select((l, i) => l with { Seq = i + 1 })];

    private static List<string> Flat(IReadOnlyList<CombatRoundLog> rounds) =>
        [.. rounds.SelectMany(r => r.Lines.Select(l => $"{r.Round}| {l}"))];

    [Fact]
    public void Players_read_no_number_on_a_monster_nothing_hidden_and_the_names_they_see_at_the_end()
    {
        Combatant[] all = [Row(Mira), Row(Goblin), Row(Assassin)];
        var rows = new (string Name, List<FightLine> Lines, Combatant[] Fighters, string[] Read)[]
        {
            ("an amount on a hero, none on a monster",
                Numbered(
                    Line(FightLineKind.Hurt, Goblin, 7, turn: Mira), Line(FightLineKind.Hurt, Mira, 5, turn: Goblin),
                    Line(FightLineKind.Healed, Goblin, 3), Line(FightLineKind.Healed, Mira, 2)),
                all,
                ["1| Mira's turn: Goblin is hit", "1| Goblin's turn: Mira is hit for 5", "1| Goblin is healed",
                 "1| Mira is healed 2"]),
            ("every other thing that happens",
                Numbered(
                    Line(FightLineKind.Down, Goblin), Line(FightLineKind.Dies, Mira), Line(FightLineKind.Stable, Mira),
                    Line(FightLineKind.SaveMade, Mira), Line(FightLineKind.SaveFailed, Mira),
                    Line(FightLineKind.Gains, Goblin, condition: Condition.Prone),
                    Line(FightLineKind.Loses, Goblin, condition: Condition.Prone),
                    Line(FightLineKind.Joins, Goblin, turn: Mira), Line(FightLineKind.Leaves, Goblin, turn: Mira)),
                all,
                ["1| Goblin goes down", "1| Mira dies", "1| Mira is stable", "1| Mira makes a death save",
                 "1| Mira fails a death save", "1| Goblin is now prone", "1| Goblin is no longer prone",
                 "1| Goblin joins the fight", "1| Goblin leaves the fight"]),
            ("hidden then: not even the round",
                Numbered(
                    Line(FightLineKind.Hurt, Unseen, 4, turn: Mira), Line(FightLineKind.Joins, Unseen),
                    Line(FightLineKind.Hurt, Assassin, 1, round: 2)),
                all, ["2| Assassin is hit"]),
            ("shown then, hidden at the end",
                Numbered(Line(FightLineKind.Hurt, Assassin, 4), Line(FightLineKind.Down, Goblin)),
                [Row(Mira), Row(Goblin), Row(Assassin, hidden: true)], ["1| Goblin goes down"]),
            ("the one who hit was hidden",
                Numbered(Line(FightLineKind.Hurt, Mira, 4, by: Unseen), Line(FightLineKind.Missed, Mira, by: Unseen)),
                all, []),
            ("a turn of a fighter hidden then is not named",
                Numbered(Line(FightLineKind.Hurt, Mira, 4, turn: Unseen)), all, ["1| Mira is hit for 4"]),
            ("nor of one hidden at the end",
                Numbered(Line(FightLineKind.Hurt, Mira, 4, turn: Assassin)),
                [Row(Mira), Row(Assassin, hidden: true)], ["1| Mira is hit for 4"]),
            ("a line kept for the DM",
                Numbered(Line(FightLineKind.Text, null, text: "12 left", dmOnly: true)), all, []),
            ("the name players see at the end",
                Numbered(Line(FightLineKind.Hurt, Goblin, 1), Line(FightLineKind.Hurt, Mira, 1, turn: Goblin)),
                [Row(Mira), Row(Goblin, playerName: "Small shape")],
                ["1| Small shape is hit", "1| Small shape's turn: Mira is hit for 1"]),
            ("removed before the end: its last name",
                Numbered(
                    Line(FightLineKind.Hurt, Goblin, 1),
                    Line(FightLineKind.Leaves, Goblin with { PlayerName = "Small shape" })),
                [Row(Mira)], ["1| Small shape is hit", "1| Small shape leaves the fight"]),
            ("removed while hidden",
                Numbered(Line(FightLineKind.Hurt, Assassin, 1), Line(FightLineKind.Leaves, Unseen)), [Row(Mira)], []),
            ("a story: no rows, names without ids, and words that are no fighter",
                Numbered(
                    Line(FightLineKind.Hurt, Goblin with { Id = null }, 7, by: Mira with { Id = null }),
                    Line(FightLineKind.Healed, Mira with { Id = null }, 3, by: Mira with { Id = null }),
                    Line(FightLineKind.Missed, Mira with { Id = null }, by: new(null, "The trap", null, false, false)),
                    Line(FightLineKind.Hurt, Mira with { Id = null }, 2, by: Unseen with { Id = null }),
                    Line(FightLineKind.Text, null, text: "The others flee.")),
                [],
                ["1| Mira hits Goblin", "1| Mira heals Mira 3", "1| The trap misses Mira", "1| The others flee."]),
            // Nothing says whether it was hidden after its last line.
            ("past the limit: nothing of a fighter without a row",
                Numbered(
                    Line(FightLineKind.Hurt, Goblin, 1), Line(FightLineKind.Hurt, Mira, 2, by: Goblin),
                    Line(FightLineKind.Down, Mira, turn: Goblin),
                    Line(FightLineKind.Text, null, text: FightLines.RestNotKept)),
                [Row(Mira)], ["1| Mira goes down", $"1| {FightLines.RestNotKept}"]),
            // A round of its own for it would say that something happened there.
            ("the rest is said under the last round that is shown",
                Numbered(
                    Line(FightLineKind.Down, Goblin), Line(FightLineKind.Down, Unseen, round: 2),
                    Line(FightLineKind.Text, null, round: 3, text: FightLines.RestNotKept)),
                all, ["1| Goblin goes down", $"1| {FightLines.RestNotKept}"]),
        };

        using var _ = new AssertionScope();
        foreach (var (name, lines, fighters, read) in rows)
            Flat(FightLineTexts.ForPlayers(lines, fighters)).Should().Equal(read, name);
    }

    [Fact]
    public void The_DM_reads_every_line_with_its_number()
    {
        var lines = Numbered(
            Line(FightLineKind.Hurt, Goblin with { PlayerName = "Small shape" }, 7, turn: Unseen),
            Line(FightLineKind.Healed, Unseen, 3, round: 2),
            Line(FightLineKind.Text, null, round: 2, text: "12 left", dmOnly: true));

        Flat(FightLineTexts.ForDm(lines)).Should().Equal(
            "1| Assassin's turn: Goblin is hit for 7", "2| Assassin is healed 3", "2| 12 left");
    }
}
