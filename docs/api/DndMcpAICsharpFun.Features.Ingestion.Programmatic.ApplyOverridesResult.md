# <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ApplyOverridesResult"></a> Class ApplyOverridesResult

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Programmatic](DndMcpAICsharpFun.Features.Ingestion.Programmatic.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record ApplyOverridesResult : IEquatable<ApplyOverridesResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ApplyOverridesResult](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ApplyOverridesResult.md)

#### Implements

[IEquatable<ApplyOverridesResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ApplyOverridesResult__ctor_System_Int32_System_Int32_System_Int32_"></a> ApplyOverridesResult\(int, int, int\)

```csharp
public ApplyOverridesResult(int Applied, int Accepted, int NeedsReview)
```

#### Parameters

`Applied` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Accepted` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`NeedsReview` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ApplyOverridesResult_Accepted"></a> Accepted

```csharp
public int Accepted { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ApplyOverridesResult_Applied"></a> Applied

```csharp
public int Applied { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ApplyOverridesResult_NeedsReview"></a> NeedsReview

```csharp
public int NeedsReview { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

