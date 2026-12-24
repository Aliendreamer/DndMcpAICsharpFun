using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Ingestion.Pdf;

namespace DndMcpAICsharpFun.Tests.Ingestion.Pdf;

public sealed class BookmarkTocMapperTests
{
    [Fact]
    public void Map_EmptyList_ReturnsEmpty()
    {
        var result = BookmarkTocMapper.Map([]);
        Assert.Empty(result);
    }

    [Fact]
    public void Map_PreservesOrder()
    {
        var input = new[]
        {
            new PdfBookmark("Spells", 100),
            new PdfBookmark("Monsters", 200),
            new PdfBookmark("Equipment", 300),
        };

        var result = BookmarkTocMapper.Map(input);

        Assert.Equal(3, result.Count);
        Assert.Equal("Spells", result[0].Title);
        Assert.Equal("Monsters", result[1].Title);
        Assert.Equal("Equipment", result[2].Title);
    }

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

    [Theory]
    [InlineData("Preface")]
    [InlineData("Acknowledgements")]
    [InlineData("Credits")]
    public void Map_UnrecognisedTitle_FallsBackToRule(string title)
    {
        var result = BookmarkTocMapper.Map([new PdfBookmark(title, 1)]);
        Assert.Equal(ContentCategory.Rule, result[0].Category);
    }

    [Fact]
    public void Map_StartPageMatchesBookmarkPageNumber()
    {
        var input = new[] { new PdfBookmark("Spells", 99) };
        var result = BookmarkTocMapper.Map(input);
        Assert.Equal(99, result[0].StartPage);
    }

    [Fact]
    public void Map_LeafWithoutKeyword_InheritsParentCategory()
    {
        var input = new[]
        {
            new PdfBookmark("Aboleth",  10, ParentTitle: "Monsters (A-Z)"),
            new PdfBookmark("Beholder", 28, ParentTitle: "Monsters (A-Z)"),
            new PdfBookmark("Goblin",   166, ParentTitle: "Monsters (A-Z)"),
        };
        var result = BookmarkTocMapper.Map(input);
        Assert.All(result, e => Assert.Equal(ContentCategory.Monster, e.Category));
    }

    [Fact]
    public void Map_LeafWithOwnKeyword_DoesNotInheritParent()
    {
        // "Magic Items" matches Item directly even though parent is Treasure
        var input = new[] { new PdfBookmark("Magic Items", 200, ParentTitle: "Treasure") };
        var result = BookmarkTocMapper.Map(input);
        Assert.Equal(ContentCategory.Item, result[0].Category);
    }

    [Fact]
    public void Map_NoParent_FallsBackToRule()
    {
        var input = new[] { new PdfBookmark("Aboleth", 10) };
        var result = BookmarkTocMapper.Map(input);
        Assert.Equal(ContentCategory.Rule, result[0].Category);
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