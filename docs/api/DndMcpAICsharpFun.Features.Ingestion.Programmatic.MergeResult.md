# <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_MergeResult"></a> Class MergeResult

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Programmatic](DndMcpAICsharpFun.Features.Ingestion.Programmatic.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record MergeResult : IEquatable<MergeResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MergeResult](DndMcpAICsharpFun.Features.Ingestion.Programmatic.MergeResult.md)

#### Implements

[IEquatable<MergeResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_MergeResult__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope__System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Ingestion_Programmatic_FieldOverride__"></a> MergeResult\(IReadOnlyList<EntityEnvelope\>, IReadOnlyList<string\>, IReadOnlyList<FieldOverride\>\)

```csharp
public MergeResult(IReadOnlyList<EntityEnvelope> Entities, IReadOnlyList<string> OrphanedEntityIds, IReadOnlyList<FieldOverride> Retired)
```

#### Parameters

`Entities` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>

`OrphanedEntityIds` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Retired` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FieldOverride](DndMcpAICsharpFun.Features.Ingestion.Programmatic.FieldOverride.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_MergeResult_Entities"></a> Entities

```csharp
public IReadOnlyList<EntityEnvelope> Entities { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_MergeResult_OrphanedEntityIds"></a> OrphanedEntityIds

```csharp
public IReadOnlyList<string> OrphanedEntityIds { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_MergeResult_Retired"></a> Retired

```csharp
public IReadOnlyList<FieldOverride> Retired { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FieldOverride](DndMcpAICsharpFun.Features.Ingestion.Programmatic.FieldOverride.md)\>

