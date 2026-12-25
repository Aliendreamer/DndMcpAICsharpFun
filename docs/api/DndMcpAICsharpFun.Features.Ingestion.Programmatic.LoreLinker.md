# <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_LoreLinker"></a> Class LoreLinker

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Programmatic](DndMcpAICsharpFun.Features.Ingestion.Programmatic.md)  
Assembly: DndMcpAICsharpFun.dll  

Derives `RelatedLore`: for each non-Lore entity, the ids of its own book's Lore entries
that describe it (openspec entity-related-lore, decisions D2 and D3). Evidence tiers, strongest first:

<ol><li>Exact name: the Lore name equals the entity name (a plural Lore name such as "Beholders" counts). Every type.</li><li>Creatures only (`Monster`): a Lore name of two or more words inside the entity name as
whole words ("Black Dragon" in "Adult Black Dragon"); and family, a one-word Lore name that is one of the entity's
type words ("Demons" for a fiend tagged demon), with the Lore page not after the entity's page and the entity before
the next family-level Lore.</li><li>Follow-on: Lore entries directly after an exact-name link in book order, on the same page as it, or on the next
page when a generic creature subsection ("Lair Actions", "Regional Effects", "Lair Traits") or sharing a significant
word with the entity name. A follow-on that crosses a page adds the failing check `ByPageCheck`. The walk
stops at the first entry that fails, at a non-Lore entity, and at Lore that another entity owns.</li></ol>

At most `MaxLinks` links per entity, in page order.
Links stay within one book (the list given, and the entities' <code>SourceBook</code>). Declined Lore is never linked.

```csharp
public static class LoreLinker
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LoreLinker](DndMcpAICsharpFun.Features.Ingestion.Programmatic.LoreLinker.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_LoreLinker_ByPageCheck"></a> ByPageCheck

```csharp
public const string ByPageCheck = "lore-link-by-page"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_LoreLinker_MaxLinks"></a> MaxLinks

```csharp
public const int MaxLinks = 6
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_LoreLinker_Link_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope__"></a> Link\(IReadOnlyList<EntityEnvelope\>\)

```csharp
public static IReadOnlyList<EntityEnvelope> Link(IReadOnlyList<EntityEnvelope> bookInFileOrder)
```

#### Parameters

`bookInFileOrder` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_LoreLinker_WithoutCheck_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_"></a> WithoutCheck\(EntityEnvelope\)

The entity without a previously derived `ByPageCheck` (it is recomputed on every run).

```csharp
public static EntityEnvelope WithoutCheck(EntityEnvelope e)
```

#### Parameters

`e` [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

#### Returns

 [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

