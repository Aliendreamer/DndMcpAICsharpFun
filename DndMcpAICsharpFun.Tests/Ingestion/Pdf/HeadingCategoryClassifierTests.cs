using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Ingestion.Pdf;

namespace DndMcpAICsharpFun.Tests.Ingestion.Pdf;

public sealed class HeadingCategoryClassifierTests
{
    [Fact]
    public void Guess_ReturnsExpectedCategory()
    {
        using var _ = new AssertionScope();
        foreach (var (title, expected) in new (string, ContentCategory)[]
        {
            ("Spells", ContentCategory.Spell),
            ("Barbarian", ContentCategory.Class),
            ("Class Features", ContentCategory.Class),
            ("Races", ContentCategory.Race),
            ("Monsters", ContentCategory.Monster),
            ("Magic Items", ContentCategory.Item),
            ("Conditions", ContentCategory.Condition),
            ("Rage", ContentCategory.Rule),
            ("Hill Dwarf", ContentCategory.Rule),
            ("", ContentCategory.Rule),
        })
            HeadingCategoryClassifier.Guess(title).Should().Be(expected, "'{0}'", title);
    }
}
