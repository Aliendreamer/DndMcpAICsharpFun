# Design

## Context

`CharacterSheet.Equipment` is a `List<string>`; the same name twice means two pieces. Attunement, weapons and armour find an item by its name. What changes while playing is on
`HeroStates` and needs no new version; what a hero owns is on the sheet and makes one.

What was found about weights (2026-12-25):

| Source | What it has | Use |
| --- | --- | --- |
| Our books | nearly all weapons and armour, most gear; 19 magic items say their weight in the text (dmg14) | first choice |
| 5etools (on file) | 410 of 934 magic items (DMG, XDMG, XGE, TCE); an item missing in one edition is often there in the other | second |
| Foundry `dnd5e` packs (2024 items marked CC-BY-4.0) | 65 of the 280 names that are still missing: cloaks 2 to 3 lb, belts, boots and bracers 1 lb; rings and spell scrolls 0 | third, with credit |
| Aurora, MPMB imports (no licence stated) | about 25 more, among them fillers (Daern's Instant Fortress: 1 lb) | only as a number that a second source or the plain object confirms |
| Open5e | 0 for everything unknown | not used |

No official rule was found for magic items without a weight.

## Decisions

1. **A line, not a second list.** `Equipment` becomes a list of lines: name, quantity (1 to 9,999), carried (yes by default), own weight (empty by default). A converter reads the old
   names; equal names become one line with their number. One list can't get out of step with itself; a second list beside the names could.
2. **Coins are current state.** Five numbers on `HeroStates`, changed by steps like hit points (owner of the hero, the campaign's Owner and Co-DMs), so buying a drink makes no new
   version. Roadmap 50 (treasure) can use them later. 50 coins weigh 1 pound in both editions.
3. **Where a weight comes from**, first match wins: the weight typed on the line; the item's own entry in our books; the list `itemWeights`; for "Plate Armor +1" the plain item.
   Otherwise the weight is unknown.
4. **`itemWeights` in the book files**, like `featureUses`: item, weight, source, and for a weight from our own text the sentence. Loaded into Postgres by "Rebuild rule tables", so
   nothing is embedded again. The numbers are gathered once by a script and checked by hand; none is in code. For an item of one edition a number of the same edition wins over the
   other's, and an item that can be of any kind ("any light, medium, or heavy armor") stays unknown. A 0 is only entered where Foundry has 0 in both editions for a ring or a spell scroll; any other 0 means unknown.
5. **The limit** is Strength times 15, doubled by a trait that says so ("count as one size larger", the Bear's Aspect of the Beast). These traits are found by their name on the sheet;
   a test compares the names with the books.
6. **Over the limit**: the books let a hero drag up to twice the limit at a speed of at most 5 feet. The app treats everything over the limit so, and above twice the limit adds that the
   hero can't move this much. Nothing is refused: the page tells, the table decides.
7. **The variant** is a switch of a 2014 campaign, for its Owner, like Bastions in 2024. A practice hero and a 2024 campaign use the plain rule.
8. **Order of speed**: a condition that stops the hero gives 0; else the sheet's speed, less the variant, then exhaustion, and last the 5 feet. The sheet's own number never changes.
9. **One pure class** (`CarryingRules`) works out total, limit, speed and disadvantage. The hero page, the Game table and `RollService` ask it; nothing is stored.
10. **What is in a bag**: the app doesn't model containers. Things in a Bag of Holding or on a mule get the mark "not carried".

## Risks

- Old saved heroes: a line that can't be read would make the whole sheet unreadable. The converter is tested with every shape a saved hero has had, and with old export files.
- A total that looks exact but misses items: the unknown ones are always named beside it, and being under the limit is then said to be without them.

## Not part of this

- Weight of mounts and vehicles, containers, automatic buying and selling, treasure (50), and the speed penalty of heavy armour for a low Strength, which the app doesn't apply today.
