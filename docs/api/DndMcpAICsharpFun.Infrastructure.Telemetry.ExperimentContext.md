# <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_ExperimentContext"></a> Class ExperimentContext

Namespace: [DndMcpAICsharpFun.Infrastructure.Telemetry](DndMcpAICsharpFun.Infrastructure.Telemetry.md)  
Assembly: DndMcpAICsharpFun.dll  

The Langfuse v4 experiment an eval turn belongs to: the run, its dataset and the dataset item (the case).

```csharp
public sealed record ExperimentContext : IEquatable<ExperimentContext>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ExperimentContext](DndMcpAICsharpFun.Infrastructure.Telemetry.ExperimentContext.md)

#### Implements

[IEquatable<ExperimentContext\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_ExperimentContext__ctor_System_String_System_String_System_String_System_String_"></a> ExperimentContext\(string, string, string, string\)

The Langfuse v4 experiment an eval turn belongs to: the run, its dataset and the dataset item (the case).

```csharp
public ExperimentContext(string Id, string Name, string DatasetId, string ItemId)
```

#### Parameters

`Id` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`DatasetId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ItemId` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_ExperimentContext_DatasetId"></a> DatasetId

```csharp
public string DatasetId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_ExperimentContext_Id"></a> Id

```csharp
public string Id { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_ExperimentContext_ItemId"></a> ItemId

```csharp
public string ItemId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_ExperimentContext_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

