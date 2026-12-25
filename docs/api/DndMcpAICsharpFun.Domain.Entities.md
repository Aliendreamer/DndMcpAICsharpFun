# <a id="DndMcpAICsharpFun_Domain_Entities"></a> Namespace DndMcpAICsharpFun.Domain.Entities

### Namespaces

 [DndMcpAICsharpFun.Domain.Entities.Fields](DndMcpAICsharpFun.Domain.Entities.Fields.md)

### Classes

 [CanonicalBookMetadata](DndMcpAICsharpFun.Domain.Entities.CanonicalBookMetadata.md)

 [CanonicalCell](DndMcpAICsharpFun.Domain.Entities.CanonicalCell.md)

One table cell: a value plus optional provenance.

 [CanonicalChoiceOption](DndMcpAICsharpFun.Domain.Entities.CanonicalChoiceOption.md)

One option of a choice-set, pointing at a row of a table.

 [CanonicalChoiceSet](DndMcpAICsharpFun.Domain.Entities.CanonicalChoiceSet.md)

A first-class set of mutually-exclusive options (e.g. draconic ancestry).

 [CanonicalFeatureUse](DndMcpAICsharpFun.Domain.Entities.CanonicalFeatureUse.md)

How often one limited feature can be used, as a book file's <code>featureUses</code> says it. Keys are stored in
heroes' states: never change one.

 [CanonicalItemWeight](DndMcpAICsharpFun.Domain.Entities.CanonicalItemWeight.md)

One weight of a book file's <code>itemWeights</code>, for an item whose entry has none.

 [CanonicalJsonFile](DndMcpAICsharpFun.Domain.Entities.CanonicalJsonFile.md)

 [CanonicalJsonSchema](DndMcpAICsharpFun.Domain.Entities.CanonicalJsonSchema.md)

 [CanonicalMagicItemGuide](DndMcpAICsharpFun.Domain.Entities.CanonicalMagicItemGuide.md)

One row of a book file's <code>magicItemGuide</code>: how many magic items a hero of these levels starts with.

 [CanonicalStartingEquipment](DndMcpAICsharpFun.Domain.Entities.CanonicalStartingEquipment.md)

What a class or background of a book file's <code>startingEquipment</code> gives a new hero.

 [CanonicalTable](DndMcpAICsharpFun.Domain.Entities.CanonicalTable.md)

A first-class relational table (named columns + rows of typed cells). <code class="paramref">HandAdded</code> marks one a
person typed; it is kept when the file is written again.

 [CanonicalTableRow](DndMcpAICsharpFun.Domain.Entities.CanonicalTableRow.md)

 [CanonicalTreasureTable](DndMcpAICsharpFun.Domain.Entities.CanonicalTreasureTable.md)

One table of a book file's <code>treasureTables</code>.

 [DataSources](DndMcpAICsharpFun.Domain.Entities.DataSources.md)

 [EntityCheck](DndMcpAICsharpFun.Domain.Entities.EntityCheck.md)

One deterministic self-check run by the programmatic extractor against an entity.

 [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

 [EntityIdSlug](DndMcpAICsharpFun.Domain.Entities.EntityIdSlug.md)

 [EntityNote](DndMcpAICsharpFun.Domain.Entities.EntityNote.md)

A writer's margin note printed on the entity's page (a Bigby or Diancastra aside, a Mordenkainen note), kept
beside the entity rather than in its `CanonicalText`. <code class="paramref">By</code> is the
signature line ("Diancastra"), null when the note is unsigned.

 [EntityProvenance](DndMcpAICsharpFun.Domain.Entities.EntityProvenance.md)

Where on the source PDF an entity was read from (pages and bounding boxes).

 [FirstAppearance](DndMcpAICsharpFun.Domain.Entities.FirstAppearance.md)

 [PackageChoice](DndMcpAICsharpFun.Domain.Entities.PackageChoice.md)

 [PackageItem](DndMcpAICsharpFun.Domain.Entities.PackageItem.md)

One line of a package. The name is an item of the book's edition where there is one, else the book's words.

 [PackageOption](DndMcpAICsharpFun.Domain.Entities.PackageOption.md)

One of the things a choice offers.

 [PackagePick](DndMcpAICsharpFun.Domain.Entities.PackagePick.md)

"Any simple weapon": <code class="paramref">Count</code> items the player picks from the list.

 [PactSlotRow](DndMcpAICsharpFun.Domain.Entities.PactSlotRow.md)

 [PageBox](DndMcpAICsharpFun.Domain.Entities.PageBox.md)

 [ProvenancePage](DndMcpAICsharpFun.Domain.Entities.ProvenancePage.md)

 [ProvenanceRef](DndMcpAICsharpFun.Domain.Entities.ProvenanceRef.md)

A reference to the prose chunk a fact derives from (prose stays in Qdrant dnd_blocks).

 [Revision](DndMcpAICsharpFun.Domain.Entities.Revision.md)

 [SpellSlotsRow](DndMcpAICsharpFun.Domain.Entities.SpellSlotsRow.md)

 [SpellcastingBlock](DndMcpAICsharpFun.Domain.Entities.SpellcastingBlock.md)

 [StartingGold](DndMcpAICsharpFun.Domain.Entities.StartingGold.md)

The gold a 2014 class rolls instead of every package: dice, sides, and what the sum is multiplied by.

 [TreasureDice](DndMcpAICsharpFun.Domain.Entities.TreasureDice.md)

<code class="paramref">Count</code>d<code class="paramref">Size</code> less <code class="paramref">Minus</code>, times <code class="paramref">Times</code>.
A die of one side is a printed fixed number ("roll once").

 [TreasureDraw](DndMcpAICsharpFun.Domain.Entities.TreasureDraw.md)

So many rolls on the table with the key <code class="paramref">Table</code>.

 [TreasureTableRow](DndMcpAICsharpFun.Domain.Entities.TreasureTableRow.md)

What a roll from <code class="paramref">From</code> to <code class="paramref">To</code> gives.

 [UseCount](DndMcpAICsharpFun.Domain.Entities.UseCount.md)

Sum of the parts that are set, at least <code class="paramref">Least</code>. <code class="paramref">Column</code> is a column of
the class's level table; <code class="paramref">ByLevel</code> is level reached to number.

 [UsesBack](DndMcpAICsharpFun.Domain.Entities.UsesBack.md)

What a rest gives back: all, or a number.

### Enums

 [EntityDisposition](DndMcpAICsharpFun.Domain.Entities.EntityDisposition.md)

Per-candidate extraction disposition — the trust signal that supersedes the legacy
<code>needsReview</code> boolean (parent prose-grounded-knowledge-model design.md §I,
capability <code>extraction-disposition</code>). <code>Accepted</code> is 0 so canonical entities
written before this change (which lack the field) deserialize as <code>Accepted</code>,
preserving prior human-reviewed output.

 [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

 [FeatureUseKind](DndMcpAICsharpFun.Domain.Entities.FeatureUseKind.md)

 [ItemWeightOrigin](DndMcpAICsharpFun.Domain.Entities.ItemWeightOrigin.md)

Where a weight comes from, best first. <code>Entry</code> is the item's own <code>fields.weight</code> and is never
written in the list.

 [MagicCampaign](DndMcpAICsharpFun.Domain.Entities.MagicCampaign.md)

How much magic the 2014 rules expect in a campaign. The 2024 rules have one row for all.

 [SpellPreparation](DndMcpAICsharpFun.Domain.Entities.SpellPreparation.md)

 [SpellcastingType](DndMcpAICsharpFun.Domain.Entities.SpellcastingType.md)

 [TreasureTableKind](DndMcpAICsharpFun.Domain.Entities.TreasureTableKind.md)

What a table of a book file's <code>treasureTables</code> is rolled for.

 [TreasureTheme](DndMcpAICsharpFun.Domain.Entities.TreasureTheme.md)

The themes of the 2024 magic item tables.

