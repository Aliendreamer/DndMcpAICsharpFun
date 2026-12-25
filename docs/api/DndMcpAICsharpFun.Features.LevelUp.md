# <a id="DndMcpAICsharpFun_Features_LevelUp"></a> Namespace DndMcpAICsharpFun.Features.LevelUp

### Classes

 [AbilityScoreRules](DndMcpAICsharpFun.Features.LevelUp.AbilityScoreRules.md)

 [AsiAnswer](DndMcpAICsharpFun.Features.LevelUp.AsiAnswer.md)

Turns the filled-in fields into the stored answer the level-up engine reads.

 [AsiFields](DndMcpAICsharpFun.Features.LevelUp.AsiFields.md)

What the player has filled in for an ability increase, a feat or an Epic Boon.

 [AsiPick](DndMcpAICsharpFun.Features.LevelUp.AsiPick.md)

Mode (abilities2, abilities11 or feat) and the fields of one ability increase or feat pick.

 [AsiValue](DndMcpAICsharpFun.Features.LevelUp.AsiValue.md)

Reads the stored <code>asi</code> choice value: <code>feat:Name|picks</code> or ability increases like <code>CHA+1,CON+1</code>.

 [BackgroundInfo](DndMcpAICsharpFun.Features.LevelUp.BackgroundInfo.md)

A background as the corpus has it.

 [ChoiceKeys](DndMcpAICsharpFun.Features.LevelUp.ChoiceKeys.md)

Keys of <code>LevelStep.Choices</code>. They are stored in saved heroes, so never change a text.

 [ClassData](DndMcpAICsharpFun.Features.LevelUp.ClassData.md)

A class entity's fields plus its progression-table rows, for one edition.

 [ClassDataSource](DndMcpAICsharpFun.Features.LevelUp.ClassDataSource.md)

Class, subclass and option-list reads for the level-up engine. Class and subclass matching is exact on name and
edition (else null); the progression table is read from the structured tables of the edition; every answer is
cached (key <code>levelup:{kind}:{edition}:{class}:{level}</code>), a missing class only for five minutes.

 [ClassDataWarmup](DndMcpAICsharpFun.Features.LevelUp.ClassDataWarmup.md)

Pre-loads the class data and option lists the creation page and the level-up engine read, so the first hero is not
built from a cold cache (a class lookup can take 30 s). It starts after the host is up, works a few loads at a time
at low priority, logs a failed item as a warning and goes on, stops at once when the host stops, and never throws.

 [ClassNotOnFileException](DndMcpAICsharpFun.Features.LevelUp.ClassNotOnFileException.md)

A save was refused because a class in the hero's history is not on file.

 [ClassOption](DndMcpAICsharpFun.Features.LevelUp.ClassOption.md)

A class the hero could take a level in, and why not when it is closed ("needs Charisma 13").

 [ClassSpecificOptions](DndMcpAICsharpFun.Features.LevelUp.ClassSpecificOptions.md)

Hand lists of the names of class-specific option sets. A name is only offered when an entity of that exact name
exists in the edition's corpus (the data source checks that and takes the citation from the entity), so a name the
books on file lack is never offered. Invocations and 2024 Epic Boons have no hand list: invocations are the Lore
entities with category "Eldritch Invocations", Epic Boons are the Feat entities whose name starts with "Boon of".

 [CreateResult](DndMcpAICsharpFun.Features.LevelUp.CreateResult.md)

 [DroppedChoice](DndMcpAICsharpFun.Features.LevelUp.DroppedChoice.md)

A recorded answer the replay could not apply.

 [HeroCreationService](DndMcpAICsharpFun.Features.LevelUp.HeroCreationService.md)

Builds a practice hero: validates the origin, applies level 1 through the engine, saves hero and snapshot.
Nothing is saved unless every check and the engine step pass.

 [HeroLevelUpService](DndMcpAICsharpFun.Features.LevelUp.HeroLevelUpService.md)

Runs the level-up wizard against a saved hero: plans the next step and commits one level at a time,
each as its own snapshot. Every call is scoped by the owner; another user's hero id behaves as unauthorized.
Nothing is saved unless the engine accepts the step.

 [HeroSummary](DndMcpAICsharpFun.Features.LevelUp.HeroSummary.md)

A hero at a glance: headline facts, what it is good and bad at, and the popular build it matches.

 [HeroSummaryService](DndMcpAICsharpFun.Features.LevelUp.HeroSummaryService.md)

Works the summary out of the sheet alone (its features, classes, proficiencies and slots); no model is
involved.

 [HpPerLevel](DndMcpAICsharpFun.Features.LevelUp.HpPerLevel.md)

Extra hit points a feat, species, subrace or subclass gives for each level (the hand-added <code>hpPerLevel</code>
field): <code>Per</code> is "character" (every character level) or "class" (every level in the subclass's class).

 [LanguageCatalog](DndMcpAICsharpFun.Features.LevelUp.LanguageCatalog.md)

Read once, on first use. 2014 takes every source except the 2024 Player's Handbook (XPHB); 2024 takes every
source except the 2014 one (PHB); core-book duplicates collapse by name.

 [LanguageEdits](DndMcpAICsharpFun.Features.LevelUp.LanguageEdits.md)

The rule for hand-edited languages: a language that is new compared with the saved sheet must be one of the
edition's book languages. Values the saved sheet already holds (an old free-text entry) stay allowed.

 [LevelUpEngine](DndMcpAICsharpFun.Features.LevelUp.LevelUpEngine.md)

The deterministic level-up engine: plans one step (the due choices with cited options) and replays a level
history into a sheet. No language model; every option comes from `IClassDataSource`. Replay is pure:
it returns a new sheet and never touches the input or any store.

 [LevelUpFlow](DndMcpAICsharpFun.Features.LevelUp.LevelUpFlow.md)

The wizard's walk-to-target decision, kept pure so it can be tested without a browser.

 [LevelUpServiceCollectionExtensions](DndMcpAICsharpFun.Features.LevelUp.LevelUpServiceCollectionExtensions.md)

 [MagicItemBonuses](DndMcpAICsharpFun.Features.LevelUp.MagicItemBonuses.md)

What a magic item adds to its wearer, read from the item's own record (the 5etools bonus fields the field-fill
copies onto the entity): <code>bonusAc</code>, <code>bonusSpellAttack</code>, <code>bonusSpellSaveDc</code>, <code>bonusProficiencyBonus</code>,
<code>ability</code>, <code>modifySpeed</code>, <code>bonusSavingThrow</code> and <code>bonusAbilityCheck</code> (those two read by the dice box).
<code>reqAttune</code> says whether the bonuses count only while attuned. Weapon and resistance fields are not read: the sheet
has nowhere to put them yet.

 [MysticArcanum](DndMcpAICsharpFun.Features.LevelUp.MysticArcanum.md)

The Warlock's Mystic Arcanum: one spell of level 6 to 9, gained at class levels 11, 13, 15 and 17.

 [NewHeroInput](DndMcpAICsharpFun.Features.LevelUp.NewHeroInput.md)

 [OpenGrant](DndMcpAICsharpFun.Features.LevelUp.OpenGrant.md)

A grant the book leaves to the player ("two languages of your choice"). <code>Kind</code> is "Language",
"Tool", "Skill" or "Feat"; <code>Hint</code> is the book's own list text, if any. <code>From</code> is the list the picks come
from when the books or the rules fix one (a "choose" block, the 18 skills); null means the form takes free text.
<code>Category</code> is a feat category code ("O" = origin) for Feat grants; null means any feat.

 [OpenGrantPools](DndMcpAICsharpFun.Features.LevelUp.OpenGrantPools.md)

The names an open Tool or Language grant is picked from, chosen by its `OpenGrantPool`.

 [OriginRules](DndMcpAICsharpFun.Features.LevelUp.OriginRules.md)

 [PendingChoice](DndMcpAICsharpFun.Features.LevelUp.PendingChoice.md)

