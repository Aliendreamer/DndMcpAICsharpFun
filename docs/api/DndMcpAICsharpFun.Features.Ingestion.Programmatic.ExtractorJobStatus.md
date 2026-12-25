# <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ExtractorJobStatus"></a> Class ExtractorJobStatus

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Programmatic](DndMcpAICsharpFun.Features.Ingestion.Programmatic.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record ExtractorJobStatus : IEquatable<ExtractorJobStatus>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ExtractorJobStatus](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ExtractorJobStatus.md)

#### Implements

[IEquatable<ExtractorJobStatus\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ExtractorJobStatus__ctor_System_String_System_Int32_System_Int32_System_String_"></a> ExtractorJobStatus\(string, int, int, string?\)

```csharp
public ExtractorJobStatus(string Status, int PagesDone, int PagesTotal, string? Error)
```

#### Parameters

`Status` [string](https://learn.microsoft.com/dotnet/api/system.string)

`PagesDone` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`PagesTotal` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Error` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ExtractorJobStatus_Error"></a> Error

```csharp
public string? Error { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ExtractorJobStatus_PagesDone"></a> PagesDone

```csharp
public int PagesDone { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ExtractorJobStatus_PagesTotal"></a> PagesTotal

```csharp
public int PagesTotal { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ExtractorJobStatus_Status"></a> Status

```csharp
public string Status { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

