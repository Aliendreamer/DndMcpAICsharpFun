using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Campaign;

public sealed class CharacterSheetSerializationTests
{
    [Fact]
    public void Modifier_ComputesCorrectly()
    {
        CharacterSheet.Modifier(10).Should().Be(0);
        CharacterSheet.Modifier(8).Should().Be(-1);
        CharacterSheet.Modifier(16).Should().Be(3);
        CharacterSheet.Modifier(20).Should().Be(5);
        // odd scores below 10 require floor division, not truncation
        CharacterSheet.Modifier(9).Should().Be(-1);
        CharacterSheet.Modifier(7).Should().Be(-2);
        CharacterSheet.Modifier(1).Should().Be(-5);
    }
}