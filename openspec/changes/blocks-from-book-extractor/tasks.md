## 1. Extractor blocks job

- [x] 1.1 Blocks builder in `Tools/BookExtractor` (reading order, headings with level, paragraphs, sidebars, tables) with pytest
- [x] 1.2 `/jobs` accepts `kind: blocks`; result `{items:[...]}`; progress; 409 guard shared

## 2. App converter

- [x] 2.1 `BookExtractorClient` submit with kind + blocks result; `BookExtractorStructureConverter : IPdfStructureConverter` with progress and busy message
- [x] 2.2 `Ingestion:BlockSource` setting and DI selection; `.http`/docs untouched unless a route changes

## 3. Test on Xanathar's

- [x] 3.1 Rebuild extractor + app, switch to `BookExtractor`, re-ingest Xanathar's text
- [x] 3.2 Compare chunk count, page coverage, five sections; report to the owner
- [x] 3.3 With the owner's OK on timing, run the reference eval and list changed cases

## 4. Blocks cleanup after the comparison

- [x] 4.1 Drop running feet, split text at paragraph breaks (fa6690e2; live: 0 feet left)

## 5. Retire MinerU

- [x] 5.1 Remove MinerU converter, options, disk cache, HtmlTableParser, BlockSource setting, ConversionCacheDirectory, their tests and DI; extractor converter is the only IPdfStructureConverter
- [x] 5.2 Remove the 19 files in books/conversion-cache and the compose/.http/docs/skill mentions
- [x] 5.3 Full suite green; rebuild; Admin ▸ Books "Ingest text" still works on Xanathar's