A due choice a recorded step has no answer for.

 [ProgressionRow](DndMcpAICsharpFun.Features.LevelUp.ProgressionRow.md)

One row of a class progression table; a count the book leaves blank ("—") is null.

 [ReplayResult](DndMcpAICsharpFun.Features.LevelUp.ReplayResult.md)

The sheet rebuilt from its level history, plus what could not be applied.

 [RetrievalOriginData](DndMcpAICsharpFun.Features.LevelUp.RetrievalOriginData.md)

 [SpeciesInfo](DndMcpAICsharpFun.Features.LevelUp.SpeciesInfo.md)

A species (or subrace) as the corpus has it: fixed ability bonuses, a "choose" block, and grants.
<code>ChooseAmounts</code> holds the bonus of each pick (1,1 for "+1 to two others"; 2,1 for a weighted block).

 [SpellInfo](DndMcpAICsharpFun.Features.LevelUp.SpellInfo.md)

A spell as the books print it, for the hero page popup. <code>Level</code> 0 is a cantrip.

 [SpellInfoService](DndMcpAICsharpFun.Features.LevelUp.SpellInfoService.md)

Exact-name spell lookup (payload filter, no embedding), cached per edition and name.

 [SpellOptionGroup](DndMcpAICsharpFun.Features.LevelUp.SpellOptionGroup.md)

The spells a hero's classes can take, under a heading ("Cantrips", "Level 1", ...).

 [StepChoice](DndMcpAICsharpFun.Features.LevelUp.StepChoice.md)

One decision a level asks for. <code>Key</code> is the `Choices` key; the answer is the
chosen names joined by commas. FreeText means the UI also takes a typed pick.

 [StepPlan](DndMcpAICsharpFun.Features.LevelUp.StepPlan.md)

What the next level of a class gives and asks for.

 [SubclassSpellTable](DndMcpAICsharpFun.Features.LevelUp.SubclassSpellTable.md)

Cantrip and spell counts a subclass grants (Eldritch Knight, Arcane Trickster, any subclass with progression data),
read from the subclass entity: 2014 <code>cantripProgression</code> / <code>spellsKnownProgression</code>, 2024 the
"Spells Prepared" column of <code>subclassTableGroups</code> (with the same fallbacks the other way round). Index 0 is
class level 1. Counts are totals at each class level; the engine takes differences.

 [WeaponMasteryOptions](DndMcpAICsharpFun.Features.LevelUp.WeaponMasteryOptions.md)

The weapons a class may pick a mastery for: weapons with a mastery property that the class's weapon
proficiencies allow (a category, optionally narrowed to weapons with certain properties, like the Rogue's finesse or
light martial weapons), and melee only when the class's Weapon Mastery feature says so (the Barbarian). Both are read
from the class data: the tagged form (<code>{@filter ...|items|type=martial weapon|property=finesse;light}</code>) and the
plain prose the canonical books keep.

### Interfaces

 [IClassDataSource](DndMcpAICsharpFun.Features.LevelUp.IClassDataSource.md)

Cached class data for the level-up engine: class, subclass and cited option lists, all from the corpus.

 [ILanguageCatalog](DndMcpAICsharpFun.Features.LevelUp.ILanguageCatalog.md)

The book languages of an edition, from <code>5etools/languages.json</code>.

 [IOriginData](DndMcpAICsharpFun.Features.LevelUp.IOriginData.md)

Species, subrace and background details for hero creation, all from the corpus.

 [ISpellInfoService](DndMcpAICsharpFun.Features.LevelUp.ISpellInfoService.md)

### Enums

 [ChoiceListKind](DndMcpAICsharpFun.Features.LevelUp.ChoiceListKind.md)

The kinds of cited option list the level-up steps offer.

 [FlowAction](DndMcpAICsharpFun.Features.LevelUp.FlowAction.md)

What the wizard does with a planned level.

 [OpenGrantPool](DndMcpAICsharpFun.Features.LevelUp.OpenGrantPool.md)

Which book list an open Tool or Language grant is picked from, read once from the data's "any*" key.

