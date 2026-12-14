using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.PopularBuilds;

namespace DndMcpAICsharpFun.Tests.PopularBuilds;

public sealed class BuildPrefillTests
{
    private static CitedOption Opt(string name) => new(name.ToLowerInvariant(), name, "PHB");

    private static StepChoice Choice(string key, params string[] options) =>
        new(key, OpenChoiceKind.ClassSpecific, key, 1, [.. options.Select(Opt)], FreeText: false);

    private static StepPlan Plan(params StepChoice[] choices) =>
        new(6, "Sorcerer", 6, 5, [], choices, []);

    private static ProgressionStep Row(string[]? subclasses = null, string[]? feats = null) =>
        new(6, "Sorcerer", 6, "gains", subclasses, feats);

    [Fact]
    public void Apply_SorlockLevelSix_PicksFirstFeatWarCaster()
    {
        var plan = Plan(Choice(ChoiceKeys.Asi, "War Caster", "Alert"));
        var answers = new Dictionary<string, string>();

        BuildPrefill.Apply(plan, Row(feats: ["feat:War Caster"]), answers).Should().BeTrue();

        answers[ChoiceKeys.Asi].Should().Be("feat:War Caster");
    }

    [Fact]
    public void Apply_PlainAbilityEntry_IsStoredInTheSplitFormat()
    {
        var plan = Plan(Choice(ChoiceKeys.Asi, "Alert"));
        var answers = new Dictionary<string, string>();

        BuildPrefill.Apply(plan, Row(feats: ["feat:Not Listed", "CHA+1|CON+1"]), answers).Should().BeTrue();

        answers[ChoiceKeys.Asi].Should().Be("CHA+1,CON+1");
    }

    [Fact]
    public void Apply_SubclassFirstAllowedNotInOptions_SkipsToNextAllowed()
    {
        var plan = Plan(Choice(ChoiceKeys.Subclass, "Draconic Bloodline", "Wild Magic"));
        var answers = new Dictionary<string, string>();

        BuildPrefill.Apply(plan, Row(subclasses: ["Shadow Magic", "wild magic"]), answers).Should().BeTrue();

        answers[ChoiceKeys.Subclass].Should().Be("Wild Magic");
    }

    [Fact]
    public void Apply_NoneInOptions_SetsNothing()
    {
        var plan = Plan(Choice(ChoiceKeys.Subclass, "Draconic Bloodline"), Choice(ChoiceKeys.Asi, "Alert"));
        var answers = new Dictionary<string, string>();

        BuildPrefill.Apply(plan, Row(subclasses: ["Shadow Magic"], feats: ["feat:War Caster"]), answers).Should().BeFalse();

        answers.Should().BeEmpty();
    }

    [Fact]
    public void Apply_RowWithoutLists_SetsNothing()
    {
        var plan = Plan(Choice(ChoiceKeys.Subclass, "Wild Magic"));
        var answers = new Dictionary<string, string>();

        BuildPrefill.Apply(plan, Row(), answers).Should().BeFalse();

        answers.Should().BeEmpty();
    }

    [Fact]
    public void Apply_NullRow_SetsNothing()
    {
        var plan = Plan(Choice(ChoiceKeys.Subclass, "Wild Magic"));
        var answers = new Dictionary<string, string>();

        BuildPrefill.Apply(plan, null, answers).Should().BeFalse();

        answers.Should().BeEmpty();
    }

    [Fact]
    public void Apply_ExistingAnswer_NotOverwritten()
    {
        var plan = Plan(Choice(ChoiceKeys.Subclass, "Wild Magic", "Draconic Bloodline"));
        var answers = new Dictionary<string, string> { [ChoiceKeys.Subclass] = "Draconic Bloodline" };

        BuildPrefill.Apply(plan, Row(subclasses: ["Wild Magic"]), answers).Should().BeFalse();

        answers[ChoiceKeys.Subclass].Should().Be("Draconic Bloodline");
    }

    [Fact]
    public void AsiMatch_StoredCommaSplit_MatchesTheBuildPipeSplit()
    {
        BuildDrift.Differences(Row(feats: ["CHA+1|CON+1"]), "Sorcerer", null, "CHA+1,CON+1")
            .Should().BeEmpty();
    }

    [Fact]
    public void CanApply_NoFixableDifference_IsFalse()
    {
        var plan = Plan(Choice(ChoiceKeys.Subclass, "Wild Magic"));
        var diffs = new[] { new PickDifference(PickKind.Subclass, ["Shadow Magic"], "Wild Magic") };

        BuildPrefill.CanApply(plan, diffs).Should().BeFalse();
        BuildPrefill.CanApply(null, diffs).Should().BeFalse();
    }

    [Fact]
    public void CanApply_FixableSubclassOrClassDifference_IsTrue()
    {
        var plan = Plan(Choice(ChoiceKeys.Subclass, "Wild Magic", "Shadow Magic"));

        BuildPrefill.CanApply(plan, [new PickDifference(PickKind.Subclass, ["Shadow Magic"], "Wild Magic")]).Should().BeTrue();
        BuildPrefill.CanApply(null, [new PickDifference(PickKind.Class, ["Warlock"], "Sorcerer")]).Should().BeTrue();
    }

    [Fact]
    public void FirstAllowedOption_NoneAmongOptions_ReturnsNull()
    {
        BuildPrefill.FirstAllowedOption(Choice(ChoiceKeys.Subclass, "Wild Magic"), ["Shadow Magic"]).Should().BeNull();
    }

    [Fact]
    public void FirstAllowedOption_ChoiceWithoutOptions_TakesTheFirstAllowedAsTyped()
    {
        BuildPrefill.FirstAllowedOption(Choice(ChoiceKeys.Subclass), ["Shadow Magic"]).Should().Be("Shadow Magic");
    }

    [Theory]
    [InlineData("CHA+2", "abilities2", "CHA", "", "")]
    [InlineData("CHA+1,CON+1", "abilities11", "CHA", "CON", "")]
    [InlineData("feat:War Caster", "feat", "", "", "War Caster")]
    [InlineData("feat:Resilient|CON+1", "feat", "", "", "Resilient")]
    public void AsiValue_ToState_ParsesPlusTwoSplitAndFeat(string value, string mode, string first, string second, string feat)
    {
        var state = AsiValue.ToState(value);

        state.Mode.Should().Be(mode);
        state.First.Should().Be(first);
        state.Second.Should().Be(second);
        state.Feat.Should().Be(feat);
    }
}
