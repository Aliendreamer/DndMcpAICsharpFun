# <a id="DndMcpAICsharpFun_Features_Ingestion_Extraction_TocCategoryMap"></a> Class TocCategoryMap

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Extraction](DndMcpAICsharpFun.Features.Ingestion.Extraction.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class TocCategoryMap
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[TocCategoryMap](DndMcpAICsharpFun.Features.Ingestion.Extraction.TocCategoryMap.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Extraction_TocCategoryMap__ctor_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Domain_TocSectionEntry__"></a> TocCategoryMap\(IEnumerable<TocSectionEntry\>\)

```csharp
public TocCategoryMap(IEnumerable<TocSectionEntry> entries)
```

#### Parameters

`entries` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[TocSectionEntry](DndMcpAICsharpFun.Domain.TocSectionEntry.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_Extraction_TocCategoryMap_IsEmpty"></a> IsEmpty

```csharp
public bool IsEmpty { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_Extraction_TocCategoryMap_GetCategory_System_Int32_"></a> GetCategory\(int\)

```csharp
public ContentCategory? GetCategory(int pageNumber)
```

#### Parameters

`pageNumber` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [ContentCategory](DndMcpAICsharpFun.Domain.ContentCategory.md)?

### <a id="DndMcpAICsharpFun_Features_Ingestion_Extraction_TocCategoryMap_GetEntry_System_Int32_"></a> GetEntry\(int\)

```csharp
public TocSectionEntry? GetEntry(int pageNumber)
```

#### Parameters

`pageNumber` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [TocSectionEntry](DndMcpAICsharpFun.Domain.TocSectionEntry.md)?

