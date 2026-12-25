# <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf"></a> Namespace DndMcpAICsharpFun.Features.Ingestion.Pdf

### Classes

 [BookExtractorStructureConverter](DndMcpAICsharpFun.Features.Ingestion.Pdf.BookExtractorStructureConverter.md)

`IPdfStructureConverter` backed by the Python book extractor's "blocks" job:
submits the PDF, polls until done, and maps the prose items 1:1 to `PdfStructureItem`.

 [BookmarkTocMapper](DndMcpAICsharpFun.Features.Ingestion.Pdf.BookmarkTocMapper.md)

 [FullCoverageHeadingTocMapper](DndMcpAICsharpFun.Features.Ingestion.Pdf.FullCoverageHeadingTocMapper.md)

Builds a FULL-COVERAGE table of contents from section-header items for the
block-ingestion fallback: every heading becomes a titled section boundary, categories
carry forward from the last typed heading, and catch-all entries guarantee that — once
assembled into a TocCategoryMap — every page from 1 onward resolves to a section (no
block is dropped).

Full coverage is deliberate: dropping a heading here would lose content.
A heading "anchors" the carry-forward category when the classifier gives any typed result
(i.e. not the `Rule` fallback); unlike the extraction path this
keeps the broader block-useful categories (Combat, Lore, Adventuring, Encounter, Trait).

 [HeadingCategoryClassifier](DndMcpAICsharpFun.Features.Ingestion.Pdf.HeadingCategoryClassifier.md)

 [PdfBlock](DndMcpAICsharpFun.Features.Ingestion.Pdf.PdfBlock.md)

 [PdfBookmark](DndMcpAICsharpFun.Features.Ingestion.Pdf.PdfBookmark.md)

 [PdfExtraction](DndMcpAICsharpFun.Features.Ingestion.Pdf.PdfExtraction.md)

The result of extracting a PDF: the ordered prose blocks, plus the section-header
structure items from the same single conversion. Consumers use the headings to
build a fallback table of contents when the PDF has no embedded bookmarks, without
re-converting the file.

 [PdfPigBookmarkReader](DndMcpAICsharpFun.Features.Ingestion.Pdf.PdfPigBookmarkReader.md)

 [PdfStructureDocument](DndMcpAICsharpFun.Features.Ingestion.Pdf.PdfStructureDocument.md)

Our internal representation of a PDF structure conversion result. The
`BookExtractorStructureConverter` maps the book extractor's output into this simplified shape.

 [PdfStructureItem](DndMcpAICsharpFun.Features.Ingestion.Pdf.PdfStructureItem.md)

 [StructureBlockExtractor](DndMcpAICsharpFun.Features.Ingestion.Pdf.StructureBlockExtractor.md)

### Interfaces

 [IPdfBlockExtractor](DndMcpAICsharpFun.Features.Ingestion.Pdf.IPdfBlockExtractor.md)

 [IPdfBookmarkReader](DndMcpAICsharpFun.Features.Ingestion.Pdf.IPdfBookmarkReader.md)

 [IPdfStructureConverter](DndMcpAICsharpFun.Features.Ingestion.Pdf.IPdfStructureConverter.md)

