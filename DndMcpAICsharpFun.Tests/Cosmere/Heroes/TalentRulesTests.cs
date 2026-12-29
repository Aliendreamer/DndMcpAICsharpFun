using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;

using static DndMcpAICsharpFun.Tests.Cosmere.Heroes.MadeUpRulebook;

namespace DndMcpAICsharpFun.Tests.Cosmere.Heroes;

public sealed class TalentRulesTests
{
    private static TalentAnswer Judge(string talent, CosmereSheet sheet) => new TalentRules(sheet, Book).Judge(Book.Records[talent]);

    private static CosmereSheet Ranked(CosmereSheet sheet, string skill, int ranks) =>
        sheet with { SkillRanks = new Dictionary<string, int> { [skill] = ranks } };

    [Fact]
    public void A_talent_opens_when_every_condition_is_met()
    {
        using var scope = new AssertionScope();
        static void Is(string what, bool free, string talent, CosmereSheet sheet) => Judge(talent, sheet).Free.Should().Be(free, what);

        Is("a key talent is open to everyone", true, Sail, Hero(2, Walk));
        Is("a deeper one asks for a linked talent", false, Sturdy, Hero(2, Sail));
        Is("and opens with it", true, Sturdy, Hero(2, Walk));
        Is("one of several links is enough, the rank is missing", false, Calm, Hero(3, Walk, Sturdy));
        Is("link and rank", true, Calm, Ranked(Hero(3, Walk, Sturdy), "Climbing", 3));
        Is("either of two skills", true, Learned, Ranked(Hero(2, Walk), "Riddles", 1));
        Is("neither of two skills", false, Learned, Hero(2, Walk));
        Is("too low a level", false, Guarded, Hero(2, Walk));
        Is("an Ideal not spoken", false, Oath, Hero(2, Walk));
        Is("an Ideal spoken", true, Oath, Hero(2, Walk) with { Ideals = 1 });
        Is("another ancestry", false, RiverSong, Hero(2, Walk) with { Ancestry = HillFolk });
        Is("its own ancestry", true, RiverSong, Hero(2, Walk) with { Ancestry = RiverFolk });
        Is("a second path of a kind that allows one", false, Bell, Hero(2, Spark));
        Is("the first one", true, Bell, Hero(2, Walk));

        var ofTheSecondEra = Record("talent.late", HeroRecords.Talent, """{"era":2}""");
        new TalentRules(Hero(), Book, era: 1).Judge(ofTheSecondEra).Free.Should().BeFalse("it belongs to another era");
        new TalentRules(Hero(), Book, era: 2).Judge(ofTheSecondEra).Free.Should().BeTrue("it belongs to this one");

        var guarded = Judge(Guarded, Hero(3, Walk));
        guarded.Free.Should().BeTrue();
        guarded.AskGm.Should().Equal("Have a dog");
    }

    [Fact]
    public void A_talent_of_the_same_name_counts_in_every_path_and_is_not_taken_twice()
    {
        using var scope = new AssertionScope();
        Judge(SturdyAtSea, Hero(3, Walk, Sturdy, Sail)).Should().Match<TalentAnswer>(a => a.Taken && !a.Free);
        // Sturdy came from the sea; what follows it in the hills opens once the hero is on the hills' path.
        Judge(Calm, Ranked(Hero(3, Sail, SturdyAtSea), "Climbing", 3)).Free.Should().BeFalse();
        Judge(Calm, Ranked(Hero(3, Sail, SturdyAtSea, Walk), "Climbing", 3)).Free.Should().BeTrue();
    }

    [Fact]
    public void A_power_opens_its_talents_when_its_goal_is_reached()
    {
        var chosen = Hero(2, Spark) with { Powers = [new("Fire")] };
        var trained = chosen with { Powers = [new("Fire", Full: true)] };

        using var scope = new AssertionScope();
        Judge(Ember, Hero(2, Spark) with { Powers = [new("Frost", Full: true)] }).Free.Should().BeFalse("it has another power");
        Judge(Ember, chosen).Free.Should().BeFalse("the goal is open");
        Judge(Sparkle, chosen).Free.Should().BeFalse("a goal comes before the later talents of its tree");
        Judge(Ember, trained).Free.Should().BeTrue();
        Judge(Sparkle, trained).Free.Should().BeTrue();
        Judge(Ember, Hero(2, Walk) with { Powers = [new("Fire", Full: true)] }).Free.Should().BeFalse("nothing gave it a power");
    }

    [Fact]
    public void Studied_ranks_open_no_talent()
    {
        var studied = Hero(2, Walk, Learned) with { StudiedSkills = ["Riddles"], Talents = [new(Walk, 1)] };
        var withStudy = studied with { Talents = [new(Walk, 1), new(Guarded, 1)] };

        CosmereSheetRules.Work(Hero(2, Walk, Learned) with { StudiedSkills = ["Riddles"] }, Book).Skills
            .Single(s => s.Name == "Riddles").Should().Match<WorkedSkill>(s => s.Ranks == 1 && s.OwnRanks == 0);
        Judge(Learned, withStudy).Free.Should().BeFalse();
    }
}