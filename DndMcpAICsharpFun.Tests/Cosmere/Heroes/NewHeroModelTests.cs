using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Pages.Cosmere;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;

using static DndMcpAICsharpFun.Tests.Cosmere.Heroes.MadeUpRulebook;

namespace DndMcpAICsharpFun.Tests.Cosmere.Heroes;

public sealed class NewHeroModelTests
{
    private static NewHeroModel Model(int? era = null) => new(Book, era);

    [Fact]
    public void Every_step_taken_makes_a_whole_hero()
    {
        var model = Model();
        model.SetAncestry(HillFolk);
        model.SetPath("Walker");
        model.SetBonus(Sail);
        foreach (var (attribute, points) in Hero().Attributes) model.SetPoints(attribute, points);
        model.SetRanks("Climbing", 2);
        model.SetRanks("Riddles", 2);
        model.SetKit(TravelKit);
        model.AddWeapon(Oar);
        model.AddExpertise(ExpertiseKind.Cultural, "Islands").Should().BeTrue();
        model.AddExpertise(ExpertiseKind.Weapon, " Oars ").Should().BeTrue();
        model.AddExpertise(ExpertiseKind.Weapon, "oars").Should().BeFalse("it is there already");
        model.SetStory(" See the sea ", "", "Find a boat\n\n Learn to swim ", "");

        using var scope = new AssertionScope();
        model.Answer.Problems.Should().BeEmpty();
        model.Answer.Open.Should().BeEmpty();
        model.Sheet.Should().BeEquivalentTo(Whole() with
        {
            Kit = TravelKit,
            Equipment = [new("Oar", RecordId: Oar)],
            Expertises = [new(ExpertiseKind.Utility, "Knots"), .. Whole().Expertises],
            Purpose = "See the sea",
            Goals = [new("Find a boat", 0), new("Learn to swim", 0)],
        });
        model.SetKit(null);
        model.Sheet.Expertises.Select(e => e.Name).Should().Equal(["Islands", "Oars"], "what the kit gave goes with it");
    }

    [Fact]
    public void Points_and_ranks_stop_at_what_the_book_gives()
    {
        var model = Model();
        model.SetPath("Walker");
        using var scope = new AssertionScope();

        model.SetPoints(CosmereAttribute.Strength, 9);
        model.Points(CosmereAttribute.Strength).Should().Be(3);
        model.SetPoints(CosmereAttribute.Speed, 3);
        model.SetPoints(CosmereAttribute.Intellect, 3);
        model.SetPoints(CosmereAttribute.Presence, 1);
        model.Points(CosmereAttribute.Presence).Should().Be(0, "nothing is left");

        model.Ranks("Climbing").Should().Be(1, "the path gives it");
        model.SetRanks("Climbing", 0);
        model.Ranks("Climbing").Should().Be(1);
        model.SetRanks("Climbing", 5);
        model.Ranks("Climbing").Should().Be(2);
        model.SetPath("Sailor");
        (model.Ranks("Climbing"), model.Ranks("Riddles"), model.RanksLeft).Should().Be((1, 1, 2));
    }

    [Fact]
    public void A_change_takes_away_what_no_longer_fits()
    {
        var model = Model();
        model.SetAncestry(HillFolk);
        model.SetPath("Walker");
        model.SetBonus(Sturdy);
        using var scope = new AssertionScope();

        model.BonusTalents.Select(t => t.Id).Should().Contain([Sail, Sturdy]).And.NotContain([Walk, Calm, Guarded, Spark, RiverSong]);
        model.SetPath("Sailor");
        model.Sheet.Talents.Select(t => t.Id).Should().Equal([Sail], "the bonus talent followed the other path");

        model.SetPath("Spark");
        model.SetPower(model.Powers.Should().ContainSingle().Which, "Fire");
        model.Sheet.Powers.Should().Equal(new CosmerePower("Fire"));
        model.SetPath("Walker");
        (model.Sheet.Powers.Count, model.Powers.Count).Should().Be((0, 0));

        model.SetBonus(Sail);
        model.SetAncestry(RiverFolk);
        model.Sheet.Talents.Select(t => t.Id).Should().Equal(Walk, RiverSong);
        model.BonusTalents.Should().BeEmpty("this ancestry gives none at level 1");
    }

    [Theory]
    [InlineData(CosmereWorld.Stormlight, null)]
    [InlineData(CosmereWorld.Mistborn, 1)]
    [InlineData(CosmereWorld.Mistborn, 2)]
    public void With_the_real_books_every_ancestry_and_open_path_can_be_finished(CosmereWorld world, int? era)
    {
        var book = RealHeroBooks.Rulebook(world);
        using var scope = new AssertionScope();
        foreach (var (ancestry, a) in new NewHeroModel(book, era).Ancestries.Select((x, i) => (x, i)))
        {
            var first = new NewHeroModel(book, era);
            first.SetAncestry(ancestry.Id);
            foreach (var (path, p) in first.Paths.Where(x => x.Closed.Count == 0).Select((x, i) => (x, i)))
            {
                var model = new NewHeroModel(book, era);
                model.SetAncestry(ancestry.Id);
                model.SetPath(path.Id);
                if (model.Ancestry!.Gifts is [var gift, ..]) model.SetGift(gift.Id);
                if (model.BonusTalents.Count > 0) model.SetBonus(model.BonusTalents[0].Id);
                foreach (var attribute in Enum.GetValues<CosmereAttribute>()) model.SetPoints(attribute, 2);
                foreach (var skill in book.Skills) model.SetRanks(skill.Name, 2);
                while (model.Powers.FirstOrDefault(x => x.Chosen is null) is { } power) model.SetPower(power, power.From[0]);
                foreach (var choice in model.TalentExpertises) model.SetTalentExpertise(choice, choice.Gain.Kinds[0], choice.Gain.Of?[0] ?? "Made up " + choice.Index);
                model.SetAgreed(true);
                for (var i = 0; model.Answer.Open.Count > 0 && i < 8; i++) model.AddExpertise(i < 2 ? ExpertiseKind.Cultural : ExpertiseKind.Utility, "Own " + i);
                model.Answer.Problems.Concat(model.Answer.Open).Should().HaveCount(0, "ancestry {0}, path {1}", a, p);
            }
        }
    }
}