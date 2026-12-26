# Design

## Context

- `app_can_write_hero` lets the hero's owner, and a Co-DM for the Owner's hero, add a version (`HeroSnapshots`). `HeroStates` may be changed by the Owner and
  Co-DMs for every living hero of the campaign.
- `CampaignHistoryEntries` are inserted, changed and deleted by the Owner and Co-DMs under row-level security.
- `HeroEditor` works out every managed number again on save, so a corrected item or score also corrects what depends on it.

## Decisions

### One checked function writes everything

`app_correct_hero` (`SECURITY DEFINER`) saves the version, the hit points and the history entry in one transaction, or nothing. It takes the campaign's fight
lock (7007), then checks: the caller is Owner or Co-DM of a live campaign; the hero is in it and not the caller's; no open session; no running fight; the
newest version is the one the page read. It answers with a word (`Changed`, `NotAllowed`, `InSession`, `InFight`, `Stale`, `Gone`), like `app_hero_mark`.

Not chosen: widening `app_can_write_hero` to every DM. A DM could then save a version without an entry.

### The entry is text, made by the server

C# compares the two sheets (`SheetChanges.Between`, a pure function) and writes one line per changed value: "Strength: 15 → 16", "Equipment: + Shield, − Rope".
What the app works out by itself (`Derived`, `LevelHistory`, `Baseline`) is not listed; a worked-out number that changed is. Text can be read for ever, also after
the sheet's shape changes. Nothing changed means nothing is saved, and the page says so.

### Secret items

Everyone who opens the campaign reads the History, so an entry must not name a secret item, nor a value a secret item may have moved. What moved a number can't be
told reliably (worn armour kept under the catalogue's name, capped additions, hand-typed sheets), so it is never asked. When either sheet, before or after, has a
secret equipment line, the open entry holds only values no item can move: race, classes, background, alignment, experience points, spellcasting ability, spell
slots, spells, proficiency lists, languages, features, choices and the open equipment lines. Everything else (ability scores, armour class, worn armour and shield,
speed, initiative, spell save DC and attack, hit points, proficiency bonus, attunement) goes into a second entry with `Secret = true`, in the same transaction. The
list is of what is open, so a value added later is secret until someone lists it. A hero without a secret line has everything in the open entry. The secret entry's
read rule: the hero's owner, the campaign's Owner and Co-DMs, admins; after the hero is deleted the DMs and admins.

The typed reason may name or describe a secret item, so with a secret line it goes only into the secret entry (which then may hold the hero and the reason alone),
and the open entry looks the same as one saved without a reason. The page tells the DM beforehand who will read the reason. A version whose correction is only
secret has no label, as a secret gift's. The title holds the hero's name only. The answer to the DM and the live messages are the same in all cases.

### A player's editor left open

A save from an editor (`editedFrom`) is refused when a correction was saved after the version it was opened from (`app_hero_corrected_since`), or the History would
say something that is no longer true. What was typed stays on the page. Saves that start from the newest version (level-up, gift, hand-over) are not concerned.

Coins are not on the sheet and are changed in the "Now" panel, so a correction never names them.

### Automatic entries are locked

New columns `Kind` (`Written`, `Correction`), `Secret` and `HeroId` (cleared when the hero is deleted). The row-level rules for insert, update and delete by a person apply to
`Written` only. The entry has no session, because none is open. The date is the DM's own day, as for a written entry.

### Who did it

The entry keeps the writer's id. The name is shown to members only; readers of a public campaign see the entry without it, as for the names on the hero cards.

### A dead hero

Its sheet can be corrected. Its hit points can't: "Mark alive" is the way back.

### A sheet that can't be read

It can't be corrected; the player repairs it on the hero's page. A sheet marked `Filtered` is never the base of a correction either.

## Risks

- A forgotten open session blocks corrections. The page names it and offers "End session", with the same question as on the Sessions tab.
- The player edits the hero at the same moment: whoever saves second is told that the hero changed, and what they typed stays.
- A long list of changes is cut at the entry's 20,000 characters, with the number of lines left out.
