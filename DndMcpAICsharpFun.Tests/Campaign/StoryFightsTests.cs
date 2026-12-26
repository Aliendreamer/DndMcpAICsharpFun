using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Campaigns.Stories;
using DndMcpAICsharpFun.Features.Combat;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>What the lines of a fight in a story say, and who may read them.</summary>
public sealed class StoryFightsTests
{
    private static readonly StoryHero[] Heroes =
    [
        new(1, 10, "Mira", OwnerPlays: true), new(2, 11, "Thorn", OwnerPlays: true),
        new(3, 12, "Ash", OwnerPlays: true), new(4, 13, "ash", OwnerPlays: true),
    ];

    private static StoryFightsRead Read(string text) => StoryFights.Read(StoryParser.Parse(text), Heroes);

    private static string Said(FightLine l) =>
        $"{l.Round} {l.Kind} {l.By?.Name}>{l.Who?.Name} {l.Amount}{l.Text}{(l.DmOnly ? " [dm]" : "")}";

    [Fact]
    public void The_four_forms_are_read_between_commas_and_other_words_are_kept()
    {
        var read = Read(
            """
            #fight Goblins at the mill
            #fighters mira, Thorn, Goblin x3, Goblin Boss, Old for hits
            #round 1
            Mira hits goblin 1 for 7.
            Goblin 2 hits Thorn for 5, Thorn heals Thorn 3
            The trap misses Old for hits, Old for hits hits Goblin Boss for 2
            #round 3
            Goblin 1 down
            The others flee, screaming, through the window, Mira misses Goblin 2
            #end The miller is free
            """);

        using var _ = new AssertionScope();
        read.Problems.Should().BeEmpty();
        var fight = read.Fights.Should().ContainSingle().Subject;
        (fight.Line, fight.Name, fight.End).Should().Be((1, "Goblins at the mill", "The miller is free"));
        fight.Fighters.Select(f => (f.Name, f.IsPlayer)).Should().Equal(
            ("Mira", true), ("Thorn", true), ("Goblin 1", false), ("Goblin 2", false), ("Goblin 3", false),
            ("Goblin Boss", false), ("Old for hits", false));
        fight.Lines.Select(Said).Should().Equal(
            "1 Hurt Mira>Goblin 1 7",
            "1 Hurt Goblin 2>Thorn 5",
            "1 Healed Thorn>Thorn 3",
            "1 Missed The trap>Old for hits ",
            "1 Hurt Old for hits>Goblin Boss 2",
            "3 Down >Goblin 1 ",
            "3 Text > The others flee, screaming, through the window",
            "3 Missed Mira>Goblin 2 ",
            "3 Text > The miller is free");
        fight.Lines.Select(l => l.Seq).Should().Equal(1, 2, 3, 4, 5, 6, 7, 8, 9);
        fight.HeroSteps.Should().ContainSingle().Which.Should().BeEquivalentTo(new StoryHeroSteps(
            2, [new(FightLineKind.Hurt, 5), new(FightLineKind.Healed, 3)]), o => o.WithStrictOrdering());
    }

    [Fact]
    public void Whatever_of_a_fight_can_not_be_read_as_written_asks()
    {
        const string head = "#fight Ambush\n#fighters Mira, Goblin x3, Assassin (hidden)\n#round 1\n";
        var many = string.Join(", ", Enumerable.Range(1, 41).Select(i => "Rat" + new string('a', i)));
        var rows = string.Join("\n", Enumerable.Repeat("Goblin 1 down", 501));
        (string Name, string Text, int Line)[] table =
        [
            ("fighters without a fight", "#fighters Mira", 1),
            ("a round without a fight", "#round 1\nMira down", 1),
            ("an end without a fight", "#fight A\n#end\n#end", 3),
            ("a fight without a name", "#fight", 1),
            ("a name too long", "#fight " + new string('x', 201), 1),
            ("a number in the name", "#fight Ambush 2", 1),
            ("a hidden fighter in the name", "#fight The assassin\n#fighters Assassin (hidden)", 1),
            ("a number in the end", head + "#end 12 gold lay there", 4),
            ("a hidden fighter in the end", head + "#end\nThe Assassin got away", 4),
            ("text under #fight", "#fight A\nIt was dark.", 1),
            ("text under #fighters", "#fight A\n#fighters Mira\nand Bob", 2),
            ("no fighter named", "#fight A\n#fighters", 2),
            ("a second #fighters", "#fight A\n#fighters Mira\n#fighters Bob", 3),
            ("a fighter twice", "#fight A\n#fighters Goblin 2, Goblin x3", 2),
            ("a hero twice", "#fight A\n#fighters Mira, mira", 2),
            ("a hero with a count", "#fight A\n#fighters Mira x2", 2),
            ("a hidden hero", "#fight A\n#fighters Mira (hidden)", 2),
            ("a name two heroes use", "#fight A\n#fighters Ash", 2),
            ("a count of none", "#fight A\n#fighters Rat x0", 2),
            ("too many fighters", "#fight A\n#fighters " + many, 2),
            ("a huge count", "#fight A\n#fighters Rat x999999999", 2),
            ("a fighter's name too long", "#fight A\n#fighters " + new string('x', 201), 2),
            ("no round number", "#fight A\n#round", 2),
            ("a round that is not higher", "#fight A\n#round 2\n#round 2", 3),
            ("an unknown target", head + "Mira hits Bob for 3", 3),
            ("an unknown fallen one", head + "Bob down", 3),
            ("an unknown missed one", head + "Mira misses Bob", 3),
            ("one of three goblins", head + "Mira hits Goblin for 7", 3),
            ("a heal without an amount", head + "Mira heals Goblin 1", 3),
            ("a hit of nothing", head + "Mira hits Goblin 1 for 0", 3),
            ("a hit too large", head + "Mira hits Goblin 1 for 99999999999", 3),
            ("a text line too long", head + new string('x', 501), 3),
            ("too many lines", head + rows, 3),
        ];

        using var _ = new AssertionScope();
        foreach (var (name, text, line) in table)
        {
            var at = text.Split('\n').Take(line).Count();
            Read(text).Problems.Keys.Should().Equal([at], name);
        }
    }

