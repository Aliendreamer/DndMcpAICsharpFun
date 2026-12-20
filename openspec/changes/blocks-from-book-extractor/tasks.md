## 1. Extractor blocks job

- [ ] 1.1 Blocks builder in `Tools/BookExtractor` (reading order, headings with level, paragraphs, sidebars, tables) with pytest
- [ ] 1.2 `/jobs` accepts `kind: blocks`; result `{items:[...]}`; progress; 409 guard shared

## 2. App converter

- [ ] 2.1 `BookExtractorClient` submit with kind + blocks result; `BookExtractorStructureConverter : IPdfStructureConverter` with progress and busy message
- [ ] 2.2 `Ingestion:BlockSource` setting and DI selection; `.http`/docs untouched unless a route changes

## 3. Test on Xanathar's

- [ ] 3.1 Rebuild extractor + app, switch to `BookExtractor`, re-ingest Xanathar's text
- [ ] 3.2 Compare chunk count, page coverage, five sections; report to the owner
- [ ] 3.3 With the owner's OK on timing, run the reference eval and list changed cases
