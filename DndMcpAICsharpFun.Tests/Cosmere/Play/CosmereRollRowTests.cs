using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Cosmere.Play;
using DndMcpAICsharpFun.Tests.Combat.Live;
using DndMcpAICsharpFun.Tests.Cosmere.Heroes;

namespace DndMcpAICsharpFun.Tests.Cosmere.Play;

/// <summary>What a roll in the history offers to a DM, to who rolled it and to the others.</summary>
public sealed class CosmereRollRowTests
{
    private static TestRoll Roll(Edge d20, Edge plot, params int[] faces) => CosmereDice.Roll(
        null, new(0, Stakes: true, D20: d20, Plot: plot), MadeUpRulebook.Play, new ScriptedRandom(faces));

    private static string Text(TestRoll test, bool isDm, bool own)
    {
        var row = CosmereRollRow.Of(test, MadeUpRulebook.Play, isDm, own);
        return string.Join(" | ",
        [
            .. row.Choices.Select(c => $"{c.Die} {c.Place}"),
            .. row.Sides.Select(s => $"{s.Kind}: {s.SpentOn ?? string.Join(",", s.Ways.Select(w => w.Id))}"),
        ]);
    }

    [Fact]
    public void A_roll_offers_only_what_its_reader_may_do()
    {
        // Two faces of the d20 with an advantage (10 kept over 5), the plot die open between a Complication and an Opportunity.
        var open = Roll(Edge.Advantage, Edge.Disadvantage, 5, 10, 1, 4);
        var both = Roll(Edge.None, Edge.None, 20, 1);
        var spent = CosmereDice.Spend(both, TestDie.D20, "cheer")!;
        var spentWithEdge = CosmereDice.Spend(Roll(Edge.Advantage, Edge.None, 20, 5, 3), TestDie.D20, "cheer")!;

        (TestRoll Test, bool Dm, bool Own, string Offers)[] rows =
        [
            (open, true, false, "D20 0 | Plot 0 | Plot 1"),
            (open, false, true, "D20 0"),
            (open, false, false, ""),
            (Roll(Edge.Advantage, Edge.None, 7, 7, 3), true, true, ""),
            (both, true, false, "Opportunity: breathe,cheer | Complication: stumble,rain"),
            (both, false, true, "Opportunity: breathe,cheer | Complication: "),
            (both, false, false, "Opportunity:  | Complication: "),
            (spent, false, true, "Opportunity: Cheer | Complication: "),
            (spentWithEdge, true, true, "Opportunity: Cheer"),
        ];

        using var scope = new AssertionScope();
        foreach (var (test, dm, own, offers) in rows) Text(test, dm, own).Should().Be(offers, "{0}, DM {1}, own {2}", CosmereDice.Text(test), dm, own);
        CosmereRollRow.Of(both, null, isDm: true, own: true).Sides.Should().OnlyContain(s => s.Ways.Count == 0);
    }
}