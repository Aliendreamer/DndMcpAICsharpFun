# The other three Cosmere books as records

## Why

`cosmere-handbook-records` (roadmap 68, part B2) made records of all four main books, but only the Stormlight Handbook was checked.
The Stormlight World Guide, the Mistborn Handbook and the Mistborn World Guide have 191 open questions. Almost all of them are
rules the reader lacks, not unclear places in the books. Some mistakes raise no question at all, like the Mistborn metal charts.
This is parts B3 to B5 in one spec, because the three books need the same kind of work (owner, 2026-12-27).

## What Changes

- **Stat blocks are complete.** Every printed line gets its field: immunities, surge skills, metallic art skills, numbers with a
  star, what opportunities and complications do. All printed stat blocks are found.
- **The Mistborn Handbook's own things are read.** The era of a talent, item or power, the basic power of each metal, requirements
  with "or", and tables with group rows.
- **The metal charts are read** as what they say, one entry per metal, instead of broken pieces of titles.
- **The index of a world guide becomes entries with their pages**, and is checked against those pages.
- **A new check for silent mistakes:** a name that looks like a piece of a word is asked about.
- **Places, peoples and history stay sections** under the book's headings. Nothing guesses what is a person or a place.
- **Questions with known answers** for the later evaluation of the chat are collected while the pages are open.

## Capabilities

### Modified Capabilities

- `cosmere-book-records`: what the world guides and the Mistborn Handbook add to it.

## Non-goals

- Cosmere in the search or the chat, its persona and the evaluation itself: the next spec.
- Heroes, dice and fights with these records (A1 to A4).
- Adventures and the smaller books (B6).

## Impact

- **Book extractor:** only `bookextractor/cosmere/`. The D&D reader and its results do not change.
- **Books:** the records of all four books are made again; the owner's answers for the Stormlight Handbook stay. New
  `overrides.json` files and one file of questions, all encrypted in git.
- **App:** no new page, table or route.
