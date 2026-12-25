# Design

## Context

Two trials on 2026-12-25 with DocFX 2.82.0, which reads this .NET 11 / C# 15 project directly:

| | Website | Markdown |
| --- | --- | --- |
| Files | about 1,650 pages | 1,643 pages |
| Size | 76 MB, 13 MB compressed | 6.3 MB, under 1 MB compressed |
| Time | about 100 s | about 50 s |
| To read it | needs a local server | GitHub and any editor show it |

578 of 1,550 types and 5,987 of 8,488 members have no comment; DocFX lists them by name only.

## Decisions

1. **Markdown, not a website.** The owner keeps the result in git; 76 MB for each new version is too much, and Markdown can be read without a server.
2. **The script is in `Tools/ApiDocs/`, the result in `docs/api/`.** `Tools/` is no part of the app's project and `docs/` no part of the image, so no exclusion is needed.
3. **It writes to a temporary folder first** and replaces `docs/api` only when all pages were read without a warning.
4. **References in sentences become plain names.** DocFX leaves them as `<xref>` tags, which GitHub hides. The script stops if one is left.
5. **`docs/adr` stays where it is**, linked from the index. Audits are not linked.
6. **Missing comments stay missing** (owner's yes), and the script runs by hand only.

## Risks

- The pages go stale until the script runs again. A change to many comments makes a large, dull diff.
