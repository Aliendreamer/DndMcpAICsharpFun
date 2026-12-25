# <a id="DndMcpAICsharpFun_Features_Ingestion_Entities_EntityIngestionResult"></a> Class EntityIngestionResult

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Entities](DndMcpAICsharpFun.Features.Ingestion.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

Result of a single entity-ingest run, including 5etools enrichment coverage counts.

```csharp
public sealed record EntityIngestionResult : IEquatable<EntityIngestionResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntityIngestionResult](DndMcpAICsharpFun.Features.Ingestion.Entities.EntityIngestionResult.md)

#### Implements

[IEquatable<EntityIngestionResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Entities_EntityIngestionResult__ctor_System_Int32_System_Int32_System_Int32_"></a> EntityIngestionResult\(int, int, int\)

Result of a single entity-ingest run, including 5etools enrichment coverage counts.

```csharp
public EntityIngestionResult(int TotalEntities, int MatchedFivetools, int Unmatched)
```

#### Parameters

`TotalEntities` [int](https://learn.microsoft.com/dotnet/api/system.int32)

Number of entities attempted (rendered + embedded).

`MatchedFivetools` [int](https://learn.microsoft.com/dotnet/api/system.int32)

Entities that had a matching 5etools file record.

`Unmatched` [int](https://learn.microsoft.com/dotnet/api/system.int32)

Entities with no 5etools match (ingested without enrichment).

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_Entities_EntityIngestionResult_MatchedFivetools"></a> MatchedFivetools

Entities that had a matching 5etools file record.

```csharp
public int MatchedFivetools { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Entities_EntityIngestionResult_TotalEntities"></a> TotalEntities

Number of entities attempted (rendered + embedded).

```csharp
public int TotalEntities { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Entities_EntityIngestionResult_Unmatched"></a> Unmatched

Entities with no 5etools match (ingested without enrichment).

```csharp
public int Unmatched { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

