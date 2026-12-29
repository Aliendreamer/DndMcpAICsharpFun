using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;

using static DndMcpAICsharpFun.Tests.Cosmere.Heroes.MadeUpRulebook;

namespace DndMcpAICsharpFun.Tests.Cosmere.Heroes;

public sealed class SheetCheckTests
{
    // Nine points, three ranks and the path's own, one cultural expertise and one for the point of Intellect.
    private static CosmereSheet Whole() => Hero() with
    {
        Ancestry = HillFolk,
        StartingPath = "Walker",
        SkillRanks = new Dictionary<string, int> { ["Climbing"] = 2, ["Riddles"] = 2 },
        Talents = [new(Walk, 1), new(Sail, 1)],
        Expertises = [new(ExpertiseKind.Cultural, "Islands"), new(ExpertiseKind.Weapon, "Oars")],
    };

    private static CosmereSheet Points(CosmereSheet sheet, CosmereAttribute attribute, int points) =>
        sheet with { Attributes = new Dictionary<CosmereAttribute, int>(sheet.Attributes) { [attribute] = points } };

    private static CosmereSheet Ranks(CosmereSheet sheet, string skill, int ranks) =>
        sheet with { SkillRanks = new Dictionary<string, int>(sheet.SkillRanks) { [skill] = ranks } };

    [Fact]
    public void A_new_hero_is_whole_when_it_spends_exactly_what_the_book_gives()
    {
        using var scope = new AssertionScope();
        static void Is(string what, bool problem, bool open, CosmereSheet sheet)
        {
            var check = SheetCheck.Of(sheet, Book);
            (check.Problems.Count > 0, check.Open.Count > 0).Should().Be((problem, open), $"{what}: {string.Join(" ", check.Problems.Concat(check.Open))}");
        }

        var whole = Whole();
        Is("nothing is missing", false, false, whole);
        Is("one point left", false, true, Points(whole, CosmereAttribute.Willpower, 1));
        Is("one point too many", true, false, Points(whole, CosmereAttribute.Willpower, 3));
        Is("four in one attribute at the start", true, false, Points(Points(whole, CosmereAttribute.Awareness, 4), CosmereAttribute.Speed, 0));
        Is("less than none", true, true, Points(whole, CosmereAttribute.Presence, -1));
        Is("one rank left", false, true, Ranks(whole, "Riddles", 1));
        Is("one rank too many", true, false, Ranks(Ranks(whole, "Climbing", 1), "Riddles", 4));
        Is("a skill above the level's highest rank", true, false, Ranks(Ranks(whole, "Climbing", 1), "Riddles", 3));
        Is("the path's own rank is not taken elsewhere", true, true, whole with
        {
            StartingPath = "Sailor",
            Talents = [new(Sail, 1), new(Walk, 1)],
            SkillRanks = new Dictionary<string, int> { ["Climbing"] = 2 },
        });
        Is("a skill nobody knows", true, false, Ranks(Ranks(whole, "Riddles", 1), "Juggling", 1));
        Is("no ancestry", false, true, whole with { Ancestry = "", Talents = [new(Walk, 1)] });
        Is("the bonus talent is open", false, true, whole with { Talents = [new(Walk, 1)] });
        Is("the path's first talent is missing", true, true, whole with { Talents = [new(Sail, 1), new(SturdyAtSea, 1)] });
        Is("a path nobody starts with", true, false, whole with { StartingPath = "Bell", Talents = [new(Bell, 1), new(Sail, 1)] });
        Is("the bonus comes from a heroic path", true, true, whole with { Talents = [new(Walk, 1), new(Bell, 1)] });
        Is("a talent more than the level gives", true, false, whole with { Talents = [new(Walk, 1), new(Sail, 1), new(Sturdy, 1)] });
        Is("a closed talent", true, false, whole with { Talents = [new(Walk, 1), new(Calm, 1)] });
        Is("an expertise left", false, true, whole with { Expertises = [new(ExpertiseKind.Cultural, "Islands")] });
        Is("two of the player's own instead of a cultural one", true, true, whole with { Expertises = [new(ExpertiseKind.Weapon, "Oars"), new(ExpertiseKind.Weapon, "Nets")] });
        Is("one expertise twice", true, false, whole with { Expertises = [new(ExpertiseKind.Cultural, "Islands"), new(ExpertiseKind.Cultural, "islands")] });
        Is("the ancestry's talent is missing", true, true, whole with { Ancestry = RiverFolk, Talents = [new(Walk, 1), new(Sail, 1)] });
        Is("the ancestry's talent", false, false, whole with { Ancestry = RiverFolk, Talents = [new(Walk, 1), new(RiverSong, 1)] });
    }

