# Tasks: chat formatting and entry cards

## 1. Formatted answers

- [ ] 1.1 Markdown to safe HTML with Markdig. Verify: tests for bold, lists, tables, raw HTML, images and link schemes.
- [ ] 1.2 Formatted assistant bubbles in the theme. Verify: screenshots at 1280 and 390 px, wide table included.

## 2. Picking and saving cards

- [ ] 2.1 Card picker over the turn's tool results. Verify: tests for types, naming, one-word names, the limit of three
  and the chat's edition.
- [ ] 2.2 Save the ids with the answer, additive migration. Verify: Postgres tests for save, reload and an old answer;
  the migration touches only `ChatTurns`.

## 3. Cards

- [ ] 3.1 Stored entry to card values for each type. Verify: tests on real entries of every type, with missing fields.
- [ ] 3.2 Small and open card with page link. Verify: screenshots at both widths; mouse and keyboard; page panel.
- [ ] 3.3 Entry store down. Verify: the chat opens without cards.

## 4. Whole-feature checks

- [ ] 4.1 Build, full test suite, format and markdown lint all clean.
- [ ] 4.2 Security review of the Markdown output.
- [ ] 4.3 Live: ask about one monster, one spell and one item, after asking the owner about the graphics card; also
  click "Read in book" (left over from `book-library-reader`).

## Workflow follow-up

- Archive the change, then start part 3 (the remaining pages).
