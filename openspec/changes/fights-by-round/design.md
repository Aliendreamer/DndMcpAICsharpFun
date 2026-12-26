# Design

## Context

- `FightActor` decides a command with `FightRules.Decide`, journals one `FightChanged`, applies it, and writes the rows about
  a second later (`SyncFightAsync`). `Combats` is read by the Owner and Co-DMs only.
- The end of a fight writes one `Combat` log entry that everyone reads, already without hidden fighters and monster numbers.
- The table knows whose turn it is and who was hit, not who hit.

## Decisions

**D1. One line per thing that happened**, structured, not text, so the two versions are made from the same data:

```csharp
public enum FightLineKind { Hurt, Healed, Down, Dies, Stable, SaveMade, SaveFailed, Gains, Loses, Joins, Leaves, Missed, Text }
public sealed record FightLineName(long? Id, string Name, string? PlayerName, bool Hidden, bool IsPlayer);
public sealed record FightLine(
    int Seq, int Round, FightLineKind Kind, FightLineName? Turn, FightLineName? Who, int? Amount = null,
    Condition? Condition = null, string? Text = null, FightLineName? By = null, bool DmOnly = false);
```

`Turn` is the fighter whose turn it was; `By` (who hit) and `Text` only come from a story. Names are kept as they were then.

**D2. Made by a pure function** `FightLines.Of(before, command, after)` from the fight before and after a change. Only a hit
or a heal gives `Hurt` or `Healed`, with the amount as typed; a new maximum, a correction of death saves or a new name gives
nothing. A death failure the DM adds gives `Dies` when it kills; a corrected count never does. A condition that runs out gives `Loses`. A fight that starts gives nothing, a fighter that comes later `Joins`.

**D3. Undo takes the lines back.** `HpStep` carries the numbers of the lines its hit made, and `UndoHp` drops them.

**D4. Kept in the fight.** `FightChanged` gets `Lines` and `Dropped`, `FightState` gets `Lines`, all optional, so fights that
run during the update go on. At most 500 lines; then one `Text` line says that the rest is not kept.

**D5. Two columns on `Combats`:** `LinesJson` (nullable text) and `FromStory`. The sync writes the lines when they changed,
and a fight that comes back from its rows has them. A list of fights never reads `LinesJson`.
*Other way:* a table of lines would need its own policies and the undo would have to delete rows.

**D6. What everyone reads** is made once, at the end, by the pure `FightLineTexts.ForPlayers`, and stored in the log entry:
`CombatLogPayload` gets `RoundLog` (a list of `CombatRoundLog(int Round, IReadOnlyList<string> Lines)`) and `FromStory`. It
leaves out a line whose fighter was hidden then or is hidden at the end, and a `DmOnly` line; it uses the name players see at
the end; it has no number on a monster; a turn of a hidden fighter is not named (the line stays: the players saw at the table that something acted). During the fight players see no list. Once the lines reached the limit, it also leaves out what names a fighter of the table without a row, which may have been hidden later.
`FightLineTexts.ForDm` writes the full words. No other code turns a line into words.

**D7. The tags of a fight.**

```text
#fight Goblins at the mill
#fighters Mira, Thorn, Goblin x3, Assassin (hidden)
#round 1
Mira hits Goblin 1 for 7
Goblin 2 hits Thorn for 5, Thorn heals Thorn 3
Assassin misses Mira
#round 2
Goblin 1 down
The others flee through the window.
#end The miller is free
```

A fight runs from `#fight` to `#end` or the next `#fight`; other tags may stand between. Fighters are heroes of the campaign
by whole name, or any other name; `x3` makes Goblin 1 to 3. In a round each part between commas is read: `A hits B for N`,
`A heals B N`, `A misses B`, `B down`. `B` must be a fighter, or the line asks; "Goblin" asks when there are three. `A` may
be anything ("The trap"). Any other words are kept as text. A second "hits", "heals" or "misses" in one part, or kept words
with "hits", "heals", "loses", "takes" or "regains" and a number, ask; a fighter's name holds no number but a count at its
end, up to 40.

**D8. What stays with the DM.** A part that names a hidden fighter, and text that holds a digit (it may tell a monster's hit
points), are `DmOnly`. Each word of a hidden fighter's name counts, however short, unless a shown fighter's name has the
same word ("of", "the", "a", "an", "and" and numbers never count). The preview marks them "DM only" and shows the rest as everyone will read it.

**D9. Hit points.** The parts about one hero in one fight are one change, `StoryChange.Fight`, with one tick, before and
after, applied in order by `HeroStateRules`: a hit is damage, a heal heals (at full it changes nothing), `down` is 0. It
obeys all the rules of part 2 (tick off when the hero changed since, a hero in a running fight or dead is refused). 0 hit
points do not mark a hero dead.

**D10. What a pasted fight stores:** an ended `Combats` row with `FromStory` and its lines, without fighters' rows, and the
log entry with the story's session and time, in the story's transaction.

## Not in this part

Who hit whom at the table (it would need a pick for each hit), spells used, editing the lines, marking a saved encounter as
defeated from a story, and "Find the tags" for fights: there a fight stays history text.

## Risks

- A line made for players is a new way for a secret to leak. One function makes them, with a test for each rule in D6 and D8.
- More is journaled and kept in memory for each fight. The limit in D4 holds it down.
