# <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_BookRecordPage"></a> Class BookRecordPage

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Tracking](DndMcpAICsharpFun.Features.Ingestion.Tracking.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record BookRecordPage : IEquatable<BookRecordPage>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookRecordPage](DndMcpAICsharpFun.Features.Ingestion.Tracking.BookRecordPage.md)

#### Implements

[IEquatable<BookRecordPage\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_BookRecordPage__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_IngestionRecord__System_Int32_"></a> BookRecordPage\(IReadOnlyList<IngestionRecord\>, int\)

```csharp
public BookRecordPage(IReadOnlyList<IngestionRecord> Items, int Total)
```

#### Parameters

`Items` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[IngestionRecord](DndMcpAICsharpFun.Domain.IngestionRecord.md)\>

`Total` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_BookRecordPage_Items"></a> Items

```csharp
public IReadOnlyList<IngestionRecord> Items { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[IngestionRecord](DndMcpAICsharpFun.Domain.IngestionRecord.md)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_BookRecordPage_Total"></a> Total

```csharp
public int Total { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

