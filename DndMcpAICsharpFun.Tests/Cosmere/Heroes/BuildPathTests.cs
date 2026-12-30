using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;

using static DndMcpAICsharpFun.Tests.Cosmere.Heroes.MadeUpRulebook;

namespace DndMcpAICsharpFun.Tests.Cosmere.Heroes;

public sealed class BuildPathTests
{
    private static BuildPlan Plan(params string[] marked) => BuildPath.Of(Whole() with { Marked = marked }, Book, null);

    private static string Text(BuildPlan plan) => string.Join(" | ", plan.Levels.Select(l =>
        $"{l.Level}: {string.Join(", ", l.Ranks.Select(r => $"{r.Key} {r.Value}").Concat(l.Talents.Select(t => t.Record.Id + (t.Marked ? "" : " first"))))}"));

    [Fact]
    public void A_marked_talent_waits_for_what_opens_it_and_for_the_level_that_allows_the_rank()
    {
        var plan = Plan(Calm);
        using var scope = new AssertionScope();
        Text(plan).Should().Be($"2: {Sturdy} first | 3: Climbing 3, {Calm}");
        plan.Problems.Should().BeEmpty();
    }

    [Fact]
    public void A_condition_on_an_attribute_is_met_by_its_points_and_the_plan_raises_them()
    {
        using var scope = new AssertionScope();
        Text(Plan(Steady)).Should().Be($"3: Willpower 3, {Steady}");
        var strong = Whole() with { Attributes = new Dictionary<CosmereAttribute, int> { [CosmereAttribute.Willpower] = 3 } };
        new TalentRules(strong, Book).Judge(Book.Records[Steady]).Free.Should().BeTrue();
        new TalentRules(Whole(), Book).Judge(Book.Records[Steady]).Free.Should().BeFalse();
    }

    [Fact]
    public void Each_level_gives_only_its_own_talents_and_a_marked_one_is_the_first_choice_to_open_another()
    {
        // Level 2 gives one, level 3 one and the ancestry's bonus, level 4 a rank or a talent.
        var plan = Plan(Calm, Learned, Guarded, RoundOne);
        using var scope = new AssertionScope();
        plan.Levels.Select(l => (l.Level, l.Talents.Count)).Should().Equal((2, 1), (3, 2), (4, 1), (5, 1));
        plan.Levels[0].Talents[0].Record.Id.Should().Be(Learned);
        plan.Levels.SelectMany(l => l.Talents).Where(t => !t.Marked).Select(t => t.Record.Id).Should().Equal(Sturdy);
        plan.Levels.SelectMany(l => l.Talents).Single(t => t.Record.Id == RoundOne).Earliest.Should().Be(3, "alone it needs one talent before it");
    }

    [Fact]
    public void What_only_the_story_gives_is_named_and_not_taken_for_granted()
    {
        using var scope = new AssertionScope();
        (string Marked, string Waits)[] rows = [(Oath, "Ideal 1"), (Guarded, "Have a dog"), (Ember, "Fire power")];
        foreach (var (marked, waits) in rows)
        {
            var talent = Plan(marked).Levels.SelectMany(l => l.Talents).Single(t => t.Marked);
            talent.Waits.Should().Contain(waits, marked);
        }

        Plan(Sturdy).Levels[0].Talents[0].Waits.Should().BeEmpty();
    }

    [Fact]
    public void Two_that_exclude_each_other_are_both_named_and_the_rest_is_still_planned()
    {
        var plan = Plan(Spark, Bell, Sturdy);
        using var scope = new AssertionScope();
        plan.Problems.Should().ContainSingle().Which.Should().Contain("Spark").And.Contain("Bell");
        plan.Levels.SelectMany(l => l.Talents).Select(t => t.Record.Id).Should().Equal(Spark, Sturdy);
    }

    [Fact]
    public void A_talent_of_another_ancestry_is_never_had_and_a_taken_one_needs_no_plan()
    {
        using var scope = new AssertionScope();
        Plan(RiverSong).Problems.Should().ContainSingle();
        Plan(RiverSong).Levels.Should().BeEmpty();
        var taken = Plan(Walk);
        (taken.Levels.Count, taken.Problems.Count).Should().Be((0, 0));
    }

