# <a id="DndMcpAICsharpFun_Features_Equipment"></a> Namespace DndMcpAICsharpFun.Features.Equipment

### Classes

 [CatalogItem](DndMcpAICsharpFun.Features.Equipment.CatalogItem.md)

One pickable item: its type group, rarity ("Mundane" when it has none) and book. <code>WeaponCategory</code> is the
book's "simple" / "martial" value of a weapon; <code>Magic</code> is true for a magic item; <code>Price</code> is in copper pieces,
null when the book gives none.

 [EquipmentCatalog](DndMcpAICsharpFun.Features.Equipment.EquipmentCatalog.md)

The item list for the equipment and proficiency pickers. Item, magic item, weapon and armor entities of the edition
are read once (the system reference document is left out: its Item entries are rules text), each item's 5etools
<code>type</code> code is named through the books' item-types table, and the list is cached per edition.

 [MagicVariantName](DndMcpAICsharpFun.Features.Equipment.MagicVariantName.md)

The name of a +N armour, shield or weapon: the plain item's name, a space and "+N" ("Plate Armor +2"). The books list
these as one generic magic item per kind ("Armor, +1, +2, or +3") with a <code>variants</code> list; the equipment picker
builds the name from the chosen item and bonus, and the engine reads the bonus back from it.

 [ProficiencyOptions](DndMcpAICsharpFun.Features.Equipment.ProficiencyOptions.md)

The proficiency pick lists, derived from the catalog: nothing is named in code but the group names the books
give their item types and the weapon categories.

### Interfaces

 [IEquipmentCatalog](DndMcpAICsharpFun.Features.Equipment.IEquipmentCatalog.md)

Every item of an edition the hero editor can offer, read from the ingested books.