    [Fact]
    public void A_fighters_name_and_its_words_never_slip_past_hidden_or_number()
    {
        // Null: the list asks. Else the fighters, and whether each line of the round is for the DM only.
        (string Fighters, string Round, string? Read, bool[] DmOnly)[] table =
        [
            ("Assassin (hidden).", "Assassin misses Mira", "Assassin!", [true]),
            ("Goblin x2 (hidden) . ", "Mira waits", "Goblin 1!, Goblin 2!", [false]),
            ("(hidden) Assassin", "", null, []),
            ("Assassin [hidden]", "", null, []),
            ("hidden Assassin", "", null, []),
            ("Green Hag (hidden)", "The hag hits Mira for 4, The green light fades", "Green Hag!", [true, true]),
            ("Orc Spy (hidden)", "The spy slips behind Mira\nThe orcish drums stop", "Orc Spy!", [true, false]),
            ("Night Hag (hidden), Nightmare", "Night falls, Nightmare misses Mira", "Night Hag!, Nightmare", [true, false]),
            ("King of the Hill (hidden), Hill Giant", "A king waits, The hill shakes", "King of the Hill!, Hill Giant",
                [true]),
            ("Ogre (59 hp)", "", null, []),
            ("Ogre 59", "", null, []),
            ("Ogre hp 7", "", null, []),
            ("Ogre AC 15", "", null, []),
            ("Imp CR 1", "", null, []),
            ("Unit 7 Guard", "", null, []),
            ("Goblin 2 x3", "", null, []),
            ("Goblin 2, Ogre 40", "Mira waits", "Goblin 2, Ogre 40", [false]),
        ];

        using var _ = new AssertionScope();
        foreach (var (fighters, round, names, dmOnly) in table)
        {
            var read = Read($"#fight Ambush\n#fighters Mira, {fighters}\n#round 1\n{round}");
            if (names is null)
            {
                read.Problems.Keys.Should().Equal([2], fighters);
                continue;
            }

            read.Problems.Should().BeEmpty(fighters);
            string.Join(", ", read.Fights[0].Fighters.Skip(1).Select(f => f.Name + (f.Hidden ? "!" : "")))
                .Should().Be(names, fighters);
            read.Fights[0].Lines.Select(l => l.DmOnly).Should().Equal(dmOnly, fighters);
        }
    }

    [Fact]
    public void A_hit_is_never_lost_in_words_two_things_in_one_part_ask()
    {
        // Null: the round asks. Else what is read.
        (string Round, string[]? Read)[] table =
        [
            ("Goblin 1 hits Mira for 5. Goblin 2 hits Thorn for 3", null),
            ("Goblin 1 hits Mira for 5 and Goblin 2 hits Thorn for 3", null),
            ("Goblin 1 hits Mira for 5. Goblin 1 misses Thorn", null),
            ("Goblin 1 heals Mira 5 then heals Thorn 3", null),
            ("Goblin 1 hits Mira for 5. She screams", null),
            ("Goblin 1 hits Mira for 5 fire damage", null),
            ("Thorn drinks, heals 7", null),
            ("Mira loses 5", null),
            ("Mira takes 5 from Goblin 1", null),
            ("Thorn regains 7", null),
            ("Mira hits Thorn 5", null),
            ("Goblin 1 hits Mira for 5 damage.", ["1 Hurt Goblin 1>Mira 5"]),
            ("Goblin 1 hits Mira for 5hp", ["1 Hurt Goblin 1>Mira 5"]),
            ("Mira heals Thorn 3 hit points", ["1 Healed Mira>Thorn 3"]),
            // No number but a fighter's own: words.
            ("Mira hits Goblin 1", ["1 Text > Mira hits Goblin 1"]),
            ("Goblin 2 takes the ring", ["1 Text > Goblin 2 takes the ring"]),
        ];

        using var _ = new AssertionScope();
        foreach (var (round, said) in table)
        {
            var read = Read($"#fight Ambush\n#fighters Mira, Thorn, Goblin x2\n#round 1\n{round}");
            if (said is null)
            {
                read.Problems.Keys.Should().Equal([3], round);
                continue;
            }

            read.Problems.Should().BeEmpty(round);
            read.Fights[0].Lines.Select(Said).Should().Equal(said, round);
        }
    }

    [Fact]
    public void A_hidden_fighter_and_a_number_stay_with_the_DM()
    {
        var read = Read(
            """
            #fight Ambush
            #fighters Mira, Goblin x3, Night Assassin (hidden), Shade x2 (hidden)
            #round 1
            Night Assassin hits Mira for 4
            Mira misses Night Assassin
            The assassins wait
            A shade moves
            Mira hits Goblin 1 for 7
            Goblin 2 flees to the goblin camp
            The ogre has 12 hit points left
            Goblin 12 arrives
            Shade hits Mira for 1
            The 2nd trap hits Mira for 3
            Something hidden, the night assassin, moves
            """);

        using var _ = new AssertionScope();
        read.Problems.Should().BeEmpty();
        read.Fights[0].Lines.Select(l => l.DmOnly).Should().Equal(
            true, true, true, true, false, false, true, true, true, true, true);
        read.Fights[0].Lines[^1].Text.Should().Be("Something hidden, the night assassin, moves");
    }
}
