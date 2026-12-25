# <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfStructureItem"></a> Class PdfStructureItem

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Pdf](DndMcpAICsharpFun.Features.Ingestion.Pdf.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record PdfStructureItem : IEquatable<PdfStructureItem>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PdfStructureItem](DndMcpAICsharpFun.Features.Ingestion.Pdf.PdfStructureItem.md)

#### Implements

[IEquatable<PdfStructureItem\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfStructureItem__ctor_System_String_System_String_System_Int32_System_Nullable_System_Int32__"></a> PdfStructureItem\(string, string, int, int?\)

```csharp
public PdfStructureItem(string Type, string Text, int PageNumber, int? Level)
```

#### Parameters

`Type` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Text` [string](https://learn.microsoft.com/dotnet/api/system.string)

`PageNumber` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Level` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfStructureItem_Level"></a> Level

```csharp
public int? Level { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfStructureItem_PageNumber"></a> PageNumber

```csharp
public int PageNumber { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfStructureItem_Text"></a> Text

```csharp
public string Text { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfStructureItem_Type"></a> Type

```csharp
public string Type { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

