# <a id="DndMcpAICsharpFun_Features_Encounters"></a> Namespace DndMcpAICsharpFun.Features.Encounters

### Namespaces

 [DndMcpAICsharpFun.Features.Encounters.Treasure](DndMcpAICsharpFun.Features.Encounters.Treasure.md)

### Classes

 [AdvisorComment](DndMcpAICsharpFun.Features.Encounters.AdvisorComment.md)

A comment, or the reason there is none.

 [AdvisorContext](DndMcpAICsharpFun.Features.Encounters.AdvisorContext.md)

Everything the advisor is told about the encounter being built.

 [AdvisorSuggestions](DndMcpAICsharpFun.Features.Encounters.AdvisorSuggestions.md)

Checked proposals, or the reason there are none.

 [AtRiskHero](DndMcpAICsharpFun.Features.Encounters.AtRiskHero.md)

The hero a focused monster side would drop first, and in which round.

 [BandBoundary](DndMcpAICsharpFun.Features.Encounters.BandBoundary.md)

Where `Band` lies for a specific party. 2014 has `MinXp`: the least total monster XP (after the
multiplier) that reaches it. 2024 has `MaxXp`: the band's budget, the most (raw) XP it takes.

 [BudgetBand](DndMcpAICsharpFun.Features.Encounters.BudgetBand.md)

One band of the party's budget: its XP (2014: where it starts; 2024: the most it takes) and the strongest CR
that fits that as 1, 2 or 4 equal monsters.

 [BudgetExample](DndMcpAICsharpFun.Features.Encounters.BudgetExample.md)

"2 × CR 1/4": <code class="paramref">Count</code> monsters of this CR fit the band (after the 2014 group multiplier).

 [BuiltEncounter](DndMcpAICsharpFun.Features.Encounters.BuiltEncounter.md)

The result of building an encounter toward a target `Difficulty`: the shared
Assessor's rating of the final monster set, whether the target band was actually reached,
— when it wasn't — an explanatory `Note`, and the resolved `PartyLevels`
actually used for the build (so callers that only pass a campaignId/heroes can still surface
the concrete levels, e.g. in a campaign-log payload).

 [BuiltEncounterView](DndMcpAICsharpFun.Features.Encounters.BuiltEncounterView.md)

The grouped, model-facing shape of a built encounter — the flat repeated monster list collapsed
to per-monster counts so the chat tool echoes "8× Goblin" instead of eight separate entries.

 [CampaignChoice](DndMcpAICsharpFun.Features.Encounters.CampaignChoice.md)

A campaign the user can add encounters to (Owner or Co-DM, not archived).

 [CampaignEncounter](DndMcpAICsharpFun.Features.Encounters.CampaignEncounter.md)

A copy of an encounter kept in a campaign: editing or deleting the source later never changes it. Visible to the
campaign's Owner and Co-DMs only.

 [CampaignEncounterView](DndMcpAICsharpFun.Features.Encounters.CampaignEncounterView.md)

One encounter kept in a campaign. `SourceEncounterId` is null when the source was deleted.

 [CrRow](DndMcpAICsharpFun.Features.Encounters.CrRow.md)

One row of the DMG's "Monster Statistics by Challenge Rating".

 [CrStatistics](DndMcpAICsharpFun.Features.Encounters.CrStatistics.md)

The 2014 DMG "Monster Statistics by Challenge Rating" table (DMG p. 274): the armor class, hit points, attack bonus and
damage per round a monster of that CR is expected to have. It is the fallback when a stat block's attacks cannot be
read, and the estimate marks every monster that used it. Hit points and damage are the middle of the printed range.

 [DiceAverage](DndMcpAICsharpFun.Features.Encounters.DiceAverage.md)

Average of dice text such as "1d8+3" or "2d6 + 1d4 + 2"; null when it holds no dice.

 [EncounterAdvisor](DndMcpAICsharpFun.Features.Encounters.EncounterAdvisor.md)

The model as advisor of the encounter builder. It comments on the encounter and suggests two or three changes;
it never does the math: every rating comes from `LiveRating`, and a suggested monster must exist in the
filtered list (`ProposalResolver`). One small dedicated prompt on the app's chat client, no tools, no persona.
The prompt and the answer are never logged.

 [EncounterAssessment](DndMcpAICsharpFun.Features.Encounters.EncounterAssessment.md)

The result of rating a party+monster list encounter: its difficulty, XP totals, the party's
band boundaries (so a caller can say "Deadly starts at N", or in 2024 "up to N XP"), and the monsters assessed.
`XpOverBudget` is set only for a 2024 encounter above the High budget.

 [EncounterAssessor](DndMcpAICsharpFun.Features.Encounters.EncounterAssessor.md)

