# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_Providers"></a> Namespace DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers

### Classes

 [ArmorBackfillProvider](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers.ArmorBackfillProvider.md)

`IFivetoolsBackfillProvider` for `Armor` — the armor
partition of the base-item split (see `BaseItemPartition`): every mundane
items-base.json/items.json element whose <code>"type"</code> code (source suffix stripped) is
LA/MA/HA/S. Projects the RAW <code>fields</code> shape the
`ArmorCanonicalTextRenderer` reads (<code>type</code> +
<code>ac</code> + <code>entries</code>) — NOT a curated domain-record shape.

 [BackgroundBackfillProvider](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers.BackgroundBackfillProvider.md)

`IFivetoolsBackfillProvider` for `Background`. Reads
<code>backgrounds.json</code>'s <code>"background"</code> array (no filter — every background qualifies)
and projects the RAW <code>fields</code> shape the
`BackgroundCanonicalTextRenderer` reads
(<code>skillProficiencies</code> + <code>entries</code>) — NOT a curated domain-record shape.

 [BaseItemPartition](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers.BaseItemPartition.md)

The ONE partition definition shared by `ItemBackfillProvider`,
`WeaponBackfillProvider`, and `ArmorBackfillProvider` so a mundane
base item is claimed by exactly one of the three. Classification mirrors the existing
field-fill mappers (`FivetoolsWeaponMapper`,
`FivetoolsArmorMapper`): a <code>"weaponCategory"</code> property means Weapon;
a <code>"type"</code> code of LA/MA/HA/S (armor — any <code>"|SOURCE"</code> suffix stripped, e.g.
<code>"LA|XPHB"</code> -&gt; <code>"LA"</code>) means Armor; everything else mundane is Item. Rarity-present
items (magic items, handled entirely separately by `MagicItemBackfillProvider`)
are excluded via `IsMundane` — the exact complement of that provider's
rarity-present filter — so none of the three ever double-counts a magic item.

 [ConditionBackfillProvider](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers.ConditionBackfillProvider.md)

`IFivetoolsBackfillProvider` for `Condition`. Reads
<code>conditionsdiseases.json</code>'s <code>"condition"</code> array ONLY (the sibling <code>"disease"</code>
array is out of scope for this type) and projects the RAW <code>fields</code> shape the
`ConditionCanonicalTextRenderer` reads
(<code>entries</code> only) — NOT a curated domain-record shape.

 [DiseasePoisonBackfillProvider](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers.DiseasePoisonBackfillProvider.md)

`IFivetoolsBackfillProvider` for `DiseasePoison`. Reads
<code>conditionsdiseases.json</code>'s <code>"disease"</code> array ONLY — the only 5etools source that
maps to this type. 5etools has no separate poisons file/array; poison items live in
<code>items.json</code> as mundane gear (type <code>"G"</code>, rarity absent, tagged with
<code>poisonTypes</code>) and are backfilled as `Item` instead (see
`ItemBackfillProvider`) — matching the existing
`FivetoolsSourceRegistry`'s registration of this type
(<code>AddGlobal("conditionsdiseases.json", EntityType.DiseasePoison, "disease")</code>, no
registration for a "poison" array). Projects the RAW <code>fields</code> shape the
`DiseasePoisonCanonicalTextRenderer` reads
(<code>entries</code> only) — NOT a curated domain-record shape.

 [FeatBackfillProvider](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers.FeatBackfillProvider.md)

`IFivetoolsBackfillProvider` for `Feat`. Reads
<code>feats.json</code>'s <code>"feat"</code> array (no filter — every feat qualifies) and projects the
RAW <code>fields</code> shape the `FeatCanonicalTextRenderer`
reads (<code>prerequisite</code> + <code>entries</code>) — NOT a curated domain-record shape.

 [GodBackfillProvider](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers.GodBackfillProvider.md)

