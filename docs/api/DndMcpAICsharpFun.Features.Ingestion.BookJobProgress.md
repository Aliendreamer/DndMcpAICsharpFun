# <a id="DndMcpAICsharpFun_Features_Ingestion_BookJobProgress"></a> Class BookJobProgress

Namespace: [DndMcpAICsharpFun.Features.Ingestion](DndMcpAICsharpFun.Features.Ingestion.md)  
Assembly: DndMcpAICsharpFun.dll  

Progress of a long book job: pages (or steps) done of total; <code>Total</code> is 0 while unknown.

```csharp
public sealed record BookJobProgress : IEquatable<BookJobProgress>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookJobProgress](DndMcpAICsharpFun.Features.Ingestion.BookJobProgress.md)

#### Implements

[IEquatable<BookJobProgress\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_BookJobProgress__ctor_System_Int32_System_Int32_System_String_"></a> BookJobProgress\(int, int, string?\)

Progress of a long book job: pages (or steps) done of total; <code>Total</code> is 0 while unknown.

```csharp
public BookJobProgress(int Done, int Total, string? Note)
```

#### Parameters

`Done` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Total` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Note` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_BookJobProgress_Done"></a> Done

```csharp
public int Done { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_BookJobProgress_Note"></a> Note

```csharp
public string? Note { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Ingestion_BookJobProgress_Total"></a> Total

```csharp
public int Total { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