    /// <summary>The page works the plan out at every mark, so many marks that exclude each other must not hold it up.</summary>
    [Fact]
    public void Only_as_many_marks_as_can_be_saved_are_planned_and_the_worst_of_them_quickly()
    {
        var book = RealHeroBooks.Rulebook(CosmereWorld.Mistborn);
        var path = book.Rules.Paths.First(p => p is { CanStart: true, Kind: PathKind.Heroic });
        var sheet = new CosmereSheet { StartingPath = path.Name, Talents = [new(path.KeyTalent, 1)] };
        // One of each tree in turn, those of the paths that exclude each other first.
        var marks = TalentTree.All(book, 2).OrderBy(t => book.Rules.Paths.Any(p => p.Kind == PathKind.Heroic && p.Trees.Contains(t.Name)))
            .Select(t => t.Rows[^1][^1].Record.Id).Distinct().ToList();
        marks.Count.Should().BeGreaterThan(HeroEditRules.MostMarked);

        var clock = System.Diagnostics.Stopwatch.StartNew();
        var plan = BuildPath.Of(sheet with { Marked = marks }, book, 2);
        var took = clock.Elapsed;

        using var scope = new AssertionScope();
        var names = marks.Skip(HeroEditRules.MostMarked).Select(id => book.Records[id]).ToList();
        plan.Levels.SelectMany(l => l.Talents).Where(t => t.Marked).Select(t => t.Record.Id).Should().NotIntersectWith(names.Select(n => n.Id));
        took.Should().BeLessThan(TimeSpan.FromSeconds(2));
    }

    /// <summary>Every talent of the real books, marked alone: the plan's end is a sheet the book allows, or the talent
    /// belongs to another ancestry.</summary>
    [Theory]
    [InlineData(CosmereWorld.Stormlight, null)]
    [InlineData(CosmereWorld.Mistborn, 1)]
    [InlineData(CosmereWorld.Mistborn, 2)]
    public void With_the_real_books_every_talent_has_a_way_that_the_book_allows(CosmereWorld world, int? era)
    {
        var book = RealHeroBooks.Rulebook(world);
        var path = book.Rules.Paths.First(p => p is { CanStart: true, Kind: PathKind.Heroic });
        bool InEra(CosmereRecord r) => era is null || r.Era() is not { } its || its == era;
        // A talent of an ancestry the era doesn't have is nobody's.
        var talents = book.Records.Values.Where(r => r.Kind == HeroRecords.Talent && InEra(r)
            && book.Rules.Ancestries.All(a => a.Tree != r.Tree() || InEra(book.Records[a.Record]))).ToList();
        List<string> without = [], wrong = [];
        for (var i = 0; i < talents.Count; i++)
        {
            var talent = talents[i];
            var ways = book.Rules.Ancestries.Where(a => InEra(book.Records[a.Record])).Select(a =>
            {
                var sheet = new CosmereSheet
                {
                    Ancestry = a.Record,
                    StartingPath = path.Name,
                    Talents = [.. a.Talents.Append(path.KeyTalent).Select(t => new TakenTalent(t, 1))],
                    Marked = [talent.Id],
                };
                return (Sheet: sheet, Plan: BuildPath.Of(sheet, book, era));
            }).Where(w => w.Plan.Problems.Count == 0).Take(1).ToList();
            // The place in the book, not the name: no name of a book goes into a log.
            if (ways.Count == 0) without.Add($"{i}");
            foreach (var (sheet, plan) in ways)
            {
                var before = SheetCheck.Of(sheet, book, era).Problems;
                var agreed = plan.After with { Talents = [.. plan.After.Talents.Select(t => t with { AgreedByGm = true })] };
                if (SheetCheck.Of(agreed, book, era).Problems.Except(before).Any()) wrong.Add($"{i}");
            }
        }

        using var scope = new AssertionScope();
        string.Join(",", without).Should().BeEmpty();
        string.Join(",", wrong.Distinct()).Should().BeEmpty();
    }
}