# Bastions — design

## Intent

2024 DMG Bastions in the app, for planning and for play. The owner wants a planner that works out a Bastion's
**options** (which special facilities a character qualifies for), **bonuses** (what each facility gives) and
**price** (gold and building days), and can also **run the Bastion at the table** (Bastion turns, orders, events)
when the campaign uses Bastions. A party can combine Bastions, so a Bastion is its own record, not part of a hero.

## Goals

- A Bastion is its own record owned by the user, shaped like heroes: a sidebar "Bastions" list page, New Bastion,
  Delete, a detail page with breadcrumbs, a toolbar above the tabs, one-screen layout, ⓘ on every worked-out number.
- Three modes, switchable at any time:
  - **For fun** — no hero linked: the user sets a level (5–20) and ticks what the character can use (arcane focus,
    holy symbol, druidic focus, any spellcasting focus, skill expertise, Fighting Style / Unarmored Defense).
  - **Linked** — one or more 2024 heroes of level 5+ linked; each hero brings its own special facilities.
  - **In a campaign with "This campaign uses Bastions" ticked** — linked + the Turns tab.
- **Planning** (all modes):
  - Special facility slots per contributor by level: 2 at 5, 4 at 9, 5 at 13, 6 at 17 (Special Facility
    Acquisition table). Each special facility can be chosen once per Bastion unless its text says otherwise.
  - Qualification: facility level ≤ contributor level and its prerequisite met; non-qualifying facilities show
    greyed with the reason.
  - Basic facilities: the first two are free (one Cramped, one Roomy); more can be added and enlarged at the DMG
    prices (add Cramped 500 GP / 20 days, Roomy 1,000 / 45, Vast 3,000 / 125; enlarge Cramped→Roomy 500 / 25,
    Roomy→Vast 2,000 / 80). Totals of gold and building days are shown.
  - Each facility shows space, hirelings, orders, and its benefits (the book text, rendered readably).
- **Play** (ticked campaign only):
  - "Take a Bastion turn": each contributor gives orders to their own special facilities (order + one of that
    facility's options, options gated by level where the book says so), or issues **Maintain** for the whole Bastion,
    which rolls the d100 Bastion Events table (app roll or a typed roll, like HP rolls) and shows the event.
  - A turn log (turn number, in-game day, orders and options, rolls, results, gold in/out).
  - **Stores**: a shared list on the Bastion of produced items and gold; "Give to hero" moves an item onto a linked
    hero's Equipment.
- Hero page shows a small link to the hero's Bastion(s); the campaign page lists the party's Bastions when ticked.

## Non-goals

- Bastion map / squares layout drawing.
- Facility bonuses applied to hero sheet values (they are mostly prose: charms, crafting choices) — shown as text.
- Facilities from Heroes of Faerûn / Forge of the Artificer (books not in the corpus; roadmap 0d).
- Bastion turns for practice (no-campaign) Bastions.
- 2014 edition (Bastions are 2024 only).

## Anti-goals

- Rules written as code tables. Facilities, prices, order options and the events table come from
  `books/canonical/dmg24.json` (owner rule: canonical JSON from 5etools is the base).
- Using the chat model / GPU for any of it.
- A window that scrolls.

## Constraints

- Stack as for heroes: EF Core Postgres (`AppDbContext`, migration), repositories via `IDbContextFactory`,
  Blazor Server pages, FusionCache for cached data, deterministic engine with unit tests, real-Postgres
  Testcontainers tests for persistence.
- Ownership: a user only sees and edits their own Bastions; linking only their own heroes and campaigns.
- 2024 only: only 2024 heroes / 2024 campaigns can be linked.
- Data edits to `books/canonical/dmg24.json` are add-only, marked `_handAddedFields`, diff-checked, committed,
  then re-embedded with `ingest-entities` (book 20).

## Approaches

1. **Own records + rules engine reading the book data (chosen).** Bastion tables in Postgres (facilities and
   Stores as JSON on the Bastion, turns as rows); a `BastionEngine` like the level-up engine works out slots,
   qualification, prices, totals and open order options from the dmg24 data. Supports shared and no-hero Bastions.
2. **Bastion inside the hero sheet.** Rejected: can't represent party (shared) or "for fun" Bastions.
3. **Chat-model planning.** Rejected: slow, can invent rules, needs the GPU.

## Owner decisions

- Planning + play, like heroes ("same way we can plan and use").
- Play is gated by a campaign tick box "This campaign uses Bastions".
- Produced goods go to the Bastion's **Stores**, not straight onto a hero (a Bastion can be linked to different
  heroes or campaigns).
