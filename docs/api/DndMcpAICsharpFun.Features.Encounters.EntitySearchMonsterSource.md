# <a id="DndMcpAICsharpFun_Features_Encounters_EntitySearchMonsterSource"></a> Class EntitySearchMonsterSource

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

Production `IEncounterMonsterSource`: retrieves monster candidates from the
structured entity store via `IEntityRetrievalService`.

```csharp
public sealed class EntitySearchMonsterSource : IEncounterMonsterSource
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntitySearchMonsterSource](DndMcpAICsharpFun.Features.Encounters.EntitySearchMonsterSource.md)

#### Implements

[IEncounterMonsterSource](DndMcpAICsharpFun.Features.Encounters.IEncounterMonsterSource.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Remarks

Lists whole entities, because the challenge rating lives in their <code>Fields</code>. Entries with no usable CR
(missing or unparseable) are skipped rather than thrown.

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_EntitySearchMonsterSource__ctor_DndMcpAICsharpFun_Features_Retrieval_Entities_IEntityRetrievalService_"></a> EntitySearchMonsterSource\(IEntityRetrievalService\)

Production `IEncounterMonsterSource`: retrieves monster candidates from the
structured entity store via `IEntityRetrievalService`.

```csharp
public EntitySearchMonsterSource(IEntityRetrievalService search)
```

#### Parameters

`search` [IEntityRetrievalService](DndMcpAICsharpFun.Features.Retrieval.Entities.IEntityRetrievalService.md)

#### Remarks

Lists whole entities, because the challenge rating lives in their <code>Fields</code>. Entries with no usable CR
(missing or unparseable) are skipped rather than thrown.

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_EntitySearchMonsterSource_FindAsync_DndMcpAICsharpFun_Domain_DndVersion_System_Double_System_Double_System_String_System_Boolean_System_Int32_System_Threading_CancellationToken_System_String_"></a> FindAsync\(DndVersion, double, double, string?, bool, int, CancellationToken, string?\)

```csharp
public Task<IReadOnlyList<MonsterRef>> FindAsync(DndVersion ed, double crGte, double crLte, string? theme, bool srdOnly, int limit, CancellationToken ct, string? environment = null)
```

#### Parameters

`ed` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`crGte` [double](https://learn.microsoft.com/dotnet/api/system.double)

`crLte` [double](https://learn.microsoft.com/dotnet/api/system.double)

`theme` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`srdOnly` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`limit` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`environment` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterRef](DndMcpAICsharpFun.Features.Encounters.MonsterRef.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Encounters_EntitySearchMonsterSource_ListAllAsync_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> ListAllAsync\(DndVersion, CancellationToken\)

Every monster of the edition (the structured filter lists them all, no semantic top-K), CR 0 to 30.

```csharp
public Task<IReadOnlyList<MonsterRef>> ListAllAsync(DndVersion ed, CancellationToken ct)
```

#### Parameters

`ed` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterRef](DndMcpAICsharpFun.Features.Encounters.MonsterRef.md)\>\>

