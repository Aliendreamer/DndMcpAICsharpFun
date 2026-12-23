using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Tests.PopularBuilds;

namespace DndMcpAICsharpFun.Tests.LevelUp;

/// <summary>The class-specific picks: the ones a subclass gives by its optionalfeatureProgression, and picks the hero
/// already has.</summary>
public sealed class LevelUpChoiceRulesTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    // The progression as 5etools class-fighter.json has it for the Battle Master.
    private const string BattleMaster =
        """{"className":"Fighter","optionalfeatureProgression":[{"name":"Maneuvers","featureType":["MV:B"],"progression":{"3":3,"7":5,"10":7,"15":9}}]}""";

    private static readonly IReadOnlyList<CitedOption> Maneuvers =
        [.. new[] { "Parry", "Rally", "Riposte", "Trip Attack", "Ambush", "Brace" }.Select(n => new CitedOption(n, n, "PHB"))];

    private static SubclassFields Sub(string json) => JsonSerializer.Deserialize<SubclassFields>(json)!;

    private static (LevelUpEngine Engine, MulticlassEngineTests.FakeClassData Data) Engine()
    {
        var data = new MulticlassEngineTests.FakeClassData();
        data.Subclasses["Battle Master"] = Sub(BattleMaster);
        data.Options[ChoiceListKind.Subclass] = [new("sub.bm", "Battle Master", "PHB"), new("sub.champion", "Champion", "PHB")];
        data.Options[ChoiceListKind.Maneuver] = Maneuvers;
        return (new LevelUpEngine(data, new LevelUpPlanner()), data);
    }

    private static CharacterSheet Sheet(string cls, string subclass, int level, params string[] features)
    {
        var s = new CharacterSheet { Strength = 15, Dexterity = 14, Constitution = 14, Intelligence = 10, Wisdom = 10, Charisma = 16 };
        s.SetSingleClass(cls, subclass, level);
        s.Features = [.. features.Select(n => new CharacterFeature { Name = n, Description = "earlier" })];
        // An imported hero levels up from a copy of its sheet, as HeroLevelUpService prepares it.
        s.Baseline = JsonSerializer.Deserialize<CharacterSheet>(JsonSerializer.Serialize(s));
        return s;
    }

    private static LevelStep Step(string cls, params (string Key, string Value)[] choices)
    {
        var step = new LevelStep { Class = cls };
        foreach (var (k, v) in choices) step.Choices[k] = v;
        return step;
    }

    private static CharacterSheet NewBard() => new()
    {
        BaseScores = new AbilityScores(10, 14, 14, 10, 10, 15),
        Origin = new HeroOrigin { Species = "Human", Background = "Soldier", Skills = ["Athletics"] },
    };

    // The books write a Bard's class skills as {"any": 3}, where the other classes list theirs.
    [Theory]
    [InlineData(DndVersion.Edition2014)]
    [InlineData(DndVersion.Edition2024)]
    public async Task ANewBard_PicksThreeOfAllSkills(DndVersion edition)
    {
        var engine = Engine().Engine;

        var plan = await engine.PlanStepAsync(NewBard(), "Bard", edition, Ct);

        var choice = plan.Choices.Should().ContainSingle(c => c.Key == "skills").Subject;
        choice.Count.Should().Be(3);
        choice.FreeText.Should().BeFalse();
        choice.Options.Select(o => o.Name).Should().Equal(RetrievalOriginData.AllSkills);
        choice.Taken.Should().Equal("Athletics");

        var result = await engine.ApplyStepAsync(
            NewBard(), Step("Bard", ("skills", "Sleight of Hand,Performance,Stealth")), edition, Ct);
        result.Sheet.SkillProficiencies.Should().Contain(["Sleight of Hand", "Performance", "Stealth"]);
    }

    [Fact]
    public async Task ABardSavedBeforeItsSkillsWereAsked_StillReplays_WithThePickOpen()
    {
        var sheet = NewBard();
        sheet.LevelHistory.Add(new LevelStep { Level = 1, Class = "Bard" });

        var result = await Engine().Engine.ReplayAsync(sheet, DndVersion.Edition2014, Ct);

        result.Pending.Should().Contain(new PendingChoice(1, "skills"));
        result.Dropped.Should().BeEmpty();
        result.Sheet.Classes.Should().ContainSingle(c => c.Class == "Bard" && c.Level == 1);
    }

    [Fact]
    public async Task BattleMaster_PickedInThisStep_AsksForThreeManeuvers()
    {
        var plan = await Engine().Engine.PlanStepAsync(
            Sheet("Fighter", "", 2), "Fighter", DndVersion.Edition2014, Ct, chosenSubclass: "Battle Master");

        var choice = plan.Choices.Should().ContainSingle(c => c.Key == "maneuvers").Subject;
        choice.Count.Should().Be(3);
        choice.Options.Should().HaveCount(6);
    }

    [Theory]
    [InlineData(6, 2)]  // level 7: 5 known in total
    [InlineData(9, 2)]  // level 10: 7
    [InlineData(14, 2)] // level 15: 9
    public async Task BattleMaster_LaterLevels_AskForTheDifference(int level, int count)
    {
        var plan = await Engine().Engine.PlanStepAsync(
            Sheet("Fighter", "Battle Master", level), "Fighter", DndVersion.Edition2014, Ct);

        plan.Choices.Single(c => c.Key == "maneuvers").Count.Should().Be(count);
    }

    [Fact]
    public async Task BattleMaster_ALevelWithNoNewManeuver_AsksNothing()
    {
        var plan = await Engine().Engine.PlanStepAsync(
            Sheet("Fighter", "Battle Master", 3), "Fighter", DndVersion.Edition2014, Ct);

        plan.Choices.Should().NotContain(c => c.Key == "maneuvers");
    }

    private const string NotOnFile =
        "The number of maneuvers for Battle Master is not on file; none are asked for.";

    [Theory]
    [InlineData("phb14", DndVersion.Edition2014)]
    [InlineData("phb24", DndVersion.Edition2024)]
    public async Task ABattleMasterFromTheBooks_AsksForTheBooksManeuvers_AndIsRefusedWithoutThem(string book, DndVersion edition)
    {
        var (engine, data) = Engine();
        data.Subclasses["Battle Master"] = CanonicalBooks.LoadSubclass(book, "Battle Master");

        var plan = await engine.PlanStepAsync(Sheet("Fighter", "", 2), "Fighter", edition, Ct, "Battle Master");
        var act = () => engine.ApplyStepAsync(
            Sheet("Fighter", "", 2), Step("Fighter", ("subclass", "Battle Master")), edition, Ct);

        plan.Choices.Should().ContainSingle(c => c.Key == "maneuvers").Which.Count.Should().Be(3);
        plan.Notes.Should().NotContain(NotOnFile);
        await act.Should().ThrowAsync<ArgumentException>().WithMessage("Missing choice(s) for this level: Maneuvers.");
    }

    // A book that keeps the maneuvers only in its texts, with no table to count from.
    private static SubclassFields BattleMasterWithoutACount(string book) =>
        CanonicalBooks.LoadSubclass(book, "Battle Master") with { OptionalfeatureProgression = null };

    [Theory]
    [InlineData("phb14", DndVersion.Edition2014)]
    [InlineData("phb24", DndVersion.Edition2024)]
    public async Task ABattleMasterWithoutACount_SaysSo_AlsoInAReplay(string book, DndVersion edition)
    {
        var (engine, data) = Engine();
        data.Subclasses["Battle Master"] = BattleMasterWithoutACount(book);

        var plan = await engine.PlanStepAsync(Sheet("Fighter", "", 2), "Fighter", edition, Ct, "Battle Master");
        var saved = await engine.ApplyStepAsync(
            Sheet("Fighter", "", 2), Step("Fighter", ("subclass", "Battle Master")), edition, Ct);

        plan.Notes.Should().Contain(NotOnFile);
        plan.Choices.Should().NotContain(c => c.Key == "maneuvers");
        saved.Warnings.Should().Contain(NotOnFile);
    }

    // Level 4 gives no subclass feature, level 10 only "Improved Combat Superiority".
    [Theory]
    [InlineData(3)]
    [InlineData(9)]
    public async Task ABattleMasterWithoutACount_IsQuiet_AtALevelThatGivesNoManeuvers(int level)
    {
        var (engine, data) = Engine();
        data.Subclasses["Battle Master"] = BattleMasterWithoutACount("phb14");

        var plan = await engine.PlanStepAsync(
            Sheet("Fighter", "Battle Master", level), "Fighter", DndVersion.Edition2014, Ct);

        plan.Notes.Should().NotContain(NotOnFile);
    }

    [Theory]
    [InlineData("Combat Superiority")]
    [InlineData("Extra maneuvers")]
    public async Task AFeatureThatNamesManeuvers_WithNoCountAtThisLevel_GivesTheNote(string feature)
    {
        var (engine, data) = Engine();
        data.Subclasses["Battle Master"] = Sub(
            $$"""{"className":"Fighter","subclassFeatures":["{{feature}}|Fighter|PHB|Battle Master|PHB|4"],"optionalfeatureProgression":[{"featureType":["MV:B"],"progression":{"3":3} }]}""");

        var plan = await engine.PlanStepAsync(
            Sheet("Fighter", "Battle Master", 3), "Fighter", DndVersion.Edition2014, Ct);

        plan.Notes.Should().Contain(NotOnFile);
    }

    [Fact]
    public async Task ABattleMasterWithACount_GivesNoNote()
    {
        var (engine, data) = Engine();
        data.Subclasses["Battle Master"] = Sub(
            """{"className":"Fighter","subclassFeatures":["Combat Superiority|Fighter|PHB|Battle Master|PHB|3"],"optionalfeatureProgression":[{"featureType":["MV:B"],"progression":{"3":3} }]}""");

        var plan = await engine.PlanStepAsync(
            Sheet("Fighter", "", 2), "Fighter", DndVersion.Edition2014, Ct, "Battle Master");

        plan.Choices.Should().Contain(c => c.Key == "maneuvers");
        plan.Notes.Should().NotContain(NotOnFile);
    }

    // "Elegant Maneuver" and "Warding Maneuver" are features, not picks from a list.
    [Theory]
    [InlineData("scag", "Swashbuckler", "Rogue", 12)]
    [InlineData("xge", "Swashbuckler", "Rogue", 12)]
    [InlineData("xge", "Cavalier", "Fighter", 6)]
    public async Task AFeatureCalledAManeuver_AsksForNoManeuvers(string book, string subclass, string cls, int level)
    {
        var (engine, data) = Engine();
        data.Subclasses[subclass] = CanonicalBooks.LoadSubclass(book, subclass);

        var plan = await engine.PlanStepAsync(Sheet(cls, subclass, level), cls, DndVersion.Edition2014, Ct);
        var saved = await engine.ApplyStepAsync(Sheet(cls, subclass, level), Step(cls), DndVersion.Edition2014, Ct);

        plan.Features.Should().Contain(f => f.Name.EndsWith(" Maneuver"));
        plan.Choices.Should().NotContain(c => c.Key == "maneuvers");
        plan.Notes.Should().BeEmpty();
        saved.Sheet.LevelHistory.Should().ContainSingle();
    }

    [Fact]
    public async Task ASubclassFightingStyleRow_AsksForAStyle_ListedForTheSubclass()
    {
        var (engine, data) = Engine();
        data.Subclasses["College of Swords"] = Sub(
            """{"className":"Bard","optionalfeatureProgression":[{"name":"Fighting Style","featureType":["FS:B"],"progression":{"3":1}}]}""");

        var plan = await engine.PlanStepAsync(
            Sheet("Bard", "", 2), "Bard", DndVersion.Edition2014, Ct, chosenSubclass: "College of Swords");

        plan.Choices.Single(c => c.Key == "fightingStyle").Count.Should().Be(1);
    }

    [Fact]
    public async Task TwoOfThreeManeuvers_AreRefused_AlsoThoughAPickCanBeTyped()
    {
        var act = () => Engine().Engine.ApplyStepAsync(Sheet("Fighter", "", 2),
            Step("Fighter", ("subclass", "Battle Master"), ("maneuvers", "Parry,Rally")), DndVersion.Edition2014, Ct);

        await act.Should().ThrowAsync<ArgumentException>().WithMessage("Maneuvers needs 3 pick(s), got 2.");
    }

    private static CharacterSheet Rogue5()
    {
        var s = Sheet("Rogue", "Thief", 5, "Expertise: Stealth", "Expertise: Perception");
        s.SkillProficiencies = ["Stealth", "Perception", "Acrobatics", "Insight"];
        s.Baseline!.SkillProficiencies = [.. s.SkillProficiencies];
        return s;
    }

    [Theory]
    [InlineData("Stealth,Acrobatics")]  // Stealth has Expertise already
    [InlineData("Insight,Insight")]     // the same pick twice
    public async Task APickTheHeroAlreadyHas_IsRefused(string picks)
    {
        var act = () => Engine().Engine.ApplyStepAsync(Rogue5(), Step("Rogue", ("expertise", picks)), DndVersion.Edition2014, Ct);

        await act.Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task AKnownInvocation_IsRefused_UnlessItCanBeTakenMoreThanOnce()
    {
        var (engine, data) = Engine();
        data.Options[ChoiceListKind.Invocation] =
            [new("inv.a", "Agonizing Blast", "XPHB", Repeatable: true), new("inv.d", "Devil's Sight", "XPHB"), new("inv.m", "Mask", "XPHB")];
        var sheet = Sheet("Warlock", "", 1, "Agonizing Blast", "Devil's Sight"); // Warlock 2 gives 2 invocations (fake table)
        var spell = ("spells", "Spell 1.1");

        var refused = () => engine.ApplyStepAsync(sheet, Step("Warlock", spell, ("invocations", "Devil's Sight,Mask")), DndVersion.Edition2014, Ct);
        await refused.Should().ThrowAsync<ArgumentException>().WithMessage("*Devil's Sight*");

        var again = await engine.ApplyStepAsync(
            sheet, Step("Warlock", spell, ("invocations", "Agonizing Blast,Mask")), DndVersion.Edition2014, Ct);
        again.Sheet.LevelHistory.Should().ContainSingle();
    }

    [Fact]
    public async Task AnsweringAnOwedChoice_WithAPickTheHeroHas_IsRefused()
    {
        var sheet = new CharacterSheet
        {
            BaseScores = new AbilityScores(15, 14, 14, 10, 10, 10),
            Origin = new HeroOrigin { Species = "Human", Background = "Soldier" },
        };
        sheet.LevelHistory.Add(new LevelStep { Level = 1, Class = "Rogue", Choices = { ["skills"] = "Stealth,Perception,Acrobatics,Insight", ["expertise"] = "Stealth,Perception" } });
        for (var level = 2; level <= 6; level++) sheet.LevelHistory.Add(new LevelStep { Level = level, Class = "Rogue" });

        var act = () => Engine().Engine.AnswerStepAsync(
            sheet, 6, new Dictionary<string, string> { ["expertise"] = "Stealth,Insight" }, DndVersion.Edition2014, Ct);

        await act.Should().ThrowAsync<ArgumentException>().WithMessage("*Stealth*");
    }
}
