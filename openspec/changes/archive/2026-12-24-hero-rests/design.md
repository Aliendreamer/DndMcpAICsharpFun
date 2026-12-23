# Design

## The rules

From the entries `phb14.rule.short-rest`, `phb14.rule.long-rest`, `phb24.rule.short-rest` and `phb24.rule.long-rest`.

| | 2014 | 2024 |
| --- | --- | --- |
| Needs | long rest: at least 1 HP | both rests: at least 1 HP |
| Hit Die on a short rest | roll + Constitution, never below 0 | roll + Constitution, at least 1 |
| Long rest: hit points | all | all |
| Long rest: Hit Dice | half of the total, rounded down, at least one | all |
| Long rest: exhaustion | one level less, if the hero ate and drank | one level less |
| Long rest: temporary HP | gone | gone |
| Spell slots | long rest | long rest |
| Warlock slots | short or long rest | short or long rest |

Temporary HP ending on a long rest is in the chapters on damage and healing.

"At least one" Hit Die (2014) is not in our book text; it comes from later printings. It matters only at level 1.

## Decisions

1. **`RestRules` is pure**: state, sheet and edition in, new state and a list of changes out. The page shows that list before the rest, and the same
   function does the rest, so the preview can't differ.
2. **Dice are rolled by the server** (`CryptoRandomSource`), one at a time, because the rules let the player decide after each roll.
3. **A short rest is open until it is finished.** Each rolled die is saved at once, so closing the browser loses nothing. The rest gives its other benefits
   when it is finished. Cancelling keeps what was rolled and gives nothing else.
4. **2014, several die sizes, long rest:** the largest dice come back first. The player can change that in the dialog.
5. **Food and drink (2014)** is a tick box, on at the start, shown only when the hero is exhausted.
6. **"One long rest a day" isn't enforced.** The app doesn't know the time in the game. The dialog shows when the hero last rested.
7. **Party rest**: the DM ticks heroes, all at the start. A long rest is done at once for those who may take it, and names those who may not. A short rest
   opens one for each hero; players roll and finish their own, and the DM can finish it for everyone.
   - The card lists what comes back, from one read of the whole party: under the long rest question one line per ticked hero, and under the open short
     rests what finishing gives. A hero that changed since its line was shown is not rested ("changed meanwhile").
   - A second short rest call leaves a hero alone whose open rest is in a party entry already; the new entry names only the others, and there is none
     when there are no others.
8. **No rest in a fight.** A hero in a running fight can't start one. When a hero with an open short rest joins a fight, the rest closes as if cancelled.
9. **Journal**: one entry per rest with the names and what each hero got back; a party rest is one entry. Practice heroes have no log. Exact hit points
   aren't in the entry of a public campaign beyond what its readers already see on the sheets.
10. **Who**: as for the current state. A party rest needs the Owner or a Co-DM.

## The dialog

```text
Short rest – Alda, Fighter 5                HP 21/44
Hit Dice left: 4 of 5 (d10)
[Roll a d10 +2]     rolled 7, +9 HP         HP 30/44
Comes back when you finish:  2 warlock slots
                              [Cancel] [Finish rest]
```

## Risks

- A long rest pressed by mistake can't be undone. The preview and a second press guard it, and every value can be set by hand in the panel.
