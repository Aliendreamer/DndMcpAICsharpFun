# Fights, round by round

## Why

A finished fight leaves one line: its name and the number of rounds. Nobody can read back who fell when, and a fight played
away from the app can't be entered at all (roadmap 50, part 3).

## What Changes

- **The Game table keeps what happened** in each round: hits, heals, conditions, falls, death saves, who came and went.
- **A pasted story can hold a fight:** `#fight`, `#fighters`, `#round`, `#end`. Its rounds change the heroes' hit points,
  with one tick for each hero.
- **Everyone who reads the log reads the rounds** in the log and the session's journal, without numbers on monsters and
  without hidden fighters. The Owner and Co-DMs also read the full version under "Past fights" and during the fight.
- **A pasted fight has the badge** "From a story".

## Capabilities

### New Capabilities

- `fight-rounds`: what is kept of a fight's rounds, who reads what, and fights from a story.

### Modified Capabilities

None.

## Impact

- **Database:** two columns on `Combats`. No new table or policy.
- **Code:** `Features/Combat`, `Features/Combat/Live`, `Features/Campaigns/Stories`, the tracker, the log and the journal.
- **No change** to endpoints, the chat, the books or the graphics card.
