# <a id="DndMcpAICsharpFun_Features_CharacterAdvice"></a> Namespace DndMcpAICsharpFun.Features.CharacterAdvice

### Classes

 [AdvancementCandidate](DndMcpAICsharpFun.Features.CharacterAdvice.AdvancementCandidate.md)

One way to advance: an existing class (+1) or a new-class dip (level 1).

 [BuildCritique](DndMcpAICsharpFun.Features.CharacterAdvice.BuildCritique.md)

 [BuildCritiqueService](DndMcpAICsharpFun.Features.CharacterAdvice.BuildCritiqueService.md)

Ownership-gated build critique: three grounded finding sets over a caller-owned hero snapshot.
(A) Untaken choices — needs the class entity (edition-pinned, like `LevelUpAdviceService`)
for <code>classFeatures</code> + <code>subclassTitle</code>: flags a class past its subclass-selection level with
no subclass recorded, and flags parsed class features not present (name-normalized) on the sheet.
(B) Stat consistency and (C) ability alignment are pure-sheet checks against shipped primitives —
no class-entity lookup. A class entity that can't be found in the typed store simply contributes no
(A) findings for that class, rather than fabricating one (the grounding contract).

 [BuildRecommendation](DndMcpAICsharpFun.Features.CharacterAdvice.BuildRecommendation.md)

Grounded build-option package for a concept + chosen class — the assistant composes the
actual build FROM these cited menus (never invents). Not the final recommendation.

 [BuildRecommenderService](DndMcpAICsharpFun.Features.CharacterAdvice.BuildRecommenderService.md)

Validates a class exists (edition-pinned) and assembles cited build-option menus (subclasses,
feats, and — for casters only — spells up to the highest level the class can learn
at <code>targetLevel</code>, or 1st level when no target is given)
for a concept. Mirrors the class-lookup pattern in `LevelUpAdviceService`: exact
name + edition match only, never a fuzzy first-hit (grounding contract — the service never
invents options, only surfaces cited retrieval results).

 [CitedOption](DndMcpAICsharpFun.Features.CharacterAdvice.CitedOption.md)

A real entity offered as a choice — always carries provenance so nothing is invented.

 [ClassFeatureRefParser](DndMcpAICsharpFun.Features.CharacterAdvice.ClassFeatureRefParser.md)

Parses 5etools classFeatures/subclassFeatures refs ("Name|Class|Source|Level",
string or { key: "..." } object) into (name, source, level). Malformed refs are skipped.

 [CritiqueFinding](DndMcpAICsharpFun.Features.CharacterAdvice.CritiqueFinding.md)

One grounded observation about the build, anchored to a concrete sheet fact and, where
relevant, a real cited rule (Cite). The assistant frames these into a critique — it does not judge.

 [DipValidity](DndMcpAICsharpFun.Features.CharacterAdvice.DipValidity.md)

 [EntityOptionProvider](DndMcpAICsharpFun.Features.CharacterAdvice.EntityOptionProvider.md)

Cited subclass/feat/spell option menus, queried live from the typed <code>dnd_entities</code> store —
every option returned is a real entity with provenance, never invented. Subclass and class
spell menus are complete; the feat menu is a top-K sample (see `TopK`).

 [FeatAbility](DndMcpAICsharpFun.Features.CharacterAdvice.FeatAbility.md)

One way a feat raises abilities: <code class="paramref">Fixed</code> are always applied (keys "STR".."CHA"); when
<code class="paramref">ChooseFrom</code> is not empty the player picks <code class="paramref">ChooseCount</code> different abilities
from it and each gets <code class="paramref">ChooseAmount</code>.

 [EntityOptionProvider.FeatEntry](DndMcpAICsharpFun.Features.CharacterAdvice.EntityOptionProvider.FeatEntry.md)

One feat of the edition with its structured category ("O" origin, "G" general, "FS" fighting style, "EB"
epic boon; null when the book gives none).

 [FeatureGain](DndMcpAICsharpFun.Features.CharacterAdvice.FeatureGain.md)

 [FeatureRef](DndMcpAICsharpFun.Features.CharacterAdvice.FeatureRef.md)

 [LevelUpAdvice](DndMcpAICsharpFun.Features.CharacterAdvice.LevelUpAdvice.md)

 [LevelUpAdviceService](DndMcpAICsharpFun.Features.CharacterAdvice.LevelUpAdviceService.md)

Ownership-gated orchestrator for level-up advice: resolves the caller-owned snapshot, builds the
candidate class list (existing classes to advance, plus — when requested — legal multiclass dips),
grounds each candidate against the typed <code>dnd_entities</code> store, runs the deterministic
`LevelUpPlanner`, and fills every open choice with real cited options. A candidate whose
class entity cannot be found in the typed store is skipped rather than fabricated — the grounding
contract. An illegal multiclass dip (failing `CanMulticlassInto`) is
simply never added as a candidate; it is neither recommended nor silently invented.

 [LevelUpDelta](DndMcpAICsharpFun.Features.CharacterAdvice.LevelUpDelta.md)

Rule-grounded "what changes" for advancing one class by one level.

 [LevelUpOptionsInvalidator](DndMcpAICsharpFun.Features.CharacterAdvice.LevelUpOptionsInvalidator.md)

Drops the caches read from entities when a book is registered or deleted, when a book job ends and when entities
are written (review saves, imports, duplicate compaction).

 [LevelUpOptionsInvalidatorStarter](DndMcpAICsharpFun.Features.CharacterAdvice.LevelUpOptionsInvalidatorStarter.md)

Takes the invalidator in its constructor so it exists from startup and its job-end subscription is made.

 [LevelUpPlanner](DndMcpAICsharpFun.Features.CharacterAdvice.LevelUpPlanner.md)

Pure, deterministic computation of "what changes at the next level" for advancing
<code>targetClass</code> by one level. Whether this is an existing-class advance or a new-class dip is
derived from <code class="paramref">sheet</code> — <code>targetClass</code> is a dip if it is not already present
in <code>sheet.Classes</code>, an advance otherwise. No I/O; option menus (`Options`)
are left empty — they are filled by a later grounded-option-lookup step.

 [OpenChoice](DndMcpAICsharpFun.Features.CharacterAdvice.OpenChoice.md)

An open decision the level unlocks, plus its real cited options. For ClassSpecific
(invocations/metamagic/etc.) Options may be empty — the choice is surfaced, not optimized.

 [SpellAccess](DndMcpAICsharpFun.Features.CharacterAdvice.SpellAccess.md)

SpellList null and HighestLevel 0 = learns no spells.

### Enums

 [CritiqueKind](DndMcpAICsharpFun.Features.CharacterAdvice.CritiqueKind.md)

 [OpenChoiceKind](DndMcpAICsharpFun.Features.CharacterAdvice.OpenChoiceKind.md)