    [Fact]
    public void A_later_level_gives_what_its_rows_give()
    {
        // Level 4: one attribute point at 3, two ranks at 2 and 3, a talent at each, and a rank or a talent at 4.
        var grown = Ranks(Points(Whole(), CosmereAttribute.Awareness, 4), "Climbing", 3) with
        {
            Level = 4,
            Talents = [new(Walk, 1), new(Sail, 1), new(Sturdy, 2), new(Calm, 3)],
        };

        using var scope = new AssertionScope();
        SheetCheck.Of(grown, Book).Problems.Should().BeEmpty();
        SheetCheck.Of(grown with { Level = 3 }, Book).Problems.Should().BeEmpty();
        SheetCheck.Of(grown with { Level = 2 }, Book).Problems.Should().NotBeEmpty("the point, the rank and the talent come at level 3");
        var allowed = SheetCheck.Allowed(grown, Book);
        allowed.Should().Be(new HeroAllowance(10, 8, 5, 1, 1, 1));
    }

    [Fact]
    public void Talents_that_only_open_each_other_open_nothing()
    {
        var sheet = Whole() with { Level = 3, Talents = [new(Walk, 1), new(Sail, 1), new(RoundOne, 2), new(RoundTwo, 3)] };

        SheetCheck.Of(sheet, Book).Problems.Should().HaveCount(2);
        SheetCheck.Of(sheet with { Talents = [new(Walk, 1), new(Sail, 1), new(Sturdy, 2), new(RoundOne, 3)] }, Book).Problems.Should().BeEmpty();
    }

    [Fact]
    public void What_a_talent_lets_the_hero_choose_is_asked_for()
    {
        var guarded = Whole() with { Level = 3, Talents = [new(Walk, 1), new(Sail, 1), new(Guarded, 3)] };
        var spark = Whole() with { StartingPath = "Spark", Talents = [new(Spark, 1), new(Walk, 1)], SkillRanks = new Dictionary<string, int> { ["Climbing"] = 2, ["Riddles"] = 1 } };

        using var scope = new AssertionScope();
        SheetCheck.Of(guarded, Book).Problems.Should().ContainSingle("nobody ticked that the GM agrees");
        SheetCheck.Of(guarded with { Talents = [new(Walk, 1), new(Sail, 1), new(Guarded, 3, AgreedByGm: true)] }, Book).Problems.Should().BeEmpty();

        SheetCheck.Of(spark, Book).Should().Match<SheetAnswer>(a => a.Problems.Count == 0 && a.Open.Count == 1, "its power is not chosen");
        SheetCheck.Of(spark with { Powers = [new("Fire")] }, Book).Should().Match<SheetAnswer>(a => a.Problems.Count == 0 && a.Open.Count == 0);
        SheetCheck.Of(spark with { Powers = [new("Fire"), new("Frost")] }, Book).Problems.Should().NotBeEmpty("it has one power");
        SheetCheck.Of(Whole() with { Powers = [new("Fire")] }, Book).Problems.Should().NotBeEmpty("nothing gave it a power");
    }
}