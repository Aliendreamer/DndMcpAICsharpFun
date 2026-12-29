using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;

using static DndMcpAICsharpFun.Tests.Cosmere.Heroes.MadeUpRulebook;

namespace DndMcpAICsharpFun.Tests.Cosmere.Heroes;

public sealed class HeroLevelsTests
{
    private static LevelPlan Plan(CosmereSheet sheet, LevelPicks picks) => HeroLevels.Plan(sheet, picks, Book, null);

    private static Dictionary<string, int> Ranks(int climbing, int riddles) => new() { ["Climbing"] = climbing, ["Riddles"] = riddles };

    /// <summary>The whole hero at level 2, its two new ranks not spent: both skills are as high as they may be.</summary>
    private static CosmereSheet Second() => Whole() with { Level = 2, Talents = [.. Whole().Talents, new(Sturdy, 2)] };

    [Fact]
    public void A_level_gives_what_its_row_says_and_is_ready_when_all_is_chosen()
    {
        using var scope = new AssertionScope();
        // Level 3 gives a point, two ranks up to three, a talent, and the ancestry a bonus talent.
        var empty = Plan(Second(), LevelPicks.None);
        empty.Problems.Should().BeEmpty();
        empty.Open.Should().HaveCount(4);

        var whole = new LevelPicks(
            new Dictionary<CosmereAttribute, int> { [CosmereAttribute.Willpower] = 1 }, Ranks(1, 1), [new(Learned, 0), new(Calm, 0)], [], []);
        var ready = Plan(Second(), whole);
        ready.Problems.Should().BeEmpty();
        ready.Open.Should().BeEmpty();
        (ready.After.Level, ready.After.Attributes[CosmereAttribute.Willpower], ready.After.SkillRanks["Climbing"]).Should().Be((3, 3, 3));

        Plan(Second(), whole with { SkillRanks = Ranks(2, 0) }).Problems.Should().NotBeEmpty("three is the highest rank");
        Plan(Second(), whole with { SkillRanks = Ranks(-1, 3) }).Problems.Should().NotBeEmpty("nothing is taken away");
        Plan(Second(), whole with { Talents = [new(Learned, 0), new(Oath, 0)] }).Problems.Should().NotBeEmpty("no Ideal is spoken");
        Plan(Second(), whole with { Talents = [new(Learned, 0)] }).Open.Should().ContainSingle();
    }

    [Fact]
    public void A_point_that_gives_an_expertise_asks_for_it()
    {
        var picks = LevelPicks.None with { Attributes = new Dictionary<CosmereAttribute, int> { [CosmereAttribute.Intellect] = 1 } };
        Plan(Second(), picks).Open.Should().Contain(o => o.Contains("expertise"));
        Plan(Second(), picks with { Expertises = [new(ExpertiseKind.Utility, "Knots")] }).Open.Should().NotContain(o => o.Contains("expertise"));
    }

    [Fact]
    public void A_talent_stands_below_those_that_open_it()
    {
        var hills = TalentTree.All(Book, null).Single(t => t.Name == "Hills");
        using var scope = new AssertionScope();
        hills.Path.Should().Be("Walker");
        // The path's first talent stands on top of its other tree, and has no tree of its own beside it.
        TalentTree.All(Book, null).Should().NotContain(t => t.Name == "Walker");
        hills.Rows.Select(r => string.Join(",", r.Select(t => t.Record.Id).Order())).Should().Equal(
            Walk, string.Join(",", new[] { Guarded, Learned, Oath, Sturdy }.Order()), string.Join(",", new[] { Calm, RoundOne }.Order()), RoundTwo);
        hills.Rows[2].Single(t => t.Record.Id == Calm).After.Should().ContainSingle().Which.Should().BeEquivalentTo([Sturdy, Learned]);
    }

    [Theory]
    [InlineData(CosmereWorld.Stormlight, null)]
    [InlineData(CosmereWorld.Mistborn, 1)]
    [InlineData(CosmereWorld.Mistborn, 2)]
    public void Every_talent_of_the_real_books_stands_in_a_tree_with_nothing_in_a_circle(CosmereWorld world, int? era)
    {
        var book = RealHeroBooks.Rulebook(world);
        var trees = TalentTree.All(book, era);
        var all = trees.SelectMany(t => t.Rows).SelectMany(r => r).Select(t => t.Record.Id).ToList();
        using var scope = new AssertionScope();
        trees.Should().OnlyContain(t => t.Rows.Sum(r => r.Count) == t.Rows.SelectMany(r => r).Select(x => x.Record.Id).Distinct().Count());
        all.Distinct().Should().HaveCount(book.Records.Values.Count(r => r.Kind == HeroRecords.Talent && (era is null || r.Era() is not { } e || e == era)));
        foreach (var (tree, i) in trees.Select((t, i) => (t, i)))
        {
            var above = new HashSet<string>();
            foreach (var row in tree.Rows)
            {
                row.Count(t => t.After.Any(any => !any.Any(above.Contains))).Should().Be(0, "tree {0} has a circle", i);
                above.UnionWith(row.Select(t => t.Record.Id));
            }
        }
    }
}