using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Pages.Cosmere;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;

using static DndMcpAICsharpFun.Tests.Cosmere.Heroes.MadeUpRulebook;

namespace DndMcpAICsharpFun.Tests.Cosmere.Heroes;

public sealed class LevelUpModelTests
{
    private static CosmereSheet Second() => Whole() with { Level = 2, Talents = [.. Whole().Talents, new(Sturdy, 2)] };

    [Fact]
    public void Picks_stay_within_the_level_and_never_go_below_what_the_hero_had()
    {
        var model = new LevelUpModel(Second(), Book, null);
        using var scope = new AssertionScope();
        (model.PointsLeft, model.RanksLeft).Should().Be((1, 2));

        model.SetPoints(CosmereAttribute.Strength, 9);
        model.Plan.After.Attributes[CosmereAttribute.Strength].Should().Be(3);
        model.SetPoints(CosmereAttribute.Speed, 2);
        model.Plan.After.Attributes[CosmereAttribute.Speed].Should().Be(1, "no point is left");
        model.SetPoints(CosmereAttribute.Strength, 0);
        model.Plan.After.Attributes[CosmereAttribute.Strength].Should().Be(2, "the hero had them");

        model.SetRanks("Climbing", 9);
        model.Plan.After.SkillRanks["Climbing"].Should().Be(3, "three is the highest rank");
        model.RanksLeft.Should().Be(1);
    }

    [Fact]
    public void A_talent_opens_with_the_picks_before_it_and_a_closed_one_is_not_taken()
    {
        var model = new LevelUpModel(Second(), Book, null);
        using var scope = new AssertionScope();
        model.Toggle(Calm);
        model.Talents.Should().BeEmpty("Climbing 3 is missing");
        model.SetRanks("Climbing", 3);
        model.Toggle(Calm);
        model.Has(Calm).Should().BeTrue();

        model.Toggle(Guarded);
        model.AskGm.Should().ContainSingle().Which.Agreed.Should().BeFalse();
        model.Plan.Problems.Should().ContainSingle("the GM hasn't agreed");
        model.SetAgreed(Guarded, true);
        model.Plan.Problems.Should().BeEmpty();

        model.SetRanks("Climbing", 2);
        model.Plan.Problems.Should().ContainSingle("what opened the talent is gone");
    }

    [Fact]
    public void A_talents_expertise_is_of_the_kind_the_player_picked()
    {
        var book = Book with
        {
            Rules = Book.Rules with
            {
                Effects = [.. Book.Rules.Effects, new([Sturdy], "", Expertises: [new([ExpertiseKind.Utility, ExpertiseKind.Weapon])])],
            },
        };
        var model = new LevelUpModel(Whole(), book, null);
        model.Toggle(Sturdy);

        model.SetTalentExpertise(model.TalentExpertises.Single(), ExpertiseKind.Weapon, "Nets");

        model.Plan.After.Talents.Single(t => t.Id == Sturdy).Expertises.Should().Equal(new CosmereExpertise(ExpertiseKind.Weapon, "Nets"));
    }

    [Fact]
    public void Where_the_table_gives_either_a_rank_or_a_talent_one_takes_the_others_place()
    {
        var sheet = Second() with
        {
            Level = 3,
            Attributes = new Dictionary<CosmereAttribute, int>(Second().Attributes) { [CosmereAttribute.Willpower] = 3 },
            SkillRanks = new Dictionary<string, int> { ["Climbing"] = 3, ["Riddles"] = 2 },
            Talents = [.. Second().Talents, new(Learned, 3), new(Calm, 3)],
        };
        var model = new LevelUpModel(sheet, Book, null);
        using var scope = new AssertionScope();
        model.RanksLeft.Should().Be(1);
        model.Toggle(RoundOne);
        model.RanksLeft.Should().Be(0);
        model.SetRanks("Riddles", 3);
        model.Plan.After.SkillRanks["Riddles"].Should().Be(2);
        model.Plan.Problems.Should().BeEmpty();
        model.Toggle(RoundOne);
        model.SetRanks("Riddles", 3);
        model.Plan.After.SkillRanks["Riddles"].Should().Be(3);
    }

    /// <summary>With the first things that fit, a hero of each path gets through ten levels: no level asks for something
    /// the page can't give.</summary>
    [Theory]
    [InlineData(CosmereWorld.Stormlight, null)]
    [InlineData(CosmereWorld.Mistborn, 1)]
    [InlineData(CosmereWorld.Mistborn, 2)]
    public void With_the_real_books_a_hero_of_every_path_gets_through_the_first_levels(CosmereWorld world, int? era)
    {
        var book = RealHeroBooks.Rulebook(world);
        using var scope = new AssertionScope();
        foreach (var (path, p) in book.Rules.Paths.Where(x => x.CanStart && (era is null || book.Records[x.KeyTalent].Era() is not { } its || its == era)).Select((x, i) => (x, i)))
        {
            var sheet = new CosmereSheet { StartingPath = path.Name, Talents = [new(path.KeyTalent, 1)] };
            for (var level = 2; level <= 10; level++)
            {
                var model = new LevelUpModel(sheet, book, era);
                foreach (var attribute in Enum.GetValues<CosmereAttribute>()) model.SetPoints(attribute, 5);
                foreach (var skill in model.Skills.ToList()) model.SetRanks(skill.Name, model.Plan.Row.HighestRank);
                foreach (var talent in book.Records.Values.Where(r => r.Kind == HeroRecords.Talent))
                {
                    if (model.Plan.Open.All(o => !o.Contains("talent"))) break;
                    if (!model.Judge(talent).Free) continue;
                    model.Toggle(talent.Id);
                    if (model.Plan.Problems.Any(x => x.Contains("no talent is left"))) model.Toggle(talent.Id);
                }

                foreach (var ask in model.AskGm.ToList()) model.SetAgreed(ask.Talent, true);
                foreach (var choice in model.TalentExpertises.ToList()) model.SetTalentExpertise(choice, choice.Gain.Kinds[0], choice.Gain.Of?[0] ?? $"Made up {level} {choice.Index}");
                while (model.Powers.FirstOrDefault(x => x.Chosen is null) is { } power) model.SetPower(power, power.From.First(f => !model.Plan.After.Powers.Any(o => o.Name == f)));
                for (var i = 0; model.ExpertisesLeft > 0 && i < 5; i++) model.AddExpertise(ExpertiseKind.Utility, $"Own {level} {i}");
                (model.Plan.Problems.Count, model.Plan.Open.Count).Should().Be((0, 0), "path {0}, level {1}", p, level);
                sheet = model.Plan.After;
            }
        }
    }
}