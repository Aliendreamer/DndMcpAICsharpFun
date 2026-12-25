# <a id="DndMcpAICsharpFun_Features_Resolution"></a> Namespace DndMcpAICsharpFun.Features.Resolution

### Classes

 [MulticlassRules.AbilityRequirement](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.AbilityRequirement.md)

One ability score the rule asks for ("Strength", 13).

 [ArmorCatalog](DndMcpAICsharpFun.Features.Resolution.ArmorCatalog.md)

Static PHB armor data: name → (base AC, category). Single source of truth for armor base AC — a
character stores only the armor NAME (see `WornArmor`); the resolver looks up
base AC + category here. Same static-data pattern as SavingThrowProficiencies.

 [BreathWeaponRules](DndMcpAICsharpFun.Features.Resolution.BreathWeaponRules.md)

Deterministic Dragonborn breath-weapon rules (PHB): damage scales by character level tier,
and the save DC is 8 + proficiency bonus + Constitution modifier.

 [CharacterResolutionService](DndMcpAICsharpFun.Features.Resolution.CharacterResolutionService.md)

Deterministic resolution engine: resolves character features (e.g. breath weapon stats) from
structured facts stored in Postgres, citing provenance for every component.

 [FeatureUse](DndMcpAICsharpFun.Features.Resolution.FeatureUse.md)

A use with its entity resolved and <code>Column</code> already turned into <code>ByLevel</code> (unlimited = -1).
<code class="paramref">ClassName</code> is the subclass's class.

 [FeatureUseSource](DndMcpAICsharpFun.Features.Resolution.FeatureUseSource.md)

The projected uses of an edition. Kept in the "levelup" cache, which a book change and a projection empty.

 [ItemWeightSource](DndMcpAICsharpFun.Features.Resolution.ItemWeightSource.md)

The projected weights. Kept in the "levelup" cache, which a book change and a projection empty.

 [MulticlassRules.MulticlassInfo](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.MulticlassInfo.md)

What a class asks for and gives when it is taken as a multiclass. <code>Requirement</code> is a list of
any-of groups; each group is an all-of set of ability scores. Proficiency names are lower-case as the rule prints them.

 [MulticlassRules](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.md)

Deterministic multiclass rules for ANY class combination (caster or not), read from the class data in the
books: the ability-score prerequisites to take a class as a multiclass, and the reduced proficiencies it
grants (PHB "Multiclassing"). The 2014 books carry them in the class's <code>multiclassing</code> field
(<code>requirements</code>, <code>proficienciesGained</code>); the 2024 books give the primary ability in
<code>primaryAbility</code> and the same <code>proficienciesGained</code>. No rule is hard-coded here: a class whose
fields are missing has no rules ("multiclass rules for X aren't in the books on file"). No spellcasting.

 [MulticlassSlotTableSeeder](DndMcpAICsharpFun.Features.Resolution.MulticlassSlotTableSeeder.md)

Idempotently seeds the PHB Multiclass Spellcaster combined-level → spell-slots table into
`StructuredTable` so multiclass slot resolution can cite a real provenance ref,
exactly as slice-1's breath-weapon path cites its projected table.

 [MulticlassSpellcasting](DndMcpAICsharpFun.Features.Resolution.MulticlassSpellcasting.md)

Deterministic multiclass spellcasting composition (PHB "Multiclassing" — Spellcasting).
Combined caster level = Σ full-caster levels + ⌊half-caster levels / 2⌋ (Artificer ⌈level/2⌉)
+ ⌊third-caster levels / 3⌋. Warlock Pact Magic is EXCLUDED and reported separately.

 [MulticlassSpellcasting.PactMagic](DndMcpAICsharpFun.Features.Resolution.MulticlassSpellcasting.PactMagic.md)

 [MulticlassRules.PrereqResult](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.PrereqResult.md)

 [ResolvedComponent](DndMcpAICsharpFun.Features.Resolution.ResolvedComponent.md)

A resolved sub-value for one dimension of a character feature, including its provenance citation.

 [ResolvedFact](DndMcpAICsharpFun.Features.Resolution.ResolvedFact.md)

The fully resolved value for a character feature, with all contributing components and a
confidence indicator ("ok" or "needsReview").

 [SavingThrowProficiencies](DndMcpAICsharpFun.Features.Resolution.SavingThrowProficiencies.md)

PHB proficient saving-throw abilities per class. A character is proficient in exactly these two
saves, granted by the STARTING class only (5e grants no save proficiency from multiclassing).

 [MulticlassRules.SkillPick](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.SkillPick.md)

A "choose N skills from this list" grant.

 [MulticlassSpellcasting.SlotSource](DndMcpAICsharpFun.Features.Resolution.MulticlassSpellcasting.SlotSource.md)

Which slot table a character reads and at what level: multiclass = combined-caster-level
table; half/third = the single-class Paladin/Ranger or EK/AT progression at the class's own level;
none = no non-pact spellcasting class. Warlock (Pact) is never counted here.

 [StructuredFactProjector](DndMcpAICsharpFun.Features.Resolution.StructuredFactProjector.md)

Projects `CanonicalJsonFile` tables and choice-sets into the
`StructuredTable` / `StructuredTableRow` / `ChoiceSetRow`
Postgres entities, <code>featureUses</code> into `FeatureUseRow` and the weights of the book's items into
`ItemWeightRow`, and the starting packages with the magic item guide.  Each call is idempotent: rows are deleted and re-inserted so a second
call with the same file produces the same DB state. Tables/choice-sets dropped from the file
(relative to a prior projection) are removed from the DB as well, so orphans do not accumulate.

 [MulticlassRules.ToolPick](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.ToolPick.md)

A "choose N tools of this kind" grant ("musical instrument").

 [WeightBook](DndMcpAICsharpFun.Features.Resolution.WeightBook.md)

Every weight the books give, by item name and edition.

### Interfaces

 [IFeatureUseSource](DndMcpAICsharpFun.Features.Resolution.IFeatureUseSource.md)

 [IItemWeightSource](DndMcpAICsharpFun.Features.Resolution.IItemWeightSource.md)

### Enums

 [ArmorCategory](DndMcpAICsharpFun.Features.Resolution.ArmorCategory.md)

 [CasterType](DndMcpAICsharpFun.Features.Resolution.CasterType.md)

 [MulticlassSpellcasting.SlotKind](DndMcpAICsharpFun.Features.Resolution.MulticlassSpellcasting.SlotKind.md)

The slot-table family a `SlotSource` reads. In-process only (never serialized).