Rates a party+monster list encounter, pure over `EncounterMath`.

 [EncounterDesignService](DndMcpAICsharpFun.Features.Encounters.EncounterDesignService.md)

The encounter-design surface's entry point: rates or builds an encounter for the caller's
party, where the party is either an explicit level list or the heroes of a campaign the caller plays in.
Campaign access is role-checked here (mirrors
`ResolveForUserAsync`'s SEC-08 pattern) so a
caller can never rate or build against another user's campaign.

 [EncounterDraft](DndMcpAICsharpFun.Features.Encounters.EncounterDraft.md)

What a user hands over to keep an encounter (the panel's built encounter plus how it was asked for).

 [EncounterGenerator](DndMcpAICsharpFun.Features.Encounters.EncounterGenerator.md)

Builds an encounter toward a target difficulty band by greedily adding monster candidates and
re-rating the running set with the shared `EncounterAssessor` after every addition,
so a build can never disagree with what `Assess` would report for
the very same monster list. Re-assessing after each addition also folds the 2014 monster-count
multiplier (which can jump the assessed band the moment a new monster is added) into the
stopping condition itself, instead of requiring the caller to reason about it separately.
A 2024 budget is a maximum: there the build goes on while the total stays within the target's budget.

 [EncounterLibraryRepository](DndMcpAICsharpFun.Features.Encounters.EncounterLibraryRepository.md)

The user's saved encounters and the copies kept in campaigns. Row-level security decides who reads and writes (a
user's own encounters; a campaign's copies for its Owner and Co-DMs while it is live); a refusal reads as a message,
never as an error. A change to what a campaign shows is announced after it commits.

 [EncounterMath](DndMcpAICsharpFun.Features.Encounters.EncounterMath.md)

Pure, table-driven encounter-building math shared by both D&amp;D editions
(`Edition2014` and `Edition2024`).
No I/O, no DI — everything here is a deterministic function of its inputs so it can be
unit-tested against the published DMG tables without any infrastructure.

 [EncounterMonster](DndMcpAICsharpFun.Features.Encounters.EncounterMonster.md)

One line of a saved encounter: a monster and how many of it. Carries what a fight needs to take the monsters in
(challenge rating, XP, initiative, hit points, AC) so adding a saved encounter to a fight never has to look anything up.

 [EncounterPage](DndMcpAICsharpFun.Features.Encounters.EncounterPage.md)

One page of saved encounters and how many match in all.

 [EncounterProposal](DndMcpAICsharpFun.Features.Encounters.EncounterProposal.md)

A proposal the app checked: the changes that resolved to real monsters, the resulting list and its rating, which
the app computed itself. `Dropped` counts the changes that named an unknown monster or made no sense.

 [EncounterResult](DndMcpAICsharpFun.Features.Encounters.EncounterResult.md)

The outcome of a change: `Error` is null on success (`Id` is the row), else the refusal message.

 [EncounterUse](DndMcpAICsharpFun.Features.Encounters.EncounterUse.md)

A campaign an encounter is used in.

 [EntitySearchMonsterSource](DndMcpAICsharpFun.Features.Encounters.EntitySearchMonsterSource.md)

Production `IEncounterMonsterSource`: retrieves monster candidates from the
structured entity store via `IEntityRetrievalService`.

 [FightEstimate](DndMcpAICsharpFun.Features.Encounters.FightEstimate.md)

A second opinion next to the book rating: roughly how many rounds the fight lasts and which hero is most at risk.
Pure and deterministic (no dice): both sides deal their expected damage per round at full strength.

<ul><li>Hit chance is (21 + to-hit - AC) / 20, never below 5% (a natural 20 hits) nor above 95% (a natural 1 misses). Critical hits are not
counted extra, and saving-throw attacks and spells are not counted at all.</li><li>A hero attacks as often as the sheet says (one, or more with Extra Attack) with the main weapon against the monsters' average AC;
Bless adds 2.5 on average to the hero's attack rolls. A hero whose weapon attack cannot be read has "offence unknown" and adds nothing.</li><li>A monster uses its best attack routine from the stat block (Multiattack when readable); when it cannot be read the DMG's
"monster statistics by CR" table gives its attack bonus and damage per round, and the monster is named in the notes.</li><li>A quick party (levels only) uses the default hero of `QuickHero`, named as a default.</li></ul>

Nothing is made up: an input that cannot be read is listed in `Unknowns` and what needs it is left out.

 [FightOdds](DndMcpAICsharpFun.Features.Encounters.FightOdds.md)

Many simulated fights of the same encounter: how often each side won, the average length of a party win and how
often each hero went down (each as a share of `Runs`).

 [FightSimulation](DndMcpAICsharpFun.Features.Encounters.FightSimulation.md)

A simulated fight: the rounds, the one-line result, whether the round cap ended it, who won (null: nobody yet, or
nothing could be played) and the heroes that went down.

 [FightSimulator](DndMcpAICsharpFun.Features.Encounters.FightSimulator.md)

Plays ONE fight round by round with real dice from an `IRandomSource` (a fixed source in tests). Nothing is
saved or logged; no fight actor is involved. Same per-attacker numbers as `FightEstimate`:
initiative is d20 + the modifier (a hero's Dexterity modifier from the sheet, else 0; a monster's from its data), then each
combatant in order makes its attacks: d20 (+1d4 for a Blessed hero) against the target's AC; a natural 1 misses and a natural 20
hits and doubles the damage dice. Damage is rolled from the dice text when it is known, else the average rounded.
Monsters focus the hero with the lowest current HP, heroes the monster with the lowest current HP (everyone is in reach).
A hero whose weapon attack, HP or AC cannot be read is left out and named in the summary. It stops when a side has no one
standing or after `MaxRounds` rounds.

 [ListedRating](DndMcpAICsharpFun.Features.Encounters.ListedRating.md)

The rating a list shows for a kept encounter.

 [LiveRating](DndMcpAICsharpFun.Features.Encounters.LiveRating.md)

The rating of the encounter being built, recomputed on every change: the XP totals, the 2014 group multiplier
(1.0 in 2024), the band, the party's band boundaries and the room left to the target band. Every number comes from
`EncounterMath` through `EncounterAssessor`.

 [MonsterAttack](DndMcpAICsharpFun.Features.Encounters.MonsterAttack.md)

One attack of a monster's routine: its attack bonus, the average damage when it hits and, when read, the dice to roll ("1d8+3 + 1d6").

 [MonsterCatalog](DndMcpAICsharpFun.Features.Encounters.MonsterCatalog.md)

The monsters the manual picker offers, per rules edition: read from `ListAllAsync`
once and kept in the cache (the list is a full scan of the entity store, so it is not read on every keystroke).
An empty list is kept only briefly: it may come from a half-loaded store.

 [MonsterCount](DndMcpAICsharpFun.Features.Encounters.MonsterCount.md)

A monster and how many copies of it appear in a flat encounter list (display side).

 [MonsterFilter](DndMcpAICsharpFun.Features.Encounters.MonsterFilter.md)

The pure filters of the monster picker: environment, CR range and name, always sorted by CR then name.

 [MonsterGrouping](DndMcpAICsharpFun.Features.Encounters.MonsterGrouping.md)

Presentation-only grouping of a flat `MonsterRef` list (in which quantity is
expressed as repeated entries) into per-id counts, so chat text and the encounter panel can
render "8× Goblin" without the assessed set ever leaving its flat, per-combatant form.

 [MonsterOffence](DndMcpAICsharpFun.Features.Encounters.MonsterOffence.md)

What a monster does in a round, read from its stat block: the attacks of its best routine.

 [MonsterOffenceLoader](DndMcpAICsharpFun.Features.Encounters.MonsterOffenceLoader.md)

Reads the attack routines of the monsters an encounter holds from the entity store; a monster it cannot read is left out.

 [MonsterOffenceParser](DndMcpAICsharpFun.Features.Encounters.MonsterOffenceParser.md)

Reads a monster's attack routine from the action text of its stat block, as our books print it ("+4 to hit … 7 (1d10 + 2)
piercing damage") or with 5etools' {@hit}/{@damage} tags: every action with an attack bonus is an attack whose damage is
all its damage dice (an "or" alternative for two hands is cut);
Multiattack names how many of which attack ("two attacks: one with its bite and one with its claws", "two Scimitar attacks")
or only a count ("makes three attacks", then the best single attack is used). Actions that need a saving throw (breath
weapons) are not counted. Null means nothing readable: the estimate then uses the CR table and marks the monster.

 [MonsterQuantity](DndMcpAICsharpFun.Features.Encounters.MonsterQuantity.md)

A caller-supplied monster name plus how many of it to include (rate side).

 [MonsterRef](DndMcpAICsharpFun.Features.Encounters.MonsterRef.md)

A single monster's identity and XP contribution to an encounter, as evaluated by
`EncounterAssessor`.

 [PartyBudgetGuide](DndMcpAICsharpFun.Features.Encounters.PartyBudgetGuide.md)

The party's encounter budget shown above the monster list: each band's XP and the strongest CR that fits it as one,
two or four equal monsters. All numbers come from `EncounterMath` (2014 thresholds and group multiplier;
2024 budgets with no multiplier and no Deadly band).

 [PartyCampaign](DndMcpAICsharpFun.Features.Encounters.PartyCampaign.md)

A campaign whose heroes the user may pick all at once.

 [PartyChoice](DndMcpAICsharpFun.Features.Encounters.PartyChoice.md)

One hero the user may pick for the party: what the dropdown shows, from the latest sheet.

 [PartyEntry](DndMcpAICsharpFun.Features.Encounters.PartyEntry.md)

A picked hero with the page-only switches that matter for the fight (never saved to the hero).

 [PartyHero](DndMcpAICsharpFun.Features.Encounters.PartyHero.md)

A hero as the party shows it, read from the latest sheet: level, AC, hit points, the main weapon's attack and damage,
the spell DC and attack of a caster and the attuned items. A number the sheet cannot give is null or says "unknown"
(never guessed). The numeric fields (to-hit, average damage per hit and its dice text, spell DC and attack, attacks per round, initiative bonus) follow the
same rules as the text lines and feed the fight estimate; `AttacksPerRound` is 1 unless the sheet lists Extra Attack.

 [PartyRules](DndMcpAICsharpFun.Features.Encounters.PartyRules.md)

Pure helpers of the party: labels, the levels the rating uses and the lines the advisor reads.

 [PartySelection](DndMcpAICsharpFun.Features.Encounters.PartySelection.md)

The party as the page hands it on: one level per hero and, for real heroes, the heroes (null for a quick party).

 [PartyService](DndMcpAICsharpFun.Features.Encounters.PartyService.md)

The heroes a user may put in the party of the Encounter builder, read as the signed-in user: row-level security
decides what is readable, so a hero the user may not see is simply not offered (and falls away when a saved
encounter is loaded).

 [ProposalResolver](DndMcpAICsharpFun.Features.Encounters.ProposalResolver.md)

Turns the model's proposals into checked ones. Pure: names are matched against the current list and the filtered
monster list only (an unknown name is dropped, never invented), counts are clamped, and the rating comes from
`LiveRating`, never from the model.

 [ProposedChange](DndMcpAICsharpFun.Features.Encounters.ProposedChange.md)

One change the model asked for: add a monster, remove it (or some copies), or set its count. Names only.

 [FightEstimate.QuickHero](DndMcpAICsharpFun.Features.Encounters.FightEstimate.QuickHero.md)

A default hero of a quick party (levels only): to-hit is proficiency + 3.

 [RawProposal](DndMcpAICsharpFun.Features.Encounters.RawProposal.md)

A proposal as the model wrote it, before the app checks it.

 [SavedEncounter](DndMcpAICsharpFun.Features.Encounters.SavedEncounter.md)

A user's named encounter. Row-level security: only its owner reads or writes it.

 [SavedEncounterView](DndMcpAICsharpFun.Features.Encounters.SavedEncounterView.md)

One saved encounter as the library shows it, with the campaigns the reader can see it used in.

 [SimulatedAttack](DndMcpAICsharpFun.Features.Encounters.SimulatedAttack.md)

One attack in a simulated fight: the d20, the total to-hit (with Bless), the target's AC, the damage and the
target's HP after it.

 [SimulatedInitiative](DndMcpAICsharpFun.Features.Encounters.SimulatedInitiative.md)

One combatant's place in the initiative order: the d20 plus the modifier.

 [SimulatedRound](DndMcpAICsharpFun.Features.Encounters.SimulatedRound.md)

One round of a simulated fight: its number and every attack, in initiative order.

 [TargetFit](DndMcpAICsharpFun.Features.Encounters.TargetFit.md)

Brings an advisor proposal into the target band by changing monster counts only (the model picks monsters; the
app does the math). Raises a count without overshooting the target (the strongest monster first, the weakest first
for `Many`; at most `FewMax` monsters for `Few`), or lowers
counts while the encounter is above it. Pure.

### Interfaces

 [IEncounterMonsterSource](DndMcpAICsharpFun.Features.Encounters.IEncounterMonsterSource.md)

Retrieves monster candidates for encounter building: filtered by edition, a CR range, an
optional theme, and (when true) restricted to SRD-only content. Backed by the structured
entity store in production; a hand-written fake stands in for it in
<code>EncounterGeneratorTests</code>.

### Enums

 [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

Encounter difficulty band. The 2024 DMG's three-tier scale (Low/Moderate/High) maps onto
this five-value scale as Low→Easy, Moderate→Medium, High→Hard; there is no 2024 "Deadly"
band — High is the top band. Trivial is, in 2014, anything below the Easy threshold; in 2024, only no monsters.

 [FightVerdict](DndMcpAICsharpFun.Features.Encounters.FightVerdict.md)

How the rough fight estimate reads: who is ahead.

 [GroupSize](DndMcpAICsharpFun.Features.Encounters.GroupSize.md)

What the advisor's Suggest aims for: any mix, a few strong monsters (one dragon), or many weaker ones (a pack of dragonlings).

