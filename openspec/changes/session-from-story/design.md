# Design

## Context

- `SessionRepository.AddPastAsync`, `HistoryRepository.AddAsync` and `NoteRepository.CreateAsync` each open their own
  connection, so calling them one after another can't be all or nothing.
- Row-level security lets the Owner and Co-DMs of a live campaign insert sessions, history entries and log entries, and
  anyone who may write notes insert their own.
- `CampaignSessionPlayers` and `CampaignSessionHeroes` are written only by `SECURITY DEFINER` functions, and only for the
  session that takes people now.

## Goals and non-goals

- Goal: the DM sees what will be made before it is made.
- Goal: a saved story is complete, or nothing of it exists.
- Non-goal: an undo, pickers in the preview (the DM corrects the text), keeping an unsaved text after leaving the page.

## Decisions

**D1. A tag starts a line.** The words above plus those of the later parts are known. A block runs to the next tag. A line
that starts with `#` and a letter but is no known tag is listed as a problem, so a typo never disappears into the text
above it. Lines before the first tag are listed as not saved.

```text
#session 2026-12-20 The mill at night
#with Mira, Thorn
#history The old mill
The party found the miller tied up.
#note The miller lied
He has the cellar key.
#roll Mira Perception 17
```

**D2. Parser and planner are pure.** `StoryParser` cuts the text into blocks; `StoryPlanner` matches names and checks
limits. The page only draws the plan. Names match whole hero names, ignoring case; heroes of every standing, since a hero
may have been there and died since.

**D3. One transaction, its own inserts.** `StoryRepository` adds the rows itself inside one
`CampaignWriter.RunInTransactionAsync`, as the user (never system mode), with the limits of the three repositories'
`Validate`. Lock `7005` (the session lock of `RunAsync`) is taken first. Pages are told once, after the commit.

**D4. Which session.** A story whose date is the open session's day goes into it (the DM can choose a new one instead).
Else a new session is made, ended at once: noon UTC of that day, or now for today, as "+ Add a past session" does. A date
in the future is refused. Every row carries the session's id, or the database would file it under the open one. Rows get
times 1 ms apart in text order, so the journal reads in story order.

**D5. Who was there.** For a new session `app_session_record(campaign, session, heroes)` writes the players and heroes. It
checks: signed in, live campaign, Owner or Co-DM, the session is this campaign's and ended, every hero is this campaign's
and its owner plays. Into the open session `#with` is shown as not saved: who is there is chosen on the Game table, and
writing it would also bring heroes into a running fight. Nothing shows the list of a past session yet; part 2 uses it.

**D6. A typed-in roll** is a log entry of kind `Roll` under the DM: the hero's name as roller, the words as label, the
number as total, no dice, `FromStory` in the payload. It gets no reroll (the table's actor does not know it). The dice
history is ordered by time, so a roll pasted for today shows as the newest.

**D7. The badge is stored, never guessed.** `CampaignSessions.FromStory` is set when a story makes the session; a session
played on the Game table stays unmarked when a story is pasted into it. A roll carries its own mark. Text: "From a story".
A pasted fight gets the same badge in part 3.

**D8. The same text.** `CampaignStoryPastes` (campaign, SHA-256 of the text with line ends and outer blanks normalised,
time) is written in the same transaction, read and written by the Owner and Co-DMs under forced row-level security. A hash
that is there refuses the save unless "again" is ticked. It is not tied to the session: deleting a session does not undo
what a second paste would double. The text itself is not stored or logged.

## Risks

- A `#history` block that names a secret item is read by everyone. The preview shows the text as it will be saved.
- A story in another format than the tags makes nothing; part 4 is for that.

## Later (decided by the owner 2026-12-25, do not ask again)

- **Part 2, what heroes got and spent:** `#hp`, `#spent`, `#use`, `#xp`, `#treasure`. Hit points, spell slots and Hit Dice
  change. A party stash, one per campaign: members read it, only the Owner and Co-DMs put in and hand out. Each hero
  change is ticked in the preview, but unticked when the hero changed after the session. Experience must say "each" or
  "shared".
- **Part 3, fights by round:** pasted fights and fights on the Game table keep each round. A pasted fight gets the badge
  "From a story". Players see rounds without monster hit points and without hidden fighters.
- **Part 4, a story without tags:** the model turns it into the tags; the DM reviews, then the same preview.
