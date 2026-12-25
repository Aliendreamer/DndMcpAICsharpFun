# Design

## Context

- `HeroGiftRepository` (magic items from the DM) and `RewardGiftRepository` (rewards) already add items to a hero through
  the checked function `app_hero_give`. Both are for the Owner and Co-DMs only.
- Row-level security lets a player write only their own heroes. The receiver belongs to someone else, so the database has
  to do the writing in a checked `SECURITY DEFINER` function.
- Items are lines of the sheet (`EquipmentLine`: name, quantity, carried, typed weight, secret) in the newest
  `HeroSnapshots` row; coins are on `HeroStates`.

## Goals and non-goals

- Goal: what one hero loses, the other gets, always exactly once.
- Goal: no message, count or refusal tells a player about another hero's coins or secret items.
- Non-goal: an undo. The receiver gives it back the same way.

## Decisions

**D1. Two database functions, no sheet from the app.** `app_hero_hand_over_item(giver, taker, seen, item, quantity)` and
`app_hero_hand_over_coins(giver, taker, coin, amount)`. The app sends only which item and how many. It never sends a finished
sheet, or a player could write anything on another player's hero. *Other way:* let the app work out both sheets and check
them in the database. That is more code and easier to get wrong.

**D2. What the functions check, in this order.** Signed-in user; both heroes in the same live campaign, and not the same
hero; the caller is the Owner or a Co-DM, or a Player who owns the giving hero; the campaign's fight lock (7007); the
standing of both heroes; neither in a fight; both `HeroStates` rows locked, lower id first, so two heroes giving to each
other at once can't block each other.

**D3. The item is named by what it is, in the version the page showed.** The app sends name, carried, typed weight and
secret mark, never a line number: the app joins equal plain names when it reads a sheet, so its third line may be the
fifth in the database. The function adds up the matching pieces and takes them in order; every other entry stays as it
was. `seen` is the version shown. If the hero was saved in between, the answer is "changed" and nothing moves. The
receiver's newest version is read inside the function, so a change there never stops a gift.

**D4. Joining lines.** At the receiver the quantity joins a carried line with the same name, the same typed weight and the
same secret mark, up to 9,999; else it becomes a line of its own. This is what `EquipmentLines.Add` does, plus the typed
weight, which travels with the item. What is given arrives as carried.

**D5. Worn and attuned items are refused, by a pure rule in C#.** Armour class and other numbers are worked out in C# when
a hero is saved, so the database can't take armour off correctly. `HandOverRules` looks at the version `seen`, and the
function only acts on that version, so the two can't differ. Refused: the last piece of the worn armour's name; while a
shield is in use, the last shield or the one whose bonus counts (`MagicVariantName.ShieldBonus` takes the best); the last
piece of an attuned item. The text says what to do ("Take it off first"). Not covered: the few items that change a number
without attunement (the manuals and tomes). There the number follows at the hero's next save, as with a DM's gift today.

**D6. The log entry is written by the function**, in the same transaction, as the new kind `HandOver`. For a secret item it
is `Hidden` with `ForHeroId` = the receiver. Its payload names the item under `Item`, so the existing "Reveal" opens it.
The names of the new versions ("Gave …", "Got … from …") stay empty for a secret item, as `app_hero_give` does.

**D7. Refusals about the receiver say little.** A full purse and a sheet that can't be read answer with the same text,
"… can't take that now", for who may not see that hero's coins.

**D8. Live pages.** One announcement after the commit: `Party` for both heroes and `Log`.

## Risks

- A player can fill another hero's sheet with junk. Accepted: the owner decided against asking first, and the log names
  the giver.
- The item exists for a moment in both versions' history. Older versions stay as they were; that is how history works.

## Decided by the owner (2026-12-25)

1. **A dead hero's things:** the DM may hand them out while the hero is dead, "only if it is not resurrected". The standing is
   read under the campaign's fight lock, which raising a hero takes too, so the two can't cross. A raised hero is a living
   one again and the normal rules hold; what was given away before stays given.
2. **Coins in the log:** everyone who reads the log sees how many were given; no one sees what is left in a purse.
3. Earlier the same day: a player gives from their own hero, the DM between any two; the other player is not asked; a
   secret item stays secret; coins too.