- A Bastion can be shared by several heroes (party combines Bastions) or have none ("just calculate for fun").

## Stages

1. **Data** (dmg24 JSON from 5etools `bastions.json` and `book/book-xdmg.json`):
   - the 6 basic facilities (Bedroom, Courtyard, Dining Room, Kitchen, Parlor, Storage) as `BastionFacility`
     entities;
   - `facilityType` (basic/special) on all facilities;
   - structured prerequisite (5etools `prerequisite`), `space` list (which sizes the facility can have);
   - structured order options per facility (order, option name, level needed, GP cost / days where the text gives
     them), parsed from the 5etools entries;
   - the Bastion Events d100 table, the basic-facility add/enlarge price tables and the Special Facility
     Acquisition table as `tables` entries.
2. **Planning:** Bastion records, links, "for fun" level and focus ticks, Facilities / Summary / History tabs.
3. **Play:** campaign tick box, Turns tab, turn log, Maintain + events, Stores and "Give to hero".

## Left to the builder

- Exact table/column names and the JSON shape of facilities and Stores.
- How the order-option fields are parsed from 5etools entries (as long as the result lives in the JSON).
- Layout details within the established hero-page look.

## Builder-check answers (calls marked "my call" are the designer's, for the owner to check)

1. **Contributor inputs** (my call): a linked hero contributes from its latest snapshot — level, and prerequisites
   worked out from the sheet, read-only like every computed value: spellcasting focus from class (Sorcerer, Warlock,
   Wizard → arcane; Cleric, Paladin → holy symbol; Druid, Ranger → druidic; Artificer → tool), skill expertise from
   the sheet, Fighting Style / Unarmored Defense from features. The focus ticks exist only in "for fun" mode.
   Slot counts refresh when the hero levels.
2. **Changes after the fact** (owner, already agreed): facilities a contributor no longer qualifies for (lower level,
   mode change, a fun Bastion linked to a lower hero) are kept and flagged, never silently deleted; the user removes
   them. Unlinking a hero removes the facilities that hero brought, after a confirmation; the turn log keeps them.
   Each special facility records its contributor (hero id, or none in fun mode) (my call).
3. **Prerequisites:** the 29 XDMG special facilities use only four prerequisite kinds in 5etools — spellcasting focus
   (arcane/tool, holy/druid, any), skill expertise, and "Fighting Style or Unarmored Defense" — so all are checked.
   An unknown kind (future books) is allowed with a warning (my call).
4. **Order options and gold** (my call): structured where the book gives numbers (option, level needed, GP, days,
   quantity). Magic-item crafting cost and days come from the DMG "Crafting Magic Items" rarity table, added to the
   JSON from 5etools like the other tables. Where the book gives no number, the turn form asks the user to type it.
   Gold in/out is computed from those values.
5. **Turn timing** (my call): a turn is 7 in-game days by default; the Bastion stores its own turn length (the DM
   may change it) and a day counter that each turn advances. An order whose work takes longer than one turn marks
   the facility busy until the turn it finishes; its product reaches Stores then. Maintain rolls once on the Bastion
   Events table; event effects that need a choice (e.g. pay the bribe) are recorded as a choice on the turn.
   Special cases (attacks lasting several turns) are shown as text, not simulated.
6. **Stores** (my call): typed — items use the same catalog names as hero Equipment (including "Plate Armor +1"),
   with a quantity; gold is a number. "Give to hero" moves one item into that hero's Equipment; gold is split by
   hand.
7. **Links** (my call): a Bastion has at most one campaign. In a campaign it can link only that campaign's 2024
   heroes; outside a campaign it can link any of the user's 2024 heroes (practice heroes included). Turns need the
   campaign's box ticked. Unticking hides Turns and keeps the log.
8. **Starting basic facilities** (rules): the user picks the two free basic facilities, one Cramped and one Roomy.
