# <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ExtractorBlocksResult"></a> Class ExtractorBlocksResult

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Programmatic](DndMcpAICsharpFun.Features.Ingestion.Programmatic.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record ExtractorBlocksResult : IEquatable<ExtractorBlocksResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ExtractorBlocksResult](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ExtractorBlocksResult.md)

#### Implements

[IEquatable<ExtractorBlocksResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ExtractorBlocksResult__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Ingestion_Programmatic_ExtractorBlockItem__"></a> ExtractorBlocksResult\(IReadOnlyList<ExtractorBlockItem\>\)

```csharp
public ExtractorBlocksResult(IReadOnlyList<ExtractorBlockItem> Items)
```

#### Parameters

`Items` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ExtractorBlockItem](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ExtractorBlockItem.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ExtractorBlocksResult_Items"></a> Items

```csharp
public IReadOnlyList<ExtractorBlockItem> Items { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ExtractorBlockItem](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ExtractorBlockItem.md)\>

