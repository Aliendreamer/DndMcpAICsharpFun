using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.PopularBuilds;

namespace DndMcpAICsharpFun.Tests.PopularBuilds;

public sealed class BuildDriftTests
{
    private static ProgressionStep Row(int level, string cls, int classLevel = 1,
        string[]? subclasses = null, string[]? feats = null)
        => new(level, cls, classLevel, "gains", subclasses, feats);

    private static PopularBuild Build(params ProgressionStep[] rows) => new() { Progression = [.. rows] };

    private static LevelStep Lvl(int level, string cls, string? subclass = null, string? asi = null)
    {
        var step = new LevelStep { Level = level, Class = cls, ClassLevel = 1 };
        if (subclass is not null) step.Choices[ChoiceKeys.Subclass] = subclass;
        if (asi is not null) step.Choices[ChoiceKeys.Asi] = asi;
        return step;
    }

    [Theory]
    [InlineData("feat:War Caster", "feat:war caster|STR+1", true)]
    [InlineData("feat:War Caster", "feat:War Caster|#2:STR+1", true)]
    [InlineData("feat:War Caster", "feat:Alert", false)]
    [InlineData("feat:War Caster", "CHA+2", false)]
    public void AsiMatches_FeatEntry_ComparesFeatNameOnly(string entry, string chosen, bool expected)
        => BuildDrift.AsiMatches(entry, chosen).Should().Be(expected);

    [Theory]
    [InlineData("CHA+2", "CHA+2", true)]
    [InlineData("CHA+2", "CHA+1,CON+1", true)]
    [InlineData("CHA+2", "CHA+1|CON+1", true)]
    [InlineData("CHA+2", "STR+2", false)]
    [InlineData("CHA+2", "CON+1,DEX+1", false)]
    [InlineData("CHA+2", "feat:Alert|CHA+1", false)]
    public void AsiMatches_PlainEntryCha2_AcceptsEverySplitRaisingCha(string entry, string chosen, bool expected)
        => BuildDrift.AsiMatches(entry, chosen).Should().Be(expected);

    [Fact]
    public void Differences_ClassMismatch_ListsBuildClassAndChosen()
    {
        var diffs = BuildDrift.Differences(Row(4, "Warlock"), "Fighter", null, null);
        var diff = diffs.Should().ContainSingle().Subject;
        diff.Kind.Should().Be(PickKind.Class);
        diff.Chosen.Should().Be("Fighter");
        diff.Allowed.Should().Equal("Warlock");
    }

    [Fact]
    public void Differences_ClassCompare_IsCaseInsensitive()
        => BuildDrift.Differences(Row(4, "Warlock"), "warlock", null, null).Should().BeEmpty();

    [Fact]
    public void Differences_RowListsNoSubclassesOrFeats_ChecksOnlyClass()
        => BuildDrift.Differences(Row(4, "Warlock"), "Warlock", "Fiend", "CHA+2").Should().BeEmpty();

    [Fact]
    public void Differences_BlankOrMissingSubclassAndAsi_AreUnknownNotOff()
    {
        var row = Row(4, "Warlock", subclasses: ["Fiend"], feats: ["CHA+2"]);
        BuildDrift.Differences(row, "Warlock", null, null).Should().BeEmpty();
        BuildDrift.Differences(row, "Warlock", "  ", "").Should().BeEmpty();
    }

    [Fact]
    public void Differences_OffSubclassAndAsi_AreListed()
    {
        var row = Row(4, "Warlock", subclasses: ["Fiend"], feats: ["CHA+2"]);
        var diffs = BuildDrift.Differences(row, "Warlock", "Archfey", "STR+2");
        diffs.Select(d => d.Kind).Should().Equal(PickKind.Subclass, PickKind.Asi);
    }

    [Fact]
    public void Differences_AnyAllowedValueMatches_NotJustFirst()
    {
        var row = Row(4, "Warlock", feats: ["feat:War Caster", "CHA+2"]);
        BuildDrift.Differences(row, "Warlock", null, "CHA+2").Should().BeEmpty();
    }

    [Fact]
    public void RowFor_ReturnsRowOrNull()
    {
        var build = Build(Row(1, "Warlock"), Row(3, "Warlock"));
        BuildDrift.RowFor(build, 3)!.Level.Should().Be(3);
        BuildDrift.RowFor(build, 2).Should().BeNull();
    }

    [Fact]
    public void OffBuildSince_ReturnsLowestOffLevel()
    {
        var build = Build(Row(1, "Warlock"), Row(2, "Warlock"), Row(3, "Warlock"), Row(4, "Warlock"));
        var levels = new[] { Lvl(1, "Warlock"), Lvl(2, "Warlock"), Lvl(3, "Fighter"), Lvl(4, "Fighter") };
        BuildDrift.OffBuildSince(build, levels).Should().Be(3);
    }

    [Fact]
    public void OffBuildSince_LevelWithNoRow_IsSkipped()
    {
        var build = Build(Row(1, "Warlock"), Row(3, "Warlock"));
        var levels = new[] { Lvl(1, "Warlock"), Lvl(2, "Fighter"), Lvl(3, "Warlock") };
        BuildDrift.OffBuildSince(build, levels).Should().BeNull();
    }

    [Fact]
    public void OffBuildSince_LevelPastLastRow_IsSkipped()
    {
        var build = Build(Row(1, "Warlock"));
        var levels = new[] { Lvl(1, "Warlock"), Lvl(2, "Fighter") };
        BuildDrift.OffBuildSince(build, levels).Should().BeNull();
    }

    [Fact]
    public void OffBuildSince_ClassLevelIgnored_MulticlassKeysOnCharacterLevel()
    {
        var build = Build(Row(4, "Warlock", classLevel: 4));
        var hero = Lvl(4, "Warlock");
        hero.ClassLevel = 1;
        BuildDrift.OffBuildSince(build, [hero]).Should().BeNull();
    }

    [Fact]
    public void OffBuildSince_AllOnBuild_ReturnsNull()
        => BuildDrift.OffBuildSince(Build(Row(1, "Warlock")), [Lvl(1, "Warlock")]).Should().BeNull();

    [Fact]
    public void OffBuildSince_EmptyHistory_ReturnsNull()
        => BuildDrift.OffBuildSince(Build(Row(1, "Warlock")), []).Should().BeNull();

    [Fact]
    public void AsiValue_AbilityIncreases_SplitsAndUppercases_NullForFeat()
    {
        AsiValue.AbilityIncreases("cha+1,con+1")!.Should().BeEquivalentTo(
            new Dictionary<string, int> { ["CHA"] = 1, ["CON"] = 1 });
        AsiValue.AbilityIncreases("CHA+1|CON+1")!.Count.Should().Be(2);
        AsiValue.AbilityIncreases("feat:Alert|STR+1").Should().BeNull();
    }
}
