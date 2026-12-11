using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.CharacterAdvice;

using Xunit;

namespace DndMcpAICsharpFun.Tests.CharacterAdvice;

public sealed class SpellAccessTests
{
    private static SpellAccess Access(string cls, string subclass, int level, DndVersion edition = DndVersion.Edition2014) =>
        SpellAccess.For(new ClassLevel { Class = cls, Subclass = subclass, Level = level }, edition);

    [Fact]
    public void FullCaster_usesOwnListAndSlots() =>
        Access("Bard", "", 3).Should().Be(new SpellAccess("Bard", 2));

    [Fact]
    public void HalfCaster2014_levelOne_learnsNothing() =>
        Access("Paladin", "", 1).Should().Be(new SpellAccess(null, 0));

    [Fact]
    public void HalfCaster2024_levelOne_hasFirstLevelSpells() =>
        Access("Paladin", "", 1, DndVersion.Edition2024).Should().Be(new SpellAccess("Paladin", 1));

    [Fact]
    public void ThirdCaster_usesWizardList() =>
        Access("Fighter", "Eldritch Knight", 7).Should().Be(new SpellAccess("Wizard", 2));

    [Fact]
    public void NonCasterSubclass_learnsNothing() =>
        Access("Fighter", "Champion", 7).Should().Be(new SpellAccess(null, 0));

    [Fact]
    public void Warlock_usesPactSlotLevel() =>
        Access("Warlock", "", 3).Should().Be(new SpellAccess("Warlock", 2));

    [Fact]
    public void Artificer_usesOwnList() =>
        Access("Artificer", "", 5).Should().Be(new SpellAccess("Artificer", 2));
}