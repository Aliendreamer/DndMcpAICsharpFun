# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FieldFillResult"></a> Class FieldFillResult

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.md)  
Assembly: DndMcpAICsharpFun.dll  

Result of a per-book 5etools field-fill pass. `FilledByType` counts entities whose
<code>Fields</code> actually changed (fill-missing-only merge), keyed by `EntityType`;
`EntitiesTouched` is the total across all types. A book with no
`FivetoolsSourceKey` yields `NoSourceKey` (no write); a
source key whose canonical file doesn't exist yet yields `NoCanonical` (no write).

```csharp
public sealed record FieldFillResult : IEquatable<FieldFillResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FieldFillResult](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FieldFillResult.md)

#### Implements

[IEquatable<FieldFillResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FieldFillResult__ctor_System_Boolean_System_String_System_Collections_Generic_IReadOnlyDictionary_DndMcpAICsharpFun_Domain_Entities_EntityType_System_Int32__System_Int32_"></a> FieldFillResult\(bool, string?, IReadOnlyDictionary<EntityType, int\>, int\)

Result of a per-book 5etools field-fill pass. `FilledByType` counts entities whose
<code>Fields</code> actually changed (fill-missing-only merge), keyed by `EntityType`;
`EntitiesTouched` is the total across all types. A book with no
`FivetoolsSourceKey` yields `NoSourceKey` (no write); a
source key whose canonical file doesn't exist yet yields `NoCanonical` (no write).

```csharp
public FieldFillResult(bool HasSourceKey, string? CanonicalPath, IReadOnlyDictionary<EntityType, int> FilledByType, int EntitiesTouched)
```

#### Parameters

`HasSourceKey` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`CanonicalPath` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`FilledByType` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`EntitiesTouched` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FieldFillResult_CanonicalPath"></a> CanonicalPath

```csharp
public string? CanonicalPath { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FieldFillResult_EntitiesTouched"></a> EntitiesTouched

```csharp
public int EntitiesTouched { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FieldFillResult_FilledByType"></a> FilledByType

```csharp
public IReadOnlyDictionary<EntityType, int> FilledByType { get; init; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FieldFillResult_HasSourceKey"></a> HasSourceKey

```csharp
public bool HasSourceKey { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FieldFillResult_NoSourceKey"></a> NoSourceKey

```csharp
public static FieldFillResult NoSourceKey { get; }
```

#### Property Value

 [FieldFillResult](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FieldFillResult.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FieldFillResult_NoCanonical_System_String_"></a> NoCanonical\(string\)

```csharp
public static FieldFillResult NoCanonical(string canonicalPath)
```

#### Parameters

`canonicalPath` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [FieldFillResult](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FieldFillResult.md)

