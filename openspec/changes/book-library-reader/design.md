# Design: book library and reader

## Context

See proposal.md for the why. What exists today:

- `GET /books/{key}/pages/{page}/image` serves a *printed* page through `BookCatalog.PdfPage`, so pages before printed
  page 1 cannot be reached. It shares the `global` limit of 60 requests a minute.
- The `book-extractor` service renders each page as a 200 dpi PNG, which OCR also uses. Measured 2026-12-10: 2 to 9 MB
  and 1 to 2.6 s a page. The same pages as 1,400 px JPEGs are about 0.6 MB and 0.4 to 0.7 s.
- Every accepted entry sampled (mm14, phb24, erlw, mtf, Elemental Evil) carries a stored page, which is a PDF page.
- 14 of the 19 PDFs have bookmarks. 5etools has chapters with printed pages for 18; Elemental Evil (25 pages) has none.

## Goals / Non-Goals

**Goals:** comfortable reading of the original pages; quick page turns; today's theme and sidebar.

**Non-Goals:** re-typeset text, text selection or full-text search in pages, bookmarks and highlights, offline
reading, entry cards (part 2), and restyling other pages (part 3).

## Approaches

| Approach | Trade-off |
| --- | --- |
| **App reader with page images (picked)** | Our theme, contents and entry jumps; text cannot be selected |
| Browser's own PDF viewer in a frame | Least work, selectable text; its own look, 20 to 330 MB files, no entry list |
| pdf.js in the page | Selectable text; new dependency, same large files, slow on scans |
| Re-typeset text | Best on phones; loses the art and shows OCR errors. The owner chose original pages |

## Decisions

Owner-approved 2026-12-10: sidebar layout, current colours, original pages, two-page reader, contents with entry
search, resuming at the last page, "Read in book" from chat.

Made by the designer, for the owner to check:

1. **Pages are addressed by PDF position** inside the reader and shown with their printed number. New route
   `GET /books/{key}/pdf-pages/{n}/image?size=page|cover`. The printed-page route stays for existing links.
2. **JPEG at two fixed sizes**: `page` 1,400 px wide, `cover` 320 px wide, quality 80, cached on the extractor's
   volume beside the PNGs and by the browser for a day. Fixed names, not free widths, so a caller cannot fill the disk.
   The default `/page-image` output stays PNG, so OCR is unchanged.
3. **Own rate limit** `bookPages`, 240 a minute per user. A spread every two seconds with the next spread preloaded
   needs about 60 page requests a minute, the whole `global` allowance.
4. **Reading position in Postgres**, table `BookReadingPositions` (user, book key, PDF page, updated), unique on user
   and book. Browser storage was rejected because it would not follow the user across devices. Saved about a second
   after the last turn, so flicking through does not write every page. A failed save is logged and never stops reading.
   The user id comes from the signed-in session, never from the URL.
5. **Chapters from 5etools**, printed page plus `BookCatalog.PageOffset`. PDF bookmarks were rejected because five
   books have none. Chapters without a page are skipped.
6. **Entries from `books/canonical`**, accepted only, reduced to name, type and page, and cached per book with
   FusionCache. The full file is released after reading rather than kept in memory.
7. **Page count** comes from a new extractor route, cached per book.
8. **Groups**: 2024 rules and 2014 rules by `BookCatalog.Version`. Worlds are ERLW, EGW, GGR, VRGR, SCC and SCAG, marked
   by a new catalog property rather than a second list.
9. **URLs**: `/library`, and `/library/{key}?page=N` with N a printed page.
10. **Icons**: inline SVG copied from Lucide (ISC licence), in one Razor component.

If the extractor service is down, covers and pages show the "page not available" message and the rest of the app works.

## Risks / Trade-offs

- [Wrong `PageOffset` sends chapters to the wrong page] → check one chapter and one entry per book, live, all 19.
- [A route that renders on demand loads the CPU] → fixed sizes, disk cache, own rate limit, sign-in required.
- [19 covers at once on first open] → small images, loaded lazily, cached after the first time.
- [Window resize between one and two pages] → decided in CSS, so there is no server round trip.
- [Disk use] → at most about 3 GB if every page of every book is read; 766 GB is free.

## Migration Plan

1. Rebuild `book-extractor`, then `app`; the migration adds one table at startup.
2. Rollback: redeploy the previous images. The extra table and cached JPEGs are harmless.
