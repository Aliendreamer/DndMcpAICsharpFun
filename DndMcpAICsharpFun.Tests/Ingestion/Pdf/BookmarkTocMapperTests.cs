using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Ingestion.Pdf;

namespace DndMcpAICsharpFun.Tests.Ingestion.Pdf;

public sealed class BookmarkTocMapperTests
{
    [Fact]
    public void Map_KeywordTitles_AssignExpectedCategory()
    {
        using var _ = new AssertionScope();
        foreach (var (title, expected) in new (string, ContentCategory)[]
        {
            ("Spell Descriptions", ContentCategory.Spell),
            ("SPELLS", ContentCategory.Spell),
            ("Monsters", ContentCategory.Monster),
            ("Bestiary", ContentCategory.Monster),
            ("Creature Statistics", ContentCategory.Monster),
            ("Adventuring Gear", ContentCategory.Item),
            ("Weapons", ContentCategory.Item),
            ("Magic Items", ContentCategory.Item),
            ("Backgrounds", ContentCategory.Background),
            ("Races", ContentCategory.Race),
            ("Species", ContentCategory.Race),
            ("Classes", ContentCategory.Class),
            ("Wizard", ContentCategory.Class),
            ("Conditions", ContentCategory.Condition),
            ("Gods of the Multiverse", ContentCategory.God),
            ("Pantheon", ContentCategory.God),
            ("Planes of Existence", ContentCategory.Plane),
            ("Cosmology", ContentCategory.Plane),
            ("Treasure", ContentCategory.Treasure),
            ("Encounters", ContentCategory.Encounter),
            ("Traps", ContentCategory.Trap),
            ("Feats", ContentCategory.Trait),
            ("Personality and Background", ContentCategory.Trait),
            ("World History", ContentCategory.Lore),
            ("Combat", ContentCategory.Combat),
            ("Adventuring", ContentCategory.Adventuring),
            ("Resting", ContentCategory.Adventuring),
        })
            BookmarkTocMapper.Map([new PdfBookmark(title, 1)])[0].Category.Should().Be(expected, "{0}", title);
    }

    [Fact]
    public void Map_AKeywordOfItsOwnOrOfTheParentDecidesAndAnythingElseIsRule()
    {
        using var _ = new AssertionScope();
        foreach (var title in new[] { "Preface", "Acknowledgements", "Credits", "Aboleth" })
            BookmarkTocMapper.Map([new PdfBookmark(title, 1)])[0].Category.Should().Be(ContentCategory.Rule, "{0}", title);

        BookmarkTocMapper.Map(
        [
            new PdfBookmark("Aboleth",  10, ParentTitle: "Monsters (A-Z)"),
            new PdfBookmark("Beholder", 28, ParentTitle: "Monsters (A-Z)"),
            new PdfBookmark("Goblin",   166, ParentTitle: "Monsters (A-Z)"),
        ]).Should().OnlyContain(e => e.Category == ContentCategory.Monster);

        // "Magic Items" matches Item directly even though parent is Treasure
        BookmarkTocMapper.Map([new PdfBookmark("Magic Items", 200, ParentTitle: "Treasure")])[0].Category
            .Should().Be(ContentCategory.Item);
    }

    [Fact]
    public void Map_CreatureTypeKeyword_AssignsMonster()
    {
        using var _ = new AssertionScope();
        foreach (var title in new[]
        {
            "Aberrations",
            "Beasts",
            "Celestials",
            "Dragons",
            "Elementals",
            "Fey",
            "Fiends",
            "Giants",
            "Humanoids",
            "Monstrosities",
            "Oozes",
            "Plants",
            "Undead",
            "Nonplayer Characters",
        })
            BookmarkTocMapper.Map([new PdfBookmark(title, 1)])[0].Category.Should().Be(ContentCategory.Monster, "{0}", title);
    }
}