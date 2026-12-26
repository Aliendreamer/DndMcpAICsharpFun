# Plan

Read `design.md` first; its names and signatures are binding. Tests: only those named here, at the lowest place.

## Task 1: the table keeps the rounds (`.wt/rounds`)

**Step 1, contracts, own commit** (task 2 starts from it): `Features/Combat/FightLine.cs` (D1), `CombatLogPayload` with
`IReadOnlyList<CombatRoundLog>? RoundLog = null, bool FromStory = false`, `Combat.LinesJson` and `Combat.FromStory`, a
migration, `FightLineJson.Write` / `Read` (enums by name; what can't be read is an empty list, never an exception).
`GetHistoryAsync` returns `PastFight(long Id, string Name, int Round, DateTime? EndedAt, bool FromStory)` and a new
`GetLinesAsync(combatId, campaignId, userId)` reads one fight's lines, both behind `CanReadAsync`.

**Step 2:** `FightLines.Of(FightState before, FightCommand? command, FightState after)` returns lines without numbers of
their own; the actor gives them `Seq` (highest + 1) and stores them in the same `FightChanged`. `FightRules.Apply` adds
`Lines` and removes `Dropped`. Every way into `Store` goes through it: `Change`, `Follow` (gives nothing), reconcile and adds.
`SyncFightAsync` writes `LinesJson` only when lines changed; `LoadFightAsync` reads it.

**Step 3:** `FightLineTexts.ForPlayers(lines, combatants)` and `ForDm(lines)`, both giving `CombatRoundLog`s;
`CombatService.EndCombatAsync` puts the first into the payload.

**Tests:** one table for `FightLines.Of` (each kind, and each command that gives nothing); undo drops its lines and keeps
later ones; the limit; an old journal and snapshot without the new fields still load (`FightRecoveryTests`); lines survive a
restart from the journal and from the rows; `ForPlayers`, one table with each secret of D6; a player and a viewer read no
line from `Combats` (row-level security); the log entry of an ended fight.

## Task 2: a fight from a story (`.wt/story-fight`, from task 1's contracts)

`Features/Campaigns/Stories/StoryFights.cs` (pure) reads fighters and rounds into `StoryFight(int Line, string Name,
IReadOnlyList<FightLineName> Fighters, IReadOnlyList<FightLine> Lines, string? End, IReadOnlyList<...> HeroSteps)`;
`StoryPlanner` puts `Fights` into the plan and one `StoryChange.Fight` per hero into the changes; `StoryRepository` adds the
rows of D10. Limits: name 200 characters, 40 fighters, 500 lines, a text line 500 characters.
`FightLineTexts.ForPlayers` makes the log entry, as at the table.

**Tests:** one table for the four forms with commas; each name problem; `DmOnly` for a hidden fighter and for a digit; hit
points in order with one tick; the save: rows, session, badge, nothing at all after a refusal, saved again is refused.

## Task 3: pages (after 1 and 2)

`FightRounds.razor` draws a list of `CombatRoundLog` under a "Rounds" button that opens and closes, used by the log, the
journal, "Past fights" (reads the lines when opened) and the tracker during the fight. The preview lists a fight with its
rounds as everyone will read them, "DM only" marks, and the heroes' ticks as part 2 shows them.

**Tests:** a player's page never asks for the DM's lines; the preview shows "DM only".

## Task 4

One review by the strongest model for secrets, data loss and running fights over the update; fix; deploy.
