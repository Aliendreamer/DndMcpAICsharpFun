# Design

## What the owner decided (2026-12-27)

- The whole rulebook, not only what a hero needs.
- The deterministic way, and it can be run many times.
- Page pictures are kept, so that we can read a page as we do for D&D.

## What we know from the book (tried on 2026-12-27, on the result of B1)

| Tried | Result |
| --- | --- |
| Talents: a title followed by "Activation:" | all 334 "Activation:" lines belong to a talent |
| Names | 286 different ones; "Invested" stands there 9 times, once per order |
| Boxes of the talent trees against the talents | 463 of 468 match by name |
| Boxes that don't match | 1 needs "(Hunter Key)" removed; 4 are two names the book spells in two ways |
| Symbol in the box against the talent | differs for two talents (6 boxes) |
| Glossary entries with pages | 387 of 401 stand on a page they name (printed page + 4) |
| Defences are 10 + two attributes | 24 of 24, in 8 stat blocks |

Mistakes of the reader found on the way:

- "Chapter 2" and its like are read as an entry's title, under the last heading of the chapter before.
- A decorated title is doubled ("Elsecaller Elsecaller", "Radiant Path Radiant Path"), so what follows has a wrong heading.
- The label "EVENT" of a sample track is read as a chapter, and replaces chapter 9 for the rest of it.
- On some pages the heading above a group of talents is lost (Windrunner, Elsecaller).

## Approaches

1. **Rules over the reader's result (chosen).** A second step takes the blocks and builds records. It needs no PDF and no GPU, and
   gives the same answer each time. Trade-off: each kind of record needs a rule of its own.
2. **A language model reads each section.** Less code, but it can invent or drop words, differs from run to run and needs the
   shared GPU. Against "only the book proves the book".
3. **By hand.** Exact, but hundreds of entries per book, and nothing for the next book.

## Decisions

### 1. A step of its own, after the reader

`bookextractor/cosmere/records/` takes the blocks of a reading and returns records. It is part of "Read the book". It imports
nothing of the D&D reader.

### 2. Kinds of records

| Kind | Fields besides name, place and text |
| --- | --- |
| Talent | tree, activation, prerequisites (skill and rank, talents, other words), flavour, key talent or not |
| Heroic path, specialty | starting skill, key talent, talents of the tree |
| Radiant order, surge | surges, spren, ideals; attribute, talents |
| Ancestry, singer form, culture | benefits by level; what the form gives; expertise, names |
| Attribute, skill, expertise | attribute of a skill, what its ranks do |
| Level table | one row per level |
| Weapon, armour, equipment, vehicle, lodging, fabrial | the columns of their tables; traits |
| Trait, starting kit | its words; what is in it |
| Reward (companion, patron, title, Shard ...) | tier rows where the book has a table |
| Stat block | attributes, defences, health, focus, movement, senses, skills, features, actions |
| Condition, action, damage type, injury | the cost of an action; the rows of an injury table |
| Glossary term | meaning, "see", pages |
| Table | rows, for a table that is no other kind |
| Rule | every section that is none of the above, with its words and examples |

A field holds what the book prints. If a rule can't read a field, the field stays empty and the record gets a question.

### 3. A record's name is not enough

An id is made of the book, the kind, the place and the name: `stormlight-handbook.talent.agent.spy.mighty`. A surge's talent is
one record, although the trees of two orders print it. An id stays the same as long as the heading and the name do.

### 4. Every block has one record

A block belongs to one record. A tree's box belongs to its talent as the second print. Credits, the contents and advertising are
left out for a named reason. Any other block without a record is listed with its page. This is how we know the *whole* book is in.

### 5. Questions, never corrections

These checks run after each reading. A failed one puts a question on the record and changes nothing:

- **Second print:** name, symbol and required skill in a tree's box against the talent.
- **Names:** each talent named as a prerequisite, each trait in a table and each key talent has a record.
- **Glossary:** a term stands on a page it names.
- **Stat block:** a defence is 10 + its two attributes.
- **Complete:** a record of a kind has the fields that kind always prints.

### 6. Run it again at any time

Corrections and approvals are kept apart, in `<slug>.overrides.json`: the record, the field, what was read, what is right, and why.
A new run builds the records and applies that file. If the reader now reads something else at a corrected or approved place, the
record asks again and the correction stays. One whose record is gone is listed. A run that fails replaces nothing.

### 7. Page pictures

The pictures are made as for D&D: drawn once when a book is added, kept until it is deleted, and drawn again with "Render pages".
New is that the app shows them for Cosmere books:

- **Library:** a group "Cosmere". The reader works as it does today. The contents come from the book's own chapters and sections,
  and the search from the records' names.
- **Review:** the Review tab first asks for the game. For Cosmere it lists the records, those with a question first, and shows the
  page with the record's place marked, next to the fields.

`BookCatalog` stays D&D only, since it also decides what the chat may search. The Library finds Cosmere books by their record in
the database. The rule "nothing of a Cosmere book in the Library" in CLAUDE.md changes to: page pictures and names yes, search and
chat no.

## My calls, to be confirmed by the owner

| Question | Options | Pick |
| --- | --- | --- |
| Who can read Cosmere pages | every signed-in user as for D&D, or admins only | every signed-in user |
| Where the records are kept | files now, or database tables now | files; A2 knows which tables it needs |
| Who corrects | admins on the Review page, as for D&D | the same |

## The owner's answers to the book's questions (2026-12-27)

They go into `stormlight-handbook.overrides.json` as corrections and approvals. Pages here are the printed ones.

| Question | Answer |
| --- | --- |
| Slippery Target, Unleashed Entropy: "always active" in the entry, "special" in the trees | always active; approve |
| Overwhelm With Detail, Lingering Lightweaving: spelled otherwise in the trees | the entry's spelling; approve |
| Freechair: "unlimited charges" in the text, a dash in the table | charges are "unlimited" |
| Glossary, the section is plainly on a neighbouring page | correct it, the reason names the printed page: standard fabrial 262, long and short rest 299, first- and third-person roleplaying 287, Social 320, Surgeon 112, one-shot 11 |
| Glossary, the rest (running out of health or Investiture, passage of time) | as printed; approve |
| Level table: the tier is printed once per group | seen on the page: 1 for levels 1 to 5, 2 to 10, 3 to 15, 4 to 20, 5 from 21; fill it in |
| Level table, 21+: one cell is printed over "Skill Ranks" and "Talents Gained" | not asked; its text stands in both, as printed |
| Two boxes titled "Success" on one page | they turned out to be words of a flowchart, so they are no records; the report counts them as labels |

Entered on the Review page of a second copy of the app on 2026-12-27; no question of the Stormlight Handbook is open.

## Risks

- **A mistake that is the same in both prints** is found by nobody. So a sample of each kind is compared with its page by eye.
- **A field that is read wrongly but looks right.** The checks cover talents and stat blocks well, items and rewards less; those
  tables are small, so they are compared with the page completely.
- **Fixing the reader changes the readings of all four books.** They are read again, and the differences are looked at.
- **It can't be tried in the live app** until `cosmere` is in `main`. It is tried in a second copy with its own database, search
  index and no map bucket, as for B1.