`IFivetoolsBackfillProvider` for `God`. Reads
<code>deities.json</code>'s <code>"deity"</code> array (no filter — every deity qualifies) and projects
the RAW <code>fields</code> shape the `GodCanonicalTextRenderer`
reads (<code>pantheon</code>/<code>symbol</code>/<code>alignment</code>/<code>domains</code> + <code>entries</code>) — NOT a
curated domain-record shape.

 [ItemBackfillProvider](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers.ItemBackfillProvider.md)

`IFivetoolsBackfillProvider` for `Item` — the mundane
"everything else" partition of the base-item split (see `BaseItemPartition`):
every mundane items-base.json/items.json element that is neither a weapon
(`WeaponBackfillProvider`) nor armor (`ArmorBackfillProvider`).
Projects the RAW <code>fields</code> shape the
`ItemCanonicalTextRenderer` reads (<code>type</code> +
<code>value</code> + <code>entries</code>) — NOT a curated domain-record shape.

 [MagicItemBackfillProvider](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers.MagicItemBackfillProvider.md)

`IFivetoolsBackfillProvider` for `MagicItem`. Reads
<code>items.json</code>'s <code>"item"</code> array, filtering out mundane items (rarity absent or
<code>"none"</code>), and projects the RAW <code>fields</code> shape the
`MagicItemCanonicalTextRenderer` reads
(<code>rarity</code>/<code>type</code>/<code>reqAttune</code> + <code>entries</code>) — NOT a curated domain-record
shape.

 [MonsterBackfillProvider](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers.MonsterBackfillProvider.md)

`IFivetoolsBackfillProvider` for `Monster`. Lifts the curated
field-projection logic verbatim from the retired <code>MonsterBackfillService</code> (all-source
bestiary-*.json enumeration and the exact <code>BuildEntity</code>/<code>BuildFields</code>/<code>GetKeywords</code>
bodies) so the generic `EntityBackfillService` can drive Monster backfill.

 [SpellBackfillProvider](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers.SpellBackfillProvider.md)

`IFivetoolsBackfillProvider` for `Spell`. Lifts the curated
field-projection logic verbatim from the retired <code>SpellBackfillService</code> (all-source
spells-*.json enumeration — the per-source filter is removed since the generic engine filters by
source — and the exact <code>BuildEntity</code>/<code>BuildFields</code> bodies) so the generic
`EntityBackfillService` can drive Spell backfill.

 [TrapBackfillProvider](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers.TrapBackfillProvider.md)

`IFivetoolsBackfillProvider` for `Trap`. Reads
<code>trapshazards.json</code>'s <code>"trap"</code> array ONLY (the sibling <code>"hazard"</code> array has no
modeled `EntityType` and is out of scope here — it is surfaced only via the
coverage service's unmodeled bucket) and projects the RAW <code>fields</code> shape the
`TrapCanonicalTextRenderer` reads
(<code>trapHazType</code> + <code>entries</code>) — NOT a curated domain-record shape.

 [VehicleBackfillProvider](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers.VehicleBackfillProvider.md)

`IFivetoolsBackfillProvider` for `VehicleMount`. Reads
<code>vehicles.json</code>'s <code>"vehicle"</code> array (no filter — every vehicle/mount qualifies; the
sibling <code>"vehicleUpgrade"</code> array has no modeled `EntityType` and is out of
scope here) and projects the RAW <code>fields</code> shape the
`VehicleMountCanonicalTextRenderer` reads
(<code>vehicleType</code> + <code>entries</code>) — NOT a curated domain-record shape.

 [WeaponBackfillProvider](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers.WeaponBackfillProvider.md)

`IFivetoolsBackfillProvider` for `Weapon` — the weapon
partition of the base-item split (see `BaseItemPartition`): every mundane
items-base.json/items.json element carrying a <code>"weaponCategory"</code> property. Projects the
RAW <code>fields</code> shape the `WeaponCanonicalTextRenderer`
reads (<code>weaponCategory</code>/<code>dmg1</code>/<code>dmgType</code> + <code>entries</code>) — NOT a curated
domain-record shape.

### Enums

 [BaseItemPartition.Kind](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers.BaseItemPartition.Kind.md)

