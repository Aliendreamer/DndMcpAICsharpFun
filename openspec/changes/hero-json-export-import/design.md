## Context

Owner pre-approved designs for this run ("designs ok", 2026-12-21). These are the coordinator's calls.

## Decisions

- **File format:** `{"format":"dnd-hero","version":1,"name":"…","edition":"2014"|"2024","sheet":{CharacterSheet}}`,
  indented, file name `<hero-name-slug>.hero.json`. The sheet is the hero's latest snapshot, serialized as the app
  stores it.
- **Export:** only heroes the user owns (read through `GetForUserAsync`/snapshots under RLS). In the browser through
  a blob download (JS helper); no HTTP endpoint.
- **Import:** `InputFile`, `.json`, at most 256 KB. Rejected with one plain message each:
  - not JSON, wrong `format`, `version` other than 1;
  - `edition` not exactly "2014" or "2024";
  - name blank or over 100 characters (trimmed);
  - no sheet, a sheet that does not deserialize, total level not 1–20, an ability score outside 1–30, a class level
    below 1, max HP below 1, AC outside 1–40.
- An imported hero is a **practice hero** of the importer, snapshot label "Imported". Nothing in the file chooses the
  owner, an id or a campaign; any extra properties are ignored.
- Imported sheets are not re-checked against the rules (spells known, features): it is the player's own sheet, like
  one they edit. The level-up planner and roll bonuses already read sheets defensively ("bonus unknown").
- Never log the file contents or the sheet.
