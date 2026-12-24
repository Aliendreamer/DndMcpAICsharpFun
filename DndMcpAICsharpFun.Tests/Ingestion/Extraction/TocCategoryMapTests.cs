using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Ingestion.Extraction;

namespace DndMcpAICsharpFun.Tests.Ingestion.Extraction;

public class TocCategoryMapTests
{
    [Fact]
    public void A_page_belongs_to_the_section_that_covers_it()
    {
        Assert.Null(new TocCategoryMap([new TocSectionEntry("Spells", ContentCategory.Spell, 10, 50)]).GetCategory(5));

        var map = new TocCategoryMap(
        [
            new TocSectionEntry("Rules", ContentCategory.Rule, 10, 44),
            new TocSectionEntry("Classes", ContentCategory.Class, 45, 199),
            new TocSectionEntry("Spells", ContentCategory.Spell, 200, 280)
        ]);
        Assert.Equal(ContentCategory.Class, map.GetCategory(100));
        Assert.Equal(ContentCategory.Spell, map.GetCategory(250));
        Assert.Equal(ContentCategory.Rule, map.GetCategory(10));

        var entry = new TocCategoryMap(
        [
            new TocSectionEntry("Spells", ContentCategory.Spell, 200, 280),
            new TocSectionEntry("Monsters", ContentCategory.Monster, 300, null)
        ]).GetEntry(250);
        Assert.NotNull(entry);
        Assert.Equal("Spells", entry!.Title);
        Assert.Equal(ContentCategory.Spell, entry.Category);

        // no entry after a section's end
        Assert.Null(new TocCategoryMap([new TocSectionEntry("Classes", ContentCategory.Class, 45, 112)]).GetEntry(113));

        // a missing end page comes from the next entry's start
        map = new TocCategoryMap(
        [
            new TocSectionEntry("Spells", ContentCategory.Spell, 200, null),
            new TocSectionEntry("Monsters", ContentCategory.Monster, 300, null)
        ]);
        var spellEntry = map.GetEntry(250);
        Assert.NotNull(spellEntry);
        Assert.Equal(299, spellEntry!.EndPage);
        Assert.Null(map.GetEntry(199));
        Assert.Equal("Monsters", map.GetEntry(300)!.Title);

        // the last entry without an end page covers all higher pages
        Assert.NotNull(new TocCategoryMap([new TocSectionEntry("Appendix", ContentCategory.Rule, 500, null)]).GetEntry(99999));
    }
}