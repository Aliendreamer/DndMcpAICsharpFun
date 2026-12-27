# Design

## Approaches

**What of a magazine is searched.** (a) Everything: a question about a weapon would find an interview that praises it. (b) Pages with the
rulebooks' fonts: the reader would guess, and the adventure uses the same fonts. (c) **Chosen:** a short list of game pages per magazine
in the reader. It is a decision, not a guess, and one line to change.

**The Starter Rules.** (a) Leave the book out of the search: its 19 own entries would be missing. (b) Compare the texts: 169 entries say
the same in other words. (c) **Chosen:** kind and name decide, and the full book wins. When the full book is not there, the short one
answers.

**The world.** (a) From the title: works for four books only. (b) From the text: a guess. (c) **Chosen:** the admin says it when adding
the book. The migration gives the books already there the world of their title.

## Decisions

- `CosmereWorld` is an enum (`Stormlight`, `Mistborn`, `Several`), nullable on `IngestionRecord`: null for D&D, required for Cosmere. A book of
  more than one world gives entries without a world, as today for an unknown one. More worlds are coming (Elantris, 2028, owner
  2026-12-27): a new one is one value of the enum and its name in the tools' text.
- The pair "short book, full book" stands once, in the catalog's code, by slug. The rule is applied where searchable entries are chosen, so
  the fill, the search and the tools agree.
- Game pages stand in `records/magazines.py` by slug, as printed pages. A page outside them gives no record and is counted in the report
  under its own reason, so nothing is lost silently. Contents and Library search come from the blocks and keep every page.
- Titles for the app, which make the file names: "Stormlight Starter Rules", "Advanced Adversaries", "Welcome to Roshar",
  "Welcome to Scadrial", "Chasmfiend Magazine 1", "Chasmfiend Magazine 2".
- Questions the reader can't settle go to the owner, as for the main books. Answers given before hold for the same kind of question.
