## Why

Roadmap 6: on the Scratchpad (and the Game table, which shares `EncounterPanel`) a built encounter is one line —
"Medium · Total XP 4100 / Monsters: 1× Mammoth, 1× Giant Shark". The mix ignores terrain (an arctic mammoth with an
underwater shark), there are no stats to run it, no way to try another mix, and the right panel is mostly empty.

## What Changes

- Monsters get their **environment** (arctic, coastal, desert, forest, grassland, hill, mountain, swamp, underdark,
  underwater, urban, planar…) from 5etools: `environment` joins the programmatic fill list for Monster, then
  `fill-fields` + `ingest-entities` for mm14 and mm24 (add-only canonical diff).
- The encounter builder takes an optional **environment**. Given one, candidates must list it. Given none, it picks
  one environment that enough candidates share (never `underwater` unless asked) so every monster belongs to the same
  terrain; the chosen environment is returned and shown.
- `EncounterPanel` gains an **Environment** select (Any + the list), shows **one compact card per distinct monster**
  (count ×, name, CR, AC, HP, type, the chat's monster card on expand), and a **Reroll** button (same settings, a
  different mix). The result list scrolls inside the panel; the page does not.

## Capabilities

### Modified Capabilities

- `encounter-design`: generator honours an environment and keeps one terrain when none is given.
- `scratch-surface`: the built encounter shows cards, the environment and a reroll.

## Impact

- `Features/Ingestion/FivetoolsIngestion/FieldFillAllowlist.cs`, `books/canonical/mm14.json`, `mm24.json`.
- `Features/Encounters/*` (generator, monster source, design service), `CompanionUI/Components/EncounterPanel.razor`,
  `wwwroot` CSS. Chat `build_encounter` tool is unchanged (no new parameter).
