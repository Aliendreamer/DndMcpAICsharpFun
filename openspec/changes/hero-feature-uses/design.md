# Design

## Where the numbers come from

138 class and subclass features of the two Player's Handbooks name a rest in their rule (spellcasting not counted). Measured 2026-12-23 by name:

| Source | 2014 class (19) | 2014 subclass (26) | 2024 class (34) | 2024 subclass (59) |
| --- | --- | --- | --- | --- |
| Foundry | 10 | 5 | 26 | 7 |
| Aurora Legacy | 14 | 21 | 27 | 53 |
| MPMB sheet and its imports | 9 | 20 | 0 | 42 |
| **Any of them** | **15** | **23** | **31** | **54** |

- 99 of the 123 are in two or more sources. In 93 of these they agree whether a short rest gives something back. The 6 others are 2024 features that get
  one use back on a short rest, which Aurora writes as text.
- **Our own book decides.** Each entry needs the sentence of our book that says it. The sources find and check it; they are never the reason.
- An entry is taken without a look by hand only when two sources and the sentence agree. All others are read one by one.
- Only numbers are taken. Foundry's items are CC-BY-4.0 (credit in the README). The MPMB sheet is GPL-3.0, and Aurora and the imports state no licence:
  none of their text or code is copied. Their files are read as data and never run.
- Species and feats are collected the same way; how many there are isn't measured yet.

## The 15 no source has

No source has a use count for these that the comparison could read by name. The rule of each is in our books, and each was found online too
(2026-12-23): eleven in the texts of the sources above or in a class guide, four on other pages (D&D Beyond, Wargamer, a copy of the 2014 text). The
check corrected one: Phantasmal Creatures counts per spell.

| Feature | Edition | Rule | Handling |
| --- | --- | --- | --- |
| Sorcery Points | 2014 | all back on a long rest | counter, maximum from the class table |
| Dread Ambusher | 2024 | Wisdom modifier times (at least once), long rest | counter |
| Signature Spells | 2024 | each of the two spells once, short or long rest | a counter per spell |
| Phantasmal Creatures | 2024 | each of the two spells once without a slot, long rest | a counter per spell |
| Master Transmuter | 2014 | the stone can't be remade before a long rest | one use, long rest |
| Font of Inspiration | 2014, 2024 | Bardic Inspiration also comes back on a short rest | changes that counter (2 of the 15) |
| Improved Warding Flare | 2024 | Warding Flare also comes back on a short rest | changes that counter |
| Sorcerous Restoration | 2014 | 4 sorcery points back on a short rest | changes that counter |
| Song of Rest | 2014 | allies who spend Hit Dice on a short rest regain extra | the rest dialog adds the die |
| Greater Divine Intervention | 2024 | after Wish, no use for 2d4 long rests | the player says so; the counter waits that many long rests |
| Read Thoughts | 2014 | not again on the same creature until a long rest | no counter: it is per creature |
| Instinctive Charm | 2014 | not again on the same attacker until a long rest | no counter: it is per creature |
| Blessing of the Trickster | 2024 | the blessing lasts until a long rest | no counter: a duration |
| Bastion of Law | 2024 | the ward lasts until a long rest | no counter: a duration |

## Decisions

1. **The list `featureUses`** in the book file, beside `tables` (not a field on each entry: `get_entity` hands those to the chat). One entry per counter: feature name, from which level, how many, what a short rest gives back, what a long rest gives back, the
   sentence it rests on. "How many" is one of: a number, a number by level, a column of the class table, the proficiency bonus, an ability modifier (at
   least one), or a multiple of the class level (Lay on Hands).
2. **"Changes a counter"** is its own kind of entry, so Font of Inspiration changes Bardic Inspiration and nothing in the code names a feature.
3. **A shared pool is one counter.** Channel Divinity options share theirs. A hero who is both Cleric and Paladin gets the uses the multiclass rule of
   their edition gives, checked in the book when it is built.
4. **Two columns on `HeroStates`** (no table of its own) store only how many are used, per stable key (like `ChoiceKeys`), and the own counters. The maximum is worked out from the sheet each time.
5. **Choosing on a rest**: Arcane Recovery and Natural Recovery let the player pick slots up to the limit in the rule. They are a step in the rest dialog.
   The 2014 rule says "once per day"; the app has no game clock, so it comes back on a long rest, as in 2024.
6. **Own counters**: a name, a maximum and what each rest gives back, at most 20 per hero. They are marked as own. An imported hero file gives them new
   ids, so none can stand in for a counter of the books.
7. **Without a clear number** the feature is listed as "count not in the books" with a button to add an own counter.
8. **A feat taken twice** (2024 Magic Initiate, `repeats`) has a counter for each taking.
9. **Variants of other books** that replace a trait (Chromatic Dragonborn, Tiefling (Zariel), Half-Orc (Mark of Finding) ...) are named in `notFor`, so
   they do not get its counter. Their own traits are not counted yet: only the two Player's Handbooks are.
10. **A long rest** also clears what was spent of a counter the hero does not have now, waits excepted.
11. The level-up recording test must not change: this field changes no sheet.

## Risks

- A wrong number is worse than none. A test reads every entry's sentence in our book, and the list of all counters by class and level is a recorded file, so
  each later change shows in the diff.
- `phb14.json` and `phb24.json` are written only through the app container, additions only.
