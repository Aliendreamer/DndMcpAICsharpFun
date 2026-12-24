# Design

## 2. A lost admin role

`UserStatusRevalidatingStateProvider` (open pages) and `KeycloakSignIn.ValidateCookieAsync` (requests) check, for a principal that carries `dnd-admin`, that
its Keycloak subject is still in the role's member list (`UserAdminService.AdminSubjectsAsync`, cached one minute). Not in it: the sign-in ends, and the
person signs in again as a normal user. A view as a user ends the same way when its admin lost the role (`ViewCheck.AdminInactive`). When Keycloak cannot be
asked the sign-in stays and a warning is logged: an outage must not sign the admins out. A new role still needs a new sign-in.

## 5. The same file twice

The SHA-256 of the uploaded file is computed at registration and kept in `FileHash` (the hash text ingestion ingests by today). A registered book with the
same hash refuses the upload and names that book. Rows without a hash are hashed from their file at that moment.

## 6. Armour class, speed, initiative

Only engine-managed heroes: a hand-typed hero's numbers stay as typed. Pure functions in `ValueBreakdown`/`CharacterResolutionService`; the breakdown texts name
each part.

| Feature | 2014 | 2024 |
| --- | --- | --- |
| Defense (fighting style or feat) | +1 AC in armour | +1 AC in light, medium or heavy armour |
| Draconic Resilience | base AC 13 + Dex without armour | base AC 10 + Dex + Cha without armour |
| Unarmored Movement (Monk) | the class table's speed bonus, without armour and shield | the same |
| Alert | +5 initiative | + proficiency bonus |

The Monk's bonus is read from the class table on file, never typed into code; without a table nothing is added. A shield alone is not armour for Defense. The best
base armour class counts, never two together. The hero is recognised by what the sheet already records: features, style picks, feats, subclass.

By hand: `ArmorClassAdjustment`, `SpeedAdjustment` and `InitiativeAdjustment` on the sheet, the difference from the worked-out number, like
`SpellSaveDcAdjustment`. The editor's AC, speed and initiative become fields; the page shows the same "(hand edit +1)" note. 0 is the default, so saved heroes do not
change until they are saved or levelled.

## 7. Level 19

The `epicBoon` step offers boons and the other feats of the edition, boons first; the key stays. A boon's increase may pass 20 (cap 30); any other feat keeps the cap of
20. The Ability Score Improvement (+2, or +1 and +1) is a feat in 2024 and can be taken too. A feat already on the hero is refused unless repeatable.

## Hit die of a new level

Asked for by the owner while this change was built: "we should make this our roll". "Rolled" gets a button and the server rolls; a face can no longer be typed. `LevelStep.HpRolled`
keeps the face also while the fixed value is used, so a level is rolled once. Only a level that is not saved yet can be rolled again, by loading the page anew. For a level already taken,
"Rolled" rolls and saves at once. Rolls typed before this change stay.

## 8. 2024 budgets

The book: "Spend as much of your XP budget as you can without going over." The rating is the smallest budget that covers the monsters: up to Low = Easy, up to Moderate =
Medium, above that = Hard. No monsters = Trivial. Above the High budget it stays Hard, and the text says by how much it is over. The builder keeps adding while the total stays within the target budget; it is
on target when the rating is the target band. `BandBoundary` keeps a lower bound for 2014 and gets the budget as upper bound for 2024, and the texts say
"up to N XP" for 2024. 2014 does not change at all.

Saved encounters and campaign copies store `Rated`. For 2024 rows the lists work the rating out from the stored party and XP, so old rows agree with the builder; a row without a party keeps
what it has.

## 9. Notes

A note's announcement goes to its writer's connections in that campaign (a campaign message with a user), notes and sessions alike.

## 10. History

`HistoryRepository.UpdateAsync` takes the `UpdatedAt` the form was opened with. When the row has another one nothing is written, and the form shows the notice of the hero page:
load the new version, or keep editing; saving after "keep editing" replaces it. A deletion elsewhere is told as today.

## 12. Ask first

The two-step buttons the pages already use (a question with a red button and Cancel, in the row). Not a browser dialog.

## 13. Fifty at a time

The log reads 51 rows by (`CreatedAt`, `Id`) and shows "Show older" when there are more; a live reload keeps as many as were shown. The review list draws 50 and "Show more";
going to the next entry after an approval works past the drawn ones.

## 14. Admin ▸ Books

`IngestionRecords.WaitingAction` is set when work is queued and cleared when it starts. At startup a row that still has one gets the last action "failed: the app restarted while it was
waiting; start it again". Nothing starts by itself, because ingestion uses the GPU. A failed search update after a review is recorded on the book as a failed action that names the entry.
