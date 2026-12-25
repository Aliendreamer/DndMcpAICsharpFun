# item-charges Specification

## Purpose
How many charges a magic item has, how they are spent and come back, all from the books, with one counter for each copy.

## Requirements

### Requirement: Charges come from the books

The maximum, what comes back and what happens at the last charge SHALL come from the book files' `itemCharges`, each entry
with the book's own sentences. The hero's edition SHALL pick the entry; an item only the other edition has SHALL use that one.
An item without a printed number SHALL have no counter.

#### Scenario: A wand

- **WHEN** a hero owns a Wand of Fireballs
- **THEN** the hero's counters show 7 of 7 charges for it

#### Scenario: No printed number

- **WHEN** a hero owns a Luck Blade
- **THEN** no charge counter is shown for it

### Requirement: A counter for each copy

Each copy of a charged item SHALL have its own counter. The hero's owner and the campaign's Owner and Co-DMs SHALL be able to
spend one or more charges and give charges back, never below zero or above the maximum. A new copy SHALL start full.

#### Scenario: Two wands

- **WHEN** a hero with two such wands spends 3 charges of the first
- **THEN** the first shows 4 and the second 7

#### Scenario: More than it has

- **WHEN** someone spends 5 charges of a copy with 4
- **THEN** it is refused and the copy keeps 4

### Requirement: Spent charges survive changes of the sheet

Saving, levelling, revealing or re-packing SHALL NOT refill an item. Removing a copy SHALL drop destroyed copies first, then
the last ones. An item removed altogether and added again SHALL start full.

#### Scenario: A new version

- **WHEN** a hero with a half-used wand is saved with another weapon added
- **THEN** the wand has the same charges as before

#### Scenario: Revealed

- **WHEN** a used secret item is revealed
- **THEN** it keeps its charges

### Requirement: A long rest is the next dawn

A long rest, the party rest included, SHALL give back what the book says to every copy that is not destroyed, with dice the
server rolls, never above the maximum. A preview SHALL name the dice, not a result. A short rest SHALL give nothing back.

#### Scenario: A rested wand

- **WHEN** a hero whose wand has 0 of 7 finishes a long rest and the server rolls 1d6+1 as 5
- **THEN** the wand has 5

#### Scenario: Never

- **WHEN** a hero with a used Ring of Three Wishes rests
- **THEN** the ring stays as it was

### Requirement: The last charge

When a spend empties a copy and the book has a rule for it, the app SHALL apply it in the same step, roll the d20 where the
book asks for one and show the face and the book's sentence. A destroyed, spoiled or changed copy SHALL be marked, take no
spend or give-back and stay on the sheet until removed.

#### Scenario: A one

- **WHEN** the last charge of a wand is spent and the d20 shows 1
- **THEN** the page says it crumbles and the copy is marked destroyed

#### Scenario: A twenty

- **WHEN** the last charge of a Staff of the Magi is spent and the d20 shows 20
- **THEN** the staff gets charges back and is not marked

### Requirement: Charges work in a fight

While the hero is in a running fight, charges SHALL be spent and given back on the Game table without waiting for the fight's
end, and the sheet SHALL NOT change.

#### Scenario: In a fight

- **WHEN** a player whose hero is a fighter spends the last charge and the d20 shows 1
- **THEN** the copy is marked destroyed and the hero has no new version

### Requirement: Charges go with a given item

Giving an item SHALL move the charges of the given copies to the receiver in the same step, or move nothing. When the copies
differ and not all are given, the giver SHALL choose which.

#### Scenario: A used wand

- **WHEN** a hero gives a wand with 2 of 7 charges
- **THEN** the receiver's wand has 2

#### Scenario: One of two

- **WHEN** a hero with a full and a used wand gives the used one
- **THEN** the receiver has the used one and the giver keeps the full one

### Requirement: A secret item's charges stay secret

Who may not see a secret item SHALL NOT see its counter, its rest preview, its name or a count that includes it, in any page,
log entry, export or refusal.

#### Scenario: Another player

- **WHEN** another player opens a hero who owns a used secret wand
- **THEN** no counter for it is shown

#### Scenario: The rest log

- **WHEN** the party rests and only a secret item recharges
- **THEN** the log entry mentions no charges

### Requirement: Attunement refuses nothing

An item that needs attunement and is not attuned SHALL show its counter marked "not attuned", and its charges SHALL be usable.

#### Scenario: Not attuned

- **WHEN** a hero carries a Wand of Fireballs without being attuned to it
- **THEN** the counter says "not attuned" and a charge can be spent

### Requirement: A copied hero starts full

A hero copied to another campaign SHALL have every charge full and no copy marked. Export and import SHALL keep the charges.

#### Scenario: A copy

- **WHEN** a hero with a used wand is copied
- **THEN** the copy's wand is full and the original's is unchanged
