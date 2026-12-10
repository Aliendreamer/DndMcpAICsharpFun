# Tasks: book library and reader

## 1. Page images

- [x] 1.1 Extractor: `/page-image` takes `size=page|cover` (JPEG, cached) and a page-count route exists; default PNG
  unchanged. Verify: extractor tests cover both sizes, an unknown size, an out-of-range page and the PNG default.
- [x] 1.2 App: `GET /books/{key}/pdf-pages/{n}/image` with its own rate limit, plus `.http` and Insomnia entries.
  Verify: endpoint tests for signed-in, signed-out, unknown book, page and size, and the separate limit.

## 2. Book data

- [x] 2.1 Library list: catalog books with a stored PDF, grouped in three. Verify: tests for grouping and for a book
  without a PDF.
- [x] 2.2 Chapters from 5etools and accepted entries from the canonical files, cached. Verify: tests for page offset,
  a missing chapter file, and non-accepted entries left out.
- [x] 2.3 Reading position table, additive migration and repository. Verify: Postgres tests for save, reopen and two
  users on one book; the migration touches no other table.

## 3. Screens

- [x] 3.1 Sidebar: Library link and the icon set. Verify: screenshots at 1280 and 390 px.
- [x] 3.2 Library page with covers. Verify: screenshots at both widths, 19 books shown.
- [x] 3.3 Reader: spread, turning, page box, zoom, preload, resume. Verify: tests for the page arithmetic (cover alone,
  first, last, out of range); live check of keys, buttons and resume.
- [x] 3.4 Contents panel and entry search. Verify: live jump to a chapter and an entry; empty and no-chapter cases.
- [ ] 3.5 "Read in book" in the chat panel. Verify: live click opens the reader at the same page.

## 4. Whole-feature checks

- [x] 4.1 Build, full test suite, format and markdown lint all clean.
- [x] 4.2 Rebuild both containers; open one chapter and one entry in each of the 19 books and confirm the page is right.
- [x] 4.3 Confirm at 1280 and 390 px that the window never scrolls and no class is left unstyled.
- [x] 4.4 Security review of the new route, rate limit and reading positions.

## Workflow follow-up

- Archive the change, then start part 2 (chat formatting and entry cards).
