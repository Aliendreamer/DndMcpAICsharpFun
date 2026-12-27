# Design

## Context

Looked at on 2026-12-27: all open questions of the three books, and 21 of their pages. Page numbers are the printed ones.

| Book | Records | Open | Cause |
| --- | --- | --- | --- |
| Stormlight World Guide | 1,002 | 45 | unknown lines and starred numbers in stat blocks; one block not found (Focused One, 213) |
| Mistborn Handbook | 2,503 | 129 | basic powers looked for in trees, "or" in requirements, group rows (262), the era mark in names |
| Mistborn World Guide | 1,301 | 17 | the line "Metallic Art Skills"; defences that differ from the formula |

Wrong without a question: the metal charts (Mistborn World Guide 12 to 19, Mistborn Handbook 169 and 170), an index letter as a rule
with its entries as text, and "Era 1" as the whole text of a rule.

## Goals

- Every record of the three books is right or asks. No silent mistake that the new checks can find.
- The Stormlight Handbook keeps its records and answers, apart from changes named in the report.

## Decisions

### 1. One spec for three books

Chosen by the owner on 2026-12-27 over one spec each. The books share their build, so a rule is written once and tried on all four.

### 2. A stat block keeps what is printed

- New fields: `immunities`, `surgeSkills`, `metallicArtSkills`, and `opportunities` for the part under that heading.
- A number with a star is the number, and the attribute is named in `reducedWithoutArmor`. The star's meaning is in the block's own
  text ("marked with an asterisk"). Without such a sentence the star is a question.
- **Defences are kept as printed** (owner). In 8 blocks they differ from 10 + two attributes. The check stays, since it also finds
  reading mistakes. These 8 are compared with the page and approved.
- An unknown line still asks, so the next book can't lose one silently.

### 3. The era is a field

The Mistborn books mark talents, items and powers with "ERA 1" or "ERA 2". The mark becomes `era` and leaves the name and the text.
Without a mark there is no `era`: the reader does not write "both".

### 4. Basic powers have no tree box

Each metal's section prints its basic powers (Burn, Store, Tap and the like) before its talents. The check "no tree has a box" is
for talents that name a requirement; a basic power names none. If a tree does have a box for one, the two are compared as before.
A box without a printed symbol is still a box (Synchronized Assault, 104).

### 5. Requirements as printed

"Athletics 2+ or Thievery 2+" is one requirement with two ways. A requirement in plain words ("you have no other Snap") stays words
in `other`, without a question. Where the book has a printing mistake ("Deduction +1", a colon for a semicolon), the record asks, and
an admin corrects it.

### 6. Charts

- **With sentences** (Mistborn World Guide 12 to 19): one record for each tile, named by its metal, placed under the chart and its
  group. A title printed over two pages is one title.
- **Only drawings and names** (Mistborn Handbook 169 and 170): left out for the reason `chart`. The same facts are in the tables
  beside them (168 and 171).

### 7. Lore stays sections

A world guide's chapters give rules placed under their headings, as now. The books do not mark what is a person, a place or a group,
so a kind for them would be a guess. The headings are enough for the contents, the search by name and a later search by meaning.

### 8. The index is checked

Appendix entries of the form "name: page" become `term` records, as in the handbooks. A term that is not on its page asks.

### 9. Broken names ask

A name asks when it starts in lower case, or when one of its words stands nowhere else in the book's running text or index and is
the end or the beginning of a word that does. This is the check that would have found "hemical Metals".

### 10. Questions for the evaluation

`books/canonical/cosmere/questions.json`, encrypted: 40 questions, ten a book, half of them about rules. Each has the question in our
own words, the facts a right answer must name, the book and the printed page. They are written while a page is compared, and a second
reader checks each against its page. The next spec decides how they are run.

### 11. Decided while building (2026-12-27)

- **An era goes down.** A mark on a heading or on a part's banner counts for everything under it; a nearer mark wins. Two parts of one
  name in two eras are two records.
- **Hidden words are left out.** Words wholly under something drawn over them, and text for screen readers, are not what the page
  shows. The report counts them as `hidden`.
- **A merged cell gives its value to each row its frame spans.** Only the frame says so; an empty cell is never filled from above. The
  tier of a level table stays a question, since the Stormlight Handbook's answer hangs on it.
- **A picture's caption is an aside**, never a rule's own words. So is a quote beside a rule.
- **A starred defence is printed without the armour.** Three blocks of the Stormlight World Guide differ from the formula for that
  reason and are approved; with the 8 of decision 2 these are 11 differences in 10 blocks.
- **A chart that is only a picture** (Rosharan Moonrises, 83) and a title page (Appendix) ask once, and an admin approves them.
- **The shared tile of Atium and Lerasium** (Mistborn World Guide 17) is a note of its chart, no entry.
- **Printing mistakes corrected:** three requirements and one page number in the Mistborn Handbook, one page number in the Mistborn
  World Guide, two in the Stormlight World Guide. Each correction names its reason.

## Risks

- **A new rule breaks a finished book.** All four books are compared before and after each group of rules; every difference is
  explained by a rule.
- **The checks are quiet and the record is wrong.** A fresh reviewer compares at least 40 records of each book with the pages, chosen
  where mistakes are likely.
