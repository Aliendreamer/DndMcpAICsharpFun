# <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfBlock"></a> Class PdfBlock

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Pdf](DndMcpAICsharpFun.Features.Ingestion.Pdf.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record PdfBlock : IEquatable<PdfBlock>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PdfBlock](DndMcpAICsharpFun.Features.Ingestion.Pdf.PdfBlock.md)

#### Implements

[IEquatable<PdfBlock\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfBlock__ctor_System_String_System_Int32_System_Int32_"></a> PdfBlock\(string, int, int\)

```csharp
public PdfBlock(string Text, int PageNumber, int Order)
```

#### Parameters

`Text` [string](https://learn.microsoft.com/dotnet/api/system.string)

`PageNumber` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Order` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfBlock_Order"></a> Order

```csharp
public int Order { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfBlock_PageNumber"></a> PageNumber

```csharp
public int PageNumber { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfBlock_Text"></a> Text

```csharp
public string Text { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

