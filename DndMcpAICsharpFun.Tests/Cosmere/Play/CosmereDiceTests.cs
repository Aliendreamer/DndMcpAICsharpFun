using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Cosmere.Play;
using DndMcpAICsharpFun.Tests.Combat.Live;
using DndMcpAICsharpFun.Tests.Cosmere.Heroes;

namespace DndMcpAICsharpFun.Tests.Cosmere.Play;

/// <summary>The made-up plot die has a Complication with 1 on its first face, one with 3 on its second, a blank and an Opportunity.
/// A d20 gives an Opportunity from 19 and a Complication up to 2.</summary>
public sealed class CosmereDiceTests
{
    private static TestRoll Roll(TestPool pool, params int[] faces) =>
        CosmereDice.Roll("Climbing", pool, MadeUpRulebook.Play, new ScriptedRandom(faces));

    private static string Sides(TestRoll test) => string.Join(", ", test.Sides.Select(s => $"{s.Die} {s.Kind}"));

    [Fact]
    public void A_test_adds_up_and_says_its_opportunities_and_complications()
    {
        (TestPool Pool, int[] Faces, int? Total, string Sides)[] rows =
        [
            (new(4), [10], 14, ""),
            (new(4, Bonus: -1, Penalty: 2), [10], 11, ""),
            (new(1, Penalty: 5), [3], 0, ""),
            (new(4), [19], 23, "D20 Opportunity"),
            (new(4), [2], 6, "D20 Complication"),
            (new(4, MoreOpportunity: 2, MoreComplication: 1), [17], 21, "D20 Opportunity"),
            (new(4, MoreOpportunity: 2, MoreComplication: 1), [3], 7, "D20 Complication"),
            (new(4, Stakes: true), [10, 3], 14, ""),
            (new(4, Stakes: true), [10, 2], 17, "Plot Complication"),
            (new(4, Stakes: true), [20, 4], 24, "D20 Opportunity, Plot Opportunity"),
            (new(4, D20: Edge.Advantage), [5, 12], 16, ""),
            (new(4, D20: Edge.Disadvantage), [5, 12], 9, ""),
            // Without the plot die an advantage on it means nothing.
            (new(4, Plot: Edge.Advantage), [10], 14, ""),
            // Two faces that do the same leave nothing to choose.
            (new(4, Stakes: true, Plot: Edge.Advantage), [10, 4, 4], 14, "Plot Opportunity"),
            (new(4, Stakes: true, Plot: Edge.Advantage), [10, 2, 4], null, ""),
            (new(4, Stakes: true, Plot: Edge.Disadvantage), [20, 1, 2], null, "D20 Opportunity"),
        ];

        using var scope = new AssertionScope();
        foreach (var (pool, faces, total, sides) in rows)
        {
            var test = Roll(pool, faces);
            (test.Total, Sides(test)).Should().Be((total, sides), "{0} with {1}", pool, string.Join(",", faces));
        }
    }

    [Fact]
    public void Another_face_can_be_kept_until_something_is_spent()
    {
        var open = Roll(new(4, Stakes: true, D20: Edge.Advantage, Plot: Edge.Advantage), 5, 19, 2, 4);

        using var scope = new AssertionScope();
        CosmereDice.Spend(open, TestDie.Plot, "x").Should().BeNull("nobody knows yet what it is");
        var kept = CosmereDice.Keep(open, TestDie.Plot, 0)!;
        (kept.Total, Sides(kept)).Should().Be((26, "D20 Opportunity, Plot Complication"));
        CosmereDice.Keep(kept, TestDie.D20, 0)!.Total.Should().Be(12);
        CosmereDice.Keep(kept, TestDie.Plot, 2).Should().BeNull();
        CosmereDice.Keep(Roll(new(4), 10), TestDie.Plot, 0).Should().BeNull("there was no plot die");

        var spent = CosmereDice.Spend(kept, TestDie.Plot, "stumble")!;
        CosmereDice.Spend(spent, TestDie.Plot, "rain").Should().BeNull("it is spent already");
        CosmereDice.Keep(spent, TestDie.D20, 0).Should().BeNull("what was spent would be gone");
        CosmereDice.Spend(spent, TestDie.D20, "cheer")!.Spent.Should().HaveCount(2);
    }

    [Fact]
    public void The_log_gives_back_the_same_test()
    {
        var test = CosmereDice.Spend(Roll(new(4, Bonus: 1, Stakes: true, Plot: Edge.Disadvantage), 20, 4, 4), TestDie.D20, "cheer")!;

        var read = JsonSerializer.Deserialize<TestRoll>(JsonSerializer.Serialize(test))!;

        (read.Total, Sides(read), read.Spent!.Single().Id, CosmereDice.Text(read))
            .Should().Be((test.Total, Sides(test), "cheer", CosmereDice.Text(test)));
    }
}