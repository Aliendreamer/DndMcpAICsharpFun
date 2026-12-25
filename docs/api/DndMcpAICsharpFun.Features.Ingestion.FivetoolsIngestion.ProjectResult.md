# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_ProjectResult"></a> Class ProjectResult

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.md)  
Assembly: DndMcpAICsharpFun.dll  

Result of projecting one book's canonical tables from local 5etools data.

```csharp
public sealed record ProjectResult : IEquatable<ProjectResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ProjectResult](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.ProjectResult.md)

#### Implements

[IEquatable<ProjectResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_ProjectResult__ctor_System_Boolean_System_String_System_Int32_"></a> ProjectResult\(bool, string?, int\)

Result of projecting one book's canonical tables from local 5etools data.

```csharp
public ProjectResult(bool Skipped, string? SkipReason, int TableCount)
```

#### Parameters

`Skipped` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`SkipReason` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`TableCount` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_ProjectResult_SkipReason"></a> SkipReason

```csharp
public string? SkipReason { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_ProjectResult_Skipped"></a> Skipped

```csharp
public bool Skipped { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_ProjectResult_TableCount"></a> TableCount

```csharp
public int TableCount { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

