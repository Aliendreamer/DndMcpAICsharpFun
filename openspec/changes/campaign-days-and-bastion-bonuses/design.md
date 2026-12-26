# Design

## Context

- `Bastion.Day` starts at 0 and grows by `TurnDays` with each turn (`BastionTurns.Resolve`, pure). Busy facilities and work
  in progress count in it. Nothing outside the Bastion reads it.
- "End session" already asks for a confirmation (`TableSession.razor`), and `RestRules.Long` is one pure call for the preview
  and the rest. A rest sets the temporary hit points to 0.
- The book: "By default, a Bastion turn occurs every 7 days of in-game time."
- Heroic Inspiration is not tracked anywhere in the app.

## Decisions

**D1. The day is a number on the campaign**, `Campaigns.Day`, starting at 1. No list of days: the log says who moved it and
when.
*Other way:* working the day out from sessions and rests. Then the app would decide, not the DM.

**D2. Only the Owner and Co-DMs move it**, through `app_campaign_move_day(campaign, expected, days)`. It checks the caller, an
archived campaign and the day the page showed, so two presses never count twice. `days` may be negative, because a wrong
number must be undone; the day never goes below 1. One `Day` log entry for each move, read by everyone who reads the log.

**D3. Two suggestions, both only a filled-in field.**

- "End session" gets "Days that passed", filled with 0. Ending and moving the day are one transaction.
- After a long rest of the party the rest's result shows "+1 day" for the Owner and Co-DMs. It is a button. A single hero's
  rest suggests nothing: others may not have slept.

**D4. The days of a session** are `CampaignSessions.FirstDay` and `LastDay`: the day at its start and at its end. While it is
open, the last day is the campaign's. A correction after the end does not change them, and older sessions have none.

**D5. A turn is due** when `Campaigns.Day - Bastions.LastTurnDay >= TurnDays`. `LastTurnDay` is a day of the campaign, set to
its day when the Bastion joins; a turn adds `TurnDays`, so three weeks away are three turns. `Bastion.Day` stays as it is for
work in progress. In a campaign the Bastion's owner can take a turn only when one is due; the Owner and Co-DMs always can. A
Bastion outside a campaign works as today.

**D6. What a facility gives is data.** The list `bastionBonuses` in `dmg24.json`: facility, when it is given (`longRest`,
`shortRest`, `order`), the option of the order, days, uses, the effect and the sentences it comes from. No code names a
facility. A facility without a clear bonus is listed with its text only.

| Effect | What the app does | Example |
| --- | --- | --- |
| `spell` | a use with the spell's link; pressing "Use" spends it, no slot | Sanctuary: Healing Word |
| `tempHp` | the rest gives them: a number times a level | Demiplane, Sanctum |
| `saves` | rolls two kinds on the server; those saves have advantage | Meditation Chamber |
| `skill` | the picked skill counts as proficient in rolls | Training Area: Skills Expert |
| `slot` | gives back one used slot up to a level | Sacristy |
| `text` | the book's words, shown while it lasts | Training Area: Battle Expert |

**D7. A bonus of a hero is a `Boon`** in `HeroStates.Boons` (JSON, at most 20): key, facility, the day it was given, the last
day, uses left, picks. **Whether it has ended is worked out from the campaign's day and never stored**, so a day set back by
the DM gives it back too. A write drops the ones that ended more than 30 days ago. The same one is never held twice: a rest
does not give it again, a turn's takes the place of the old one, since a weekly order ends on the last day of the week before.

**D8. Where the hero rested.** The app can't know it, so the rest asks: "Rested in the Bastion", shown only when the hero is
linked to a Bastion of this campaign that gives something for that rest. It is off by default. In a party rest the DM ticks it
for each hero. The log entry of the rest names what was given.

**D9. An order's bonus** needs a hero: the turn asks who gets it (the facility's hero is filled in) and writes the boon in the
turn's transaction. A hero in a fight gets it too: a boon changes nothing the fight holds. Demiplane and Sanctum put an effect
with a last day on the Bastion or the hero, and the long rest reads it.

**D10. The dice ask `BoonRules`** (pure) at the moment of the roll, as they ask `ConditionRules`. Advantage from a boon and
disadvantage from elsewhere cancel by the rules that are there.

**D11. A hero that leaves the campaign** keeps nothing: there is no day to count. Its boons are cleared in the same
transaction.

## Risks

- A forgotten day: nothing is due and nothing ends. The Game table and the campaign page show the day, and "End session" asks.
- Bastions of today: the migration sets day 1 and `LastTurnDay` 1, so nothing is due at once.
- Texts of the book with a break inside a sentence (Sanctuary): each entry quotes the corrected sentence, and a test compares
  it with the entry's text as the item charges do.
