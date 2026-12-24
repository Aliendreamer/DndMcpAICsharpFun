using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Ingestion;
using DndMcpAICsharpFun.Features.Ingestion.Extraction;
using DndMcpAICsharpFun.Features.Ingestion.Pdf;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Ingestion;

public sealed class BlockIngestionChunkTests
{
    private static IngestionRecord Record() => new()
    {
        DisplayName = "Test Book",
        Version = "Edition2014",
        BookType = BookType.Setting,
        FivetoolsSourceKey = "TST",
    };

    private static readonly IReadOnlyList<PdfBlock> Blocks =
    [
        new PdfBlock(new string('a', 60), PageNumber: 1, Order: 0),
        new PdfBlock(new string('b', 60), PageNumber: 2, Order: 1),
        new PdfBlock(new string('c', 60), PageNumber: 3, Order: 2),
    ];

    [Fact]
    public void BuildChunks_are_page_aligned_and_empty_outside_every_section()
    {
        // BuildChunks returns empty when no block page falls in any section
        {
            // Bookmark-derived TOC whose only section starts at page 100 — every block (pages 1-3) misses.
            var bookmarkToc = new TocCategoryMap([new TocSectionEntry("Chapter 1", ContentCategory.Rule, 100)]);

            var chunks = BlockIngestionOrchestrator.BuildChunks(Blocks, bookmarkToc, Record(), DndVersion.Edition2014);

            chunks.Should().BeEmpty();
        }

        // BuildChunks produces page aligned chunks from a full coverage toc
        {
            // Heading-derived TOC starting at page 1 covers every block.
            var headingToc = new TocCategoryMap([new TocSectionEntry("Welcome", ContentCategory.Rule, 1)]);

            var chunks = BlockIngestionOrchestrator.BuildChunks(Blocks, headingToc, Record(), DndVersion.Edition2014);

            chunks.Should().HaveCount(3);
            chunks.Should().OnlyContain(c => c.Metadata.SectionTitle == "Welcome");
            chunks.Select(c => c.Metadata.GlobalIndex).Should().Equal(0, 1, 2);
            chunks.Should().OnlyContain(c => c.Metadata.SourceKey == "TST");
        }
    }

    // Re-ingesting Elemental Evil's text (2026-12-21) left 163 chunks without a key, so no search by book found them.
    [Fact]
    public void A_book_registered_without_a_5etools_key_gets_its_catalog_key()
    {
        var toc = new TocCategoryMap([new TocSectionEntry("Welcome", ContentCategory.Rule, 1)]);

        using var _ = new AssertionScope();
        foreach (var (name, key) in new (string, string?)[]
        {
            ("Elemental Evil Player's Companion", "EEPC"),
            ("Magic Items by Rarity", "MIBR"),
            ("My own homebrew", null),
        })
        {
            var record = new IngestionRecord { DisplayName = name, Version = "Edition2014" };
            BlockIngestionOrchestrator.BuildChunks(Blocks, toc, record, DndVersion.Edition2014)
                .Should().HaveCount(3).And.OnlyContain(c => c.Metadata.SourceKey == key, "{0}", name);
        }
    }

    [Fact]
    public void Heading_toc_is_preferred_when_bookmarks_place_under_half_the_chunks()
    {
        using var _ = new AssertionScope();
        foreach (var (bookmarkChunks, headingChunks, expected) in new (int, int, bool)[]
        {
    // VRGR (2026-12-21): the bookmark TOC placed 6 chunks, the book's own headings 1,400+ — use the headings.
            (6, 1400, true),
            (0, 10, true),      // the old "no chunks at all" fallback is the same rule
            (400, 1000, true),  // under half
            (600, 1000, false), // bookmarks place most of the book: keep their better section titles
            (1000, 1000, false),
            (5, 0, false),      // no headings to fall back to
        })
            BlockIngestionOrchestrator.PreferHeadingToc(bookmarkChunks, headingChunks)
                .Should().Be(expected, "{0} against {1}", bookmarkChunks, headingChunks);
    }
}