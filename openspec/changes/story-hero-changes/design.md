# Design

## Context

- `HeroStateRules.Apply` takes one `HeroStep` and gives the next state or a refusal, pure. `HeroStateAccess` locks a hero's
  row and saves it. `RewardGiftRepository` shows the pattern for many heroes at once: lock 7007, then the rows by id.
- `app_hero_give` adds one item as a new version. Experience is on the sheet, so it needs a new version too.
- `StoryRepository.SaveAsync` writes a story in one transaction under lock 7005.

## Decisions

**D1. The words of the tags.** Read by plain code, one thing per line, a hero by its whole name as in `#roll`:

```text
#hp Mira -7
#hp Mira +5
#hp Mira 12
#spent Mira slot 1 x2
#spent Mira pact x1
#spent Mira hit die d8 x2
#use Mira Rage x2
#xp each 300
#xp shared 1200
#xp Mira 300
#treasure Mira: 50 gp, Potion of Healing x2, Cursed Ring (secret)
#treasure party: 120 gp, 3 sp, Rope x2
```

`-7` loses, `+5` regains, `12` is what the hero has now (temporary hit points are used up then). Without `x`, the count is 1.
`each` gives everyone the amount, `shared` divides it and rounds down; `#xp 300` alone asks which one is meant. "Everyone" is
the story's `#with`, or who joined the open session; with nobody there, the line asks.

**D2. The changes are applied in the order of the text**, to what the hero has now, by `HeroStateRules.Apply`, so the limits
are those of the hero page. A change that can't be made (no slot left, a hero who is former, dead, in a fight or has an
unreadable sheet) is listed as not saved, with the reason, and does not stop the story. A name or a number that can't be read
asks, as in part 1.

**D3. The tick.** Each change of a hero has one, per hero for `each` and `shared`. It is on, except when
`HeroStates.UpdatedAt` falls on or after the story's day (both as the browser's days): then the hero has been played or
edited since, the tick is off and the line says so. The DM can tick it. An unticked change is left out, and the later ones of
that hero are worked out without it. A share of `#xp shared` stays the same when somebody else is unticked.

**D4. What was shown is what is saved.** The save carries each touched hero's `UpdatedAt` from the preview. Under the locks a
different one, a fight or a changed standing answers `Changed`, nothing is saved and the preview is made again.

**D5. One new version per hero.** `app_hero_receive(hero, seen, items, xp)` adds all items (name, quantity, secret) and the
experience in one version, with every check of `app_hero_give`. Coins, hit points, slots and uses go through the hero's state
row. The stash's hand-out uses the same function.

**D6. Items.** A name the books know is taken as the books write it. Another name (`The miller's key`) is kept as written,
with the tick off and the words "not in the books". `+1 Weapon` asks for the exact item, as rewards do. `(secret)` works only
for a hero, by the rules of secret items; the stash has none.

**D7. The stash** is `CampaignStashes` (campaign, coins, updated) and `CampaignStashItems` (campaign, name, quantity, added),
at most 200 lines. Every member reads it, a watcher of a public campaign and players of other campaigns do not. The Owner and
Co-DMs of a live campaign write. Row-level security decides. Handing out to an active hero is one transaction under lock 7007
then the stash's row then the hero's; a running fight of that hero refuses it. It is announced as `CampaignPart.Stash`.

**D8. The log.** Experience is a new kind `Experience`, the stash a new kind `Stash` (put in, taken out, handed to a hero).
Treasure of heroes uses the kinds `Reward` (coins) and `Gift` (items), with the session's title as origin. Entries made by a
story carry the story's session and time, and the badge. Hit points, slots and uses get no entry, as at the table. No entry,
label, count or refusal hints at a secret item.

**D9. Locks.** 7007 (fight), then 7005 (session), then the stash's row, then the heroes' rows by id. 7007 is taken only when
the story changes a hero or the stash.

## Risks

- A story of an old day changes the hero of today. The tick is off then, and the preview shows before and after.
- `#use` counts features and own counters. A charged item asks to be counted on the hero page, because its last charge rolls
  a d20 there.
