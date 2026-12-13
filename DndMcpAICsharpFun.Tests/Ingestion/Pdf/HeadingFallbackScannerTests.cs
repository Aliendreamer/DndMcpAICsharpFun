using AwesomeAssertions;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;
using DndMcpAICsharpFun.Features.Ingestion.Extraction;
using DndMcpAICsharpFun.Features.Ingestion.Pdf;

namespace DndMcpAICsharpFun.Tests.Ingestion.Pdf;

public sealed class HeadingFallbackScannerTests
{
    [Fact]
    public void BookmarkDerivedToc_IsNonEmpty_SoFallbackBranchIsSkipped()
    {
        // Guards the orchestrator guard: with bookmarks present the TocCategoryMap is non-empty,
        // so `if (tocMap.IsEmpty)` is false and the heading-derived TOC fallback is never taken.
        var tocMap = new TocCategoryMap(BookmarkTocMapper.Map(new[] { new PdfBookmark("Spells", 100) }));
        tocMap.IsEmpty.Should().BeFalse();
    }
}