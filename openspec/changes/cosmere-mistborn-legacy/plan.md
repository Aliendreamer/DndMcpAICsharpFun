# Mistborn Legacy: implementation plan

> **For agentic workers:** REQUIRED SUB-SKILL: superpowers:executing-plans. The coordinator builds it alone: all of the reader's changes meet
> in the same few files.

**Goal:** An admin reads Mistborn Legacy in the Library and asks about it in the Cosmere tab; nobody else sees anything of it.

**Spec:** `proposal.md`, `design.md`, `specs/` in this folder. Branch: `cosmere`.

## Global constraints

- No sentence, table, picture or entry's name of a Cosmere book in code, tests, commit messages or logs. Tests use made-up names; labels a rule
  must know ("chapter 1") are allowed.
- Nothing is guessed: what the reader can't place is a question or stands in the report.
- Fonts, sizes and colours stand only in `styles.py`, symbol shapes only in `symbols.py`.
- The records of the 16 books stay byte for byte the same, except for differences named with their rule and shown to the owner.
- Each rule has its failing test first. Everything runs on the processor.

## Review focus

1. A white heading on a picture that is no map (a chapter's opening page): must stay a heading.
2. A real action symbol near a map: must stay.
3. A sign with a word on a page without a map (an advertisement, a flowchart): as before.
4. A chapter whose real title is printed "chapter 7": must stay a chapter.
5. A handout that runs over two pages: one record.

## Tasks

- [x] **1. Keep a reading of all 16 books** from before the first change, to compare with at the end (`~/.cache/cosmere-trial/reader`).
- [x] **2. Maps.** `furniture.map_words` and the types in `styles.py`. Pages to get right: PDF 26, 72, 74, 85, 109, 112, 116, 121, 131, 140, 144, 153,
  171, 172, 188, 260, 264. Done when none of their place names is a record and page 140's table stands under its section.
- [x] **3. Handouts.** The small chapter line in `styles.py` / `headings.py`. Pages 246 to 257. Done when each title has its own text.
- [x] **4. Boxes and captions.** `records/sections.py`. Pages 103, 112, 126, 142, 149, 164, 165.
- [x] **5. Compare** 25 pages with their entries, then the 16 books with task 1's reading.
- [ ] **6. The owner's answers**, the result, the four questions, the normal app (`tasks.md`, parts 2 and 3).
