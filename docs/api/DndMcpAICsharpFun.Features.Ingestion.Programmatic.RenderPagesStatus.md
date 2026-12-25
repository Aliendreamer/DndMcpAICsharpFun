# <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_RenderPagesStatus"></a> Class RenderPagesStatus

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Programmatic](DndMcpAICsharpFun.Features.Ingestion.Programmatic.md)  
Assembly: DndMcpAICsharpFun.dll  

Progress of the extractor's page pre-render job (one at a time; it keeps the last run's numbers).

```csharp
public sealed record RenderPagesStatus : IEquatable<RenderPagesStatus>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RenderPagesStatus](DndMcpAICsharpFun.Features.Ingestion.Programmatic.RenderPagesStatus.md)

#### Implements

[IEquatable<RenderPagesStatus\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_RenderPagesStatus__ctor_System_Boolean_System_Int32_System_Int32_System_String_System_Int32_System_Int32_System_Int32_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_Nullable_System_Double__System_Nullable_System_Double__"></a> RenderPagesStatus\(bool, int, int, string?, int, int, int, IReadOnlyDictionary<string, string\>, double?, double?\)

Progress of the extractor's page pre-render job (one at a time; it keeps the last run's numbers).

```csharp
public RenderPagesStatus(bool Running, int BooksDone, int BooksTotal, string? CurrentBook, int Rendered, int Skipped, int Failed, IReadOnlyDictionary<string, string> Errors, double? StartedAt, double? FinishedAt)
```

#### Parameters

`Running` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`BooksDone` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`BooksTotal` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`CurrentBook` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Rendered` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Skipped` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Failed` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Errors` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [string](https://learn.microsoft.com/dotnet/api/system.string)\>

`StartedAt` [double](https://learn.microsoft.com/dotnet/api/system.double)?

`FinishedAt` [double](https://learn.microsoft.com/dotnet/api/system.double)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_RenderPagesStatus_BooksDone"></a> BooksDone

```csharp
public int BooksDone { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_RenderPagesStatus_BooksTotal"></a> BooksTotal

```csharp
public int BooksTotal { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_RenderPagesStatus_CurrentBook"></a> CurrentBook

```csharp
public string? CurrentBook { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_RenderPagesStatus_Errors"></a> Errors

```csharp
public IReadOnlyDictionary<string, string> Errors { get; init; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_RenderPagesStatus_Failed"></a> Failed

```csharp
public int Failed { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_RenderPagesStatus_FinishedAt"></a> FinishedAt

```csharp
public double? FinishedAt { get; init; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)?

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_RenderPagesStatus_Rendered"></a> Rendered

```csharp
public int Rendered { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_RenderPagesStatus_Running"></a> Running

```csharp
public bool Running { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_RenderPagesStatus_Skipped"></a> Skipped

```csharp
public int Skipped { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_RenderPagesStatus_StartedAt"></a> StartedAt

```csharp
public double? StartedAt { get; init; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)?

