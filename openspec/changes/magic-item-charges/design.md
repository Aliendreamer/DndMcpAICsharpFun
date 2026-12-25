# Design

## Context

- Items are lines of the sheet (`EquipmentLine`: name, quantity, carried, typed weight, secret). A line has no id, the app
  joins equal plain names when it reads a sheet, and a changed line is a new `HeroSnapshots` version.
- What a hero has used up is one `HeroStates` row. A running fight refuses a new sheet version but not a state change.
- "Feature uses" is the model: a list in the book files, a rule table, pure rules, only what is spent is kept.
- `app_hero_hand_over_item` (`Migrations/20261225201916_HandOver.cs`) moves lines between two sheets in one transaction.

## Goals and non-goals

- Goal: a charge spent stays spent, whatever happens to the sheet, until the books give it back.
- Goal: nobody learns of a secret item from a counter, a preview, a log entry or a refusal.
- Non-goal: telling two copies apart by anything but their number. They have no identity in the sheet.

## Decisions

**D1. The books.** A book file's `itemCharges` entry is `entityId`, `charges`, `regain` (`"1d6+1"`, `"all"`, a number, or
none), `when` (`Dawn`, only with `regain`), `lastCharge` (`die` 20 or none; outcomes `on` 1 or 20 with `Destroyed`,
`LosesMagic`, `Changes` or `Regains`) and `sentences`. "Rebuild rule tables" writes `ItemCharges` rows (edition, name, source
book, rule, needs attunement). A line's name finds the entry of the hero's edition, else of the other one, as `WeightBook`
does. No "+N" fallback. *Why:* no item name or number in code, and a reviewer can check each entry against its sentence.

**D2. An item without a clear number gets no entry and no counter** (14 entries: the Figurines of Wondrous Power, Luck
Blade, Nine Lives Stealer and the Eye and Hand of Vecna, each in both guides; the Teeth of Dahlver-Nar; the Gray Bag of
Tricks; and the artificer infusions Armor of Magical Strength, Mind Sharpener, Radiant Weapon and Repulsion Shield, which
are class features stored as lore). The player can use an own counter. *Why:* nothing is guessed.

**D3. Spent charges live in `HeroStates.ItemCharges`** (jsonb), not on the line: a list of
`{ Name, Secret, Copies: [ { Spent, Gone } ] }`. The key is the trimmed name (ignoring case) and the secret mark. `Copies` is
positional: copy 1 is the first; a missing position is a full copy; trailing full copies are not stored. How many copies
there are is the sum of the quantities of the sheet's lines with that key, never stored. *Why:* the state may change during a
fight and needs no new version; equal names that merge or split (carried, weight) keep one set of copies; secret and open
copies are numbered apart, so what another player sees does not depend on a secret one.

**D4. One trigger keeps the state in step with the sheet.** `AFTER INSERT ON HeroSnapshots` (`SECURITY DEFINER`), per name:

1. Copies beyond the sheet's count for a key move into free places of the same name's other key. So "Reveal" keeps the count.
2. What still does not fit is dropped: destroyed copies first, then the last ones.
3. A name the sheet no longer has loses its entry. An unreadable sheet changes nothing.

It sets `UpdatedAt` when it changed something. *Why:* sheets are written by the app, by `app_hero_give`, `app_hero_reveal`,
the hand-over and repair. One trigger covers them all. So an item removed and added again starts full; that is also the way
to undo a wrong destruction. Renaming a line starts full too.

**D5. The hand-over moves the charges inside the same function.** `app_hero_hand_over_item` gets a ninth argument,
`copies integer[]` (0-based, or null for the last ones); the old signature is dropped. It takes those positions from the
giver's key, appends them to the taker's key with the same secret mark, and updates both state rows **before** it inserts
the two versions, so the trigger finds them fitting. A wrong number of positions, a double or one out of range is `Changed`.
Both rows are locked already, and a refusal of the worn or attuned rule rolls everything back. *Other way:* a second function
for the charges. It would need all the same checks, and the trigger would have dropped the giver's copies before it ran.

**D6. Secrets.** Every `HeroNow`, rest preview and rest result is built from the sheet the caller may see
(`SecretItems.For`); writes use the whole sheet. Who sees: the hero's owner, the Owner, Co-DMs and admins, asked of the
database. `HeroRepository` also removes secret entries from `Hero.State` for others, and an export writes only entries of
items in the exported sheet. Spending writes no log entry. A rest's log line counts charges of open items only, as a number
without names. A step for an item the caller can't see is `NotAllowed`, like any item they don't have.

**D7. Dawn is a long rest**, the party rest too. `RestRules.Long` recharges every copy that is not destroyed; dice are rolled
by the server, and a preview names the dice instead of a number. A short rest does nothing. A dawn without a rest is entered
with plus. *Why:* the app has no clock; the owner accepted this.

**D8. Spending and the last charge.** `HeroStep.SpendCharge` and `RestoreCharge` don't wait for a fight. When a spend
empties a copy, the server rolls the d20 in the same locked step (like a wait's dice), applies the outcome and returns the
face with the book's sentence. `Destroyed`, `LosesMagic` and `Changes` mark the copy `Gone`: nothing is spent from it,
nothing comes back and plus refuses. A rule without a die marks it at once. The sheet is not touched, so it works in a fight.

**D9. Attunement** is shown ("not attuned") and refuses nothing.

**D10. Copying a hero** makes a fresh `HeroStates` row, so every charge is full and nothing is destroyed, as with everything
else that was used up. Import and export carry the charges like feature uses.

## Risks

- Two copies removed by hand: the app can't know which; it keeps the used ones in front and drops destroyed ones first.
- A charge changed between opening the give form and pressing: the chosen copy moves with its charges of now.
- A counter the books don't list (typed or variant names) does not appear. The data task lists what was left out.

## Migration

New table, column, trigger and function; no data to convert. After deployment an admin runs "Rebuild rule tables". Rolling
back drops them and restores the eight-argument function.
