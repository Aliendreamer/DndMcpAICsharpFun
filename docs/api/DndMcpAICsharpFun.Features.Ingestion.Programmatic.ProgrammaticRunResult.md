# <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ProgrammaticRunResult"></a> Class ProgrammaticRunResult

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Programmatic](DndMcpAICsharpFun.Features.Ingestion.Programmatic.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record ProgrammaticRunResult : IEquatable<ProgrammaticRunResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ProgrammaticRunResult](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ProgrammaticRunResult.md)

#### Implements

[IEquatable<ProgrammaticRunResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ProgrammaticRunResult__ctor_System_Int32_System_Int32_System_Int32_System_Collections_Generic_IReadOnlyList_System_String__System_Text_Json_JsonElement_System_Int32_System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_String__"></a> ProgrammaticRunResult\(int, int, int, IReadOnlyList<string\>, JsonElement, int, IReadOnlyList<string\>, IReadOnlyList<string\>?\)

```csharp
public ProgrammaticRunResult(int Entities, int Accepted, int NeedsReview, IReadOnlyList<string> Orphans, JsonElement Report, int Retired, IReadOnlyList<string> Moved, IReadOnlyList<string>? Warnings = null)
```

#### Parameters

`Entities` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Accepted` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`NeedsReview` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Orphans` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Report` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

`Retired` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Moved` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Warnings` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ProgrammaticRunResult_Accepted"></a> Accepted

```csharp
public int Accepted { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ProgrammaticRunResult_Entities"></a> Entities

```csharp
public int Entities { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ProgrammaticRunResult_Moved"></a> Moved

```csharp
public IReadOnlyList<string> Moved { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ProgrammaticRunResult_NeedsReview"></a> NeedsReview

```csharp
public int NeedsReview { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ProgrammaticRunResult_Orphans"></a> Orphans

```csharp
public IReadOnlyList<string> Orphans { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ProgrammaticRunResult_Report"></a> Report

```csharp
public JsonElement Report { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ProgrammaticRunResult_Retired"></a> Retired

```csharp
public int Retired { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ProgrammaticRunResult_Warnings"></a> Warnings

```csharp
public IReadOnlyList<string>? Warnings { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

