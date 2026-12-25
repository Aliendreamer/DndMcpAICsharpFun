# <a id="DndMcpAICsharpFun_Features_Equipment_EquipmentCatalog"></a> Class EquipmentCatalog

Namespace: [DndMcpAICsharpFun.Features.Equipment](DndMcpAICsharpFun.Features.Equipment.md)  
Assembly: DndMcpAICsharpFun.dll  

The item list for the equipment and proficiency pickers. Item, magic item, weapon and armor entities of the edition
are read once (the system reference document is left out: its Item entries are rules text), each item's 5etools
<code>type</code> code is named through the books' item-types table, and the list is cached per edition.

```csharp
public sealed class EquipmentCatalog : IEquipmentCatalog
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EquipmentCatalog](DndMcpAICsharpFun.Features.Equipment.EquipmentCatalog.md)

#### Implements

[IEquipmentCatalog](DndMcpAICsharpFun.Features.Equipment.IEquipmentCatalog.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Equipment_EquipmentCatalog__ctor_DndMcpAICsharpFun_Features_Retrieval_Entities_IEntityRetrievalService_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__ZiggyCreatures_Caching_Fusion_IFusionCache_"></a> EquipmentCatalog\(IEntityRetrievalService, IDbContextFactory<AppDbContext\>, IFusionCache\)

The item list for the equipment and proficiency pickers. Item, magic item, weapon and armor entities of the edition
are read once (the system reference document is left out: its Item entries are rules text), each item's 5etools
<code>type</code> code is named through the books' item-types table, and the list is cached per edition.

```csharp
public EquipmentCatalog(IEntityRetrievalService retrieval, IDbContextFactory<AppDbContext> dbf, IFusionCache cache)
```

#### Parameters

`retrieval` [IEntityRetrievalService](DndMcpAICsharpFun.Features.Retrieval.Entities.IEntityRetrievalService.md)

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`cache` IFusionCache

## Fields

### <a id="DndMcpAICsharpFun_Features_Equipment_EquipmentCatalog_CacheDuration"></a> CacheDuration

```csharp
public static readonly TimeSpan CacheDuration
```

#### Field Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

## Methods

### <a id="DndMcpAICsharpFun_Features_Equipment_EquipmentCatalog_BonusesFor_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_Equipment_CatalogItem__System_String_"></a> BonusesFor\(IEnumerable<CatalogItem\>, string\)

The +N bonuses the books offer for a kind of item ("Armor", "Shield" or "Weapon"), read from the generic
"Armor, +1, +2, or +3" magic items; empty when the catalog has none.

```csharp
public static IReadOnlyList<int> BonusesFor(IEnumerable<CatalogItem> catalog, string kind)
```

#### Parameters

`catalog` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[CatalogItem](DndMcpAICsharpFun.Features.Equipment.CatalogItem.md)\>

`kind` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_Equipment_EquipmentCatalog_Build_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope__System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__"></a> Build\(IEnumerable<EntityEnvelope\>, IReadOnlyDictionary<string, string\>\)

The catalog of the given item entities: category from the type (code via <code class="paramref">codeNames</code>, or
the plain word), rarity, deduplicated by name and category, sorted by name. Pure, so it is tested without stores.

```csharp
public static IReadOnlyList<CatalogItem> Build(IEnumerable<EntityEnvelope> entities, IReadOnlyDictionary<string, string> codeNames)
```

#### Parameters

`entities` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>

`codeNames` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [string](https://learn.microsoft.com/dotnet/api/system.string)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CatalogItem](DndMcpAICsharpFun.Features.Equipment.CatalogItem.md)\>

### <a id="DndMcpAICsharpFun_Features_Equipment_EquipmentCatalog_GetAsync_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> GetAsync\(DndVersion, CancellationToken\)

```csharp
public Task<IReadOnlyList<CatalogItem>> GetAsync(DndVersion edition, CancellationToken ct)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CatalogItem](DndMcpAICsharpFun.Features.Equipment.CatalogItem.md)\>\>

