# <a id="DndMcpAICsharpFun_Features_CharacterAdvice_EntityOptionProvider"></a> Class EntityOptionProvider

Namespace: [DndMcpAICsharpFun.Features.CharacterAdvice](DndMcpAICsharpFun.Features.CharacterAdvice.md)  
Assembly: DndMcpAICsharpFun.dll  

Cited subclass/feat/spell option menus, queried live from the typed <code>dnd_entities</code> store —
every option returned is a real entity with provenance, never invented. Subclass and class
spell menus are complete; the feat menu is a top-K sample (see `TopK`).

```csharp
public sealed class EntityOptionProvider
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntityOptionProvider](DndMcpAICsharpFun.Features.CharacterAdvice.EntityOptionProvider.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_EntityOptionProvider__ctor_DndMcpAICsharpFun_Features_Retrieval_Entities_IEntityRetrievalService_ZiggyCreatures_Caching_Fusion_IFusionCache_"></a> EntityOptionProvider\(IEntityRetrievalService, IFusionCache?\)

Cited subclass/feat/spell option menus, queried live from the typed <code>dnd_entities</code> store —
every option returned is a real entity with provenance, never invented. Subclass and class
spell menus are complete; the feat menu is a top-K sample (see `TopK`).

```csharp
public EntityOptionProvider(IEntityRetrievalService retrieval, IFusionCache? cache = null)
```

#### Parameters

`retrieval` [IEntityRetrievalService](DndMcpAICsharpFun.Features.Retrieval.Entities.IEntityRetrievalService.md)

`cache` IFusionCache?

## Fields

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_EntityOptionProvider_CacheName"></a> CacheName

The named FusionCache holding the option listings; `LevelUpOptionsInvalidator` clears it.

```csharp
public const string CacheName = "level-up-options"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_EntityOptionProvider_CacheTag"></a> CacheTag

The tag every cached listing carries, so one call drops them all.

```csharp
public const string CacheTag = "level-up-options"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_EntityOptionProvider_AllFeats_System_String_System_Threading_CancellationToken_"></a> AllFeats\(string, CancellationToken\)

EVERY feat of the edition, by a structured type and edition listing (never a ranked sample), each with its
prerequisite, repeatable flag and category from the stored fields. Sorted by name, a name once.

```csharp
public Task<IReadOnlyList<EntityOptionProvider.FeatEntry>> AllFeats(string edition, CancellationToken ct)
```

#### Parameters

`edition` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityOptionProvider](DndMcpAICsharpFun.Features.CharacterAdvice.EntityOptionProvider.md).[FeatEntry](DndMcpAICsharpFun.Features.CharacterAdvice.EntityOptionProvider.FeatEntry.md)\>\>

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_EntityOptionProvider_FeatOptions_System_String_System_Threading_CancellationToken_System_String_"></a> FeatOptions\(string, CancellationToken, string?\)

Feat options for an edition — a top-K sample of Type=Feat entities (concept-ranked callers only).

```csharp
public Task<IReadOnlyList<CitedOption>> FeatOptions(string edition, CancellationToken ct, string? concept = null)
```

#### Parameters

`edition` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`concept` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CitedOption](DndMcpAICsharpFun.Features.CharacterAdvice.CitedOption.md)\>\>

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_EntityOptionProvider_FindExactAsync_DndMcpAICsharpFun_Domain_Entities_EntityType_System_String_System_String_System_Threading_CancellationToken_"></a> FindExactAsync\(EntityType, string, string, CancellationToken\)

The entity of that exact name, type and edition by a payload filter (no embedding). A name typed in another case
("ranger") is tried once more in title case, and then found by comparing ignoring case over the type's whole
listing. Of several books' entries the player's handbook wins. Null when there is none.

```csharp
public Task<EntityEnvelope?> FindExactAsync(EntityType type, string name, string edition, CancellationToken ct)
```

#### Parameters

`type` [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)?\>

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_EntityOptionProvider_SpellOptions_System_String_System_Int32_System_String_System_Threading_CancellationToken_System_String_"></a> SpellOptions\(string, int, string, CancellationToken, string?\)

Spell options for a spell list (<code class="paramref">className</code>), level and edition: the spells the class can
learn at <code class="paramref">spellLevel</code>, from the class-list join. Without a concept that is the whole list,
sorted by name; with one, the concept search hits that are on the list, or the whole list if none are.
Empty when the class has no list (no option is better than a wrong one).

```csharp
public Task<IReadOnlyList<CitedOption>> SpellOptions(string className, int spellLevel, string edition, CancellationToken ct, string? concept = null)
```

#### Parameters

`className` [string](https://learn.microsoft.com/dotnet/api/system.string)

`spellLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`edition` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`concept` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CitedOption](DndMcpAICsharpFun.Features.CharacterAdvice.CitedOption.md)\>\>

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_EntityOptionProvider_SubclassOptions_System_String_System_String_System_Threading_CancellationToken_"></a> SubclassOptions\(string, string, CancellationToken\)

Every stored subclass of a class and edition, sorted, each name once. The class is not a payload field Qdrant
can filter on, so all subclasses of the edition are fetched and kept by `ClassName`.

```csharp
public Task<IReadOnlyList<CitedOption>> SubclassOptions(string className, string edition, CancellationToken ct)
```

#### Parameters

`className` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CitedOption](DndMcpAICsharpFun.Features.CharacterAdvice.CitedOption.md)\>\>

