# <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ExtractorResult"></a> Class ExtractorResult

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Programmatic](DndMcpAICsharpFun.Features.Ingestion.Programmatic.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record ExtractorResult : IEquatable<ExtractorResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ExtractorResult](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ExtractorResult.md)

#### Implements

[IEquatable<ExtractorResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ExtractorResult__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Ingestion_Programmatic_ExtractedEntity__System_Text_Json_JsonElement_"></a> ExtractorResult\(IReadOnlyList<ExtractedEntity\>, JsonElement\)

```csharp
public ExtractorResult(IReadOnlyList<ExtractedEntity> Entities, JsonElement Report)
```

#### Parameters

`Entities` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ExtractedEntity](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ExtractedEntity.md)\>

`Report` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ExtractorResult_Entities"></a> Entities

```csharp
public IReadOnlyList<ExtractedEntity> Entities { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ExtractedEntity](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ExtractedEntity.md)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ExtractorResult_Report"></a> Report

```csharp
public JsonElement Report { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

