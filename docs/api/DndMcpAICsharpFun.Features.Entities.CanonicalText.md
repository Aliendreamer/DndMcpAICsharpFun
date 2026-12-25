# <a id="DndMcpAICsharpFun_Features_Entities_CanonicalText"></a> Namespace DndMcpAICsharpFun.Features.Entities.CanonicalText

### Classes

 [ArmorCanonicalTextRenderer](DndMcpAICsharpFun.Features.Entities.CanonicalText.ArmorCanonicalTextRenderer.md)

 [BackgroundCanonicalTextRenderer](DndMcpAICsharpFun.Features.Entities.CanonicalText.BackgroundCanonicalTextRenderer.md)

 [BastionFacilityCanonicalTextRenderer](DndMcpAICsharpFun.Features.Entities.CanonicalText.BastionFacilityCanonicalTextRenderer.md)

 [ClassCanonicalTextRenderer](DndMcpAICsharpFun.Features.Entities.CanonicalText.ClassCanonicalTextRenderer.md)

 [ConditionCanonicalTextRenderer](DndMcpAICsharpFun.Features.Entities.CanonicalText.ConditionCanonicalTextRenderer.md)

 [DiseasePoisonCanonicalTextRenderer](DndMcpAICsharpFun.Features.Entities.CanonicalText.DiseasePoisonCanonicalTextRenderer.md)

 [EntityCanonicalTextDispatcher](DndMcpAICsharpFun.Features.Entities.CanonicalText.EntityCanonicalTextDispatcher.md)

 [EntityEmbeddingText](DndMcpAICsharpFun.Features.Entities.CanonicalText.EntityEmbeddingText.md)

The text an entity is embedded as: its canonical text, then its margin notes under a "Notes:" line, so a search
for a note's words finds the entity. The stored canonical text itself never holds the notes.

 [EntityTextPieces](DndMcpAICsharpFun.Features.Entities.CanonicalText.EntityTextPieces.md)

Cuts an entity's text into pieces the embedding model (512 tokens) and the reranker can read whole.

 [FactionCanonicalTextRenderer](DndMcpAICsharpFun.Features.Entities.CanonicalText.FactionCanonicalTextRenderer.md)

 [FeatCanonicalTextRenderer](DndMcpAICsharpFun.Features.Entities.CanonicalText.FeatCanonicalTextRenderer.md)

 [FeatureSections](DndMcpAICsharpFun.Features.Entities.CanonicalText.FeatureSections.md)

Finds a class or subclass feature inside the long text of its entry, in every form the books print a feature
heading: its own line ("Flurry of Blows\nImmediately after…", 2014), a run-in heading ("Flurry of Blows. You can…",
2024), after a level ("Level 6: Aura of Protection\nYou radiate…"), or with the line break lost ("…modifier Flurry of
Blows Immediately…", as the store holds the 2014 monk). A mention in a sentence ("your Flurry of Blows, you can") and
a level-table row ("6th +3 Aura of Protection") are not headings.

 [GodCanonicalTextRenderer](DndMcpAICsharpFun.Features.Entities.CanonicalText.GodCanonicalTextRenderer.md)

 [ItemCanonicalTextRenderer](DndMcpAICsharpFun.Features.Entities.CanonicalText.ItemCanonicalTextRenderer.md)

 [LocationCanonicalTextRenderer](DndMcpAICsharpFun.Features.Entities.CanonicalText.LocationCanonicalTextRenderer.md)

 [LoreCanonicalTextRenderer](DndMcpAICsharpFun.Features.Entities.CanonicalText.LoreCanonicalTextRenderer.md)

 [MagicItemCanonicalTextRenderer](DndMcpAICsharpFun.Features.Entities.CanonicalText.MagicItemCanonicalTextRenderer.md)

 [MonsterCanonicalTextRenderer](DndMcpAICsharpFun.Features.Entities.CanonicalText.MonsterCanonicalTextRenderer.md)

 [ObjectCanonicalTextRenderer](DndMcpAICsharpFun.Features.Entities.CanonicalText.ObjectCanonicalTextRenderer.md)

Renders an `Object` entity (siege weapons, animated
objects, etc.) to canonical text: Armor Class, Hit Points, immunities/resistances, and attack
actions. A trimmed cousin of `MonsterCanonicalTextRenderer` — objects have no
ability scores, CR, speed, or legendary/lair actions.

 [PlaneCanonicalTextRenderer](DndMcpAICsharpFun.Features.Entities.CanonicalText.PlaneCanonicalTextRenderer.md)

 [RaceCanonicalTextRenderer](DndMcpAICsharpFun.Features.Entities.CanonicalText.RaceCanonicalTextRenderer.md)

 [RuleCanonicalTextRenderer](DndMcpAICsharpFun.Features.Entities.CanonicalText.RuleCanonicalTextRenderer.md)

 [SpellCanonicalTextRenderer](DndMcpAICsharpFun.Features.Entities.CanonicalText.SpellCanonicalTextRenderer.md)

 [SubclassCanonicalTextRenderer](DndMcpAICsharpFun.Features.Entities.CanonicalText.SubclassCanonicalTextRenderer.md)

 [SubraceCanonicalTextRenderer](DndMcpAICsharpFun.Features.Entities.CanonicalText.SubraceCanonicalTextRenderer.md)

 [TextPiece](DndMcpAICsharpFun.Features.Entities.CanonicalText.TextPiece.md)

A run of a text: its start offset and its characters.

 [TrapCanonicalTextRenderer](DndMcpAICsharpFun.Features.Entities.CanonicalText.TrapCanonicalTextRenderer.md)

 [VehicleMountCanonicalTextRenderer](DndMcpAICsharpFun.Features.Entities.CanonicalText.VehicleMountCanonicalTextRenderer.md)

 [WeaponCanonicalTextRenderer](DndMcpAICsharpFun.Features.Entities.CanonicalText.WeaponCanonicalTextRenderer.md)

### Interfaces

 [ISimpleEntityRenderer](DndMcpAICsharpFun.Features.Entities.CanonicalText.ISimpleEntityRenderer.md)

