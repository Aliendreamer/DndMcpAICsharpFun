# <a id="DndMcpAICsharpFun_Features_Combat"></a> Namespace DndMcpAICsharpFun.Features.Combat

### Namespaces

 [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)

### Classes

 [Combat](DndMcpAICsharpFun.Features.Combat.Combat.md)

A tracked fight for a campaign: the parent aggregate of a set of `Combatant` rows.
Campaign- and user-scoped; at most one `Active` combat per campaign.

 [CombatLogFailedException](DndMcpAICsharpFun.Features.Combat.CombatLogFailedException.md)

The fight was ended and the heroes' HP saved, but its log entry could not be written. Carries the names of the heroes
whose HP was not saved, so a caller that finishes the end anyway can still report them.

 [CombatRepository](DndMcpAICsharpFun.Features.Combat.CombatRepository.md)

Persistence for combats and their combatants behind the campaign access gate: the Owner and Co-DM of a campaign run
its combats (whoever started one), everyone else reads nothing and their commands change nothing. A live campaign only.
Uses short-lived contexts from `IDbContextFactory` (Blazor-safe).

 [CombatService](DndMcpAICsharpFun.Features.Combat.CombatService.md)

Cross-aggregate orchestration for combats: drafting combatants from the party, a built encounter,
or a manual entry, and ending a combat (DM-approved HP write-back + campaign-log breadcrumb).
The thin data gateway is `CombatRepository`; this composes it with the hero, log, and
dice services that a repository should not reach into.

 [Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)

One participant in a `Combat`. `HeroId` is set only when the combatant
was drafted from a campaign hero (enabling DM-approved HP write-back). Conditions persist as a
JSON array of `ConditionTimer` objects in `ConditionsJson` (legacy rows
written as a plain array of enum names are still readable); the `Conditions` helper
is not mapped. Storing a scalar JSON string (rather than a value-converted collection) avoids the
EF collection-comparer warning that warnings-as-errors would turn into a build failure.

 [CombatantConditions](DndMcpAICsharpFun.Features.Combat.CombatantConditions.md)

Serializes a combatant's condition set as a JSON array of objects (`ConditionTimer`).
Also reads the legacy shape (a JSON array of enum names) as indefinite timers, for backward
compatibility with data written before rounds-based durations existed.

 [CombatantOrder](DndMcpAICsharpFun.Features.Combat.CombatantOrder.md)

Deterministic initiative ordering shared by the repository (turn advancement) and the UI, so the
displayed order and the turn marker never disagree. Order: highest `InitiativeRoll`
first (an unset roll sorts last), then highest `InitiativeModifier`, then
players before monsters, then lowest `AddedOrder` (stable insertion).

 [ConditionTimer](DndMcpAICsharpFun.Features.Combat.ConditionTimer.md)

A condition applied to a combatant; null `RoundsRemaining` means indefinite.

 [FightNames](DndMcpAICsharpFun.Features.Combat.FightNames.md)

The name a fight gets when nobody types one.

 [MonsterNames](DndMcpAICsharpFun.Features.Combat.MonsterNames.md)

Numbers monsters that share a name so a fight can tell the copies apart.

### Enums

 [CombatStatus](DndMcpAICsharpFun.Features.Combat.CombatStatus.md)

 [Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)

The 15 standard D&amp;D conditions. Edition-independent: the 2024 revision changed Exhaustion's
mechanics but not the set of conditions, so one enum serves both editions. Marked on a hero or a
combatant; what it does is worked out by <code>ConditionRules</code> (Exhaustion by <code>ExhaustionRules</code>).

