## REMOVED Requirements

### Requirement: Bookmark-less PDFs SHALL derive their TOC from heading structure items
**Reason**: The heading-derived TOC existed only to feed the LLM candidate scanner. `HeadingTocMapper` and the scanner were deleted; its only production caller is gone.
**Migration**: Block ingestion keeps its own full-coverage heading fallback (`FullCoverageHeadingTocMapper`), specified under block-ingestion.

### Requirement: Heading-derived TOC entries SHALL be sparse and confident-only
**Reason**: The sparse, confident-only mapper (`HeadingTocMapper`) was deleted with the LLM candidate scanner.
**Migration**: None. Block ingestion uses the full-coverage mapper, which deliberately keeps every heading.

### Requirement: The bookmark path SHALL be unaffected by the fallback
**Reason**: There is no heading-derived fallback left to leave the bookmark path unaffected; bookmark-derived TOC behavior is unchanged.
**Migration**: None.
