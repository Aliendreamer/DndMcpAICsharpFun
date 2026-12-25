# <a id="DndMcpAICsharpFun_Features_Ingestion_IngestionWorkItem"></a> Class IngestionWorkItem

Namespace: [DndMcpAICsharpFun.Features.Ingestion](DndMcpAICsharpFun.Features.Ingestion.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public record IngestionWorkItem : IEquatable<IngestionWorkItem>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[IngestionWorkItem](DndMcpAICsharpFun.Features.Ingestion.IngestionWorkItem.md)

#### Implements

[IEquatable<IngestionWorkItem\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_IngestionWorkItem__ctor_DndMcpAICsharpFun_Features_Ingestion_IngestionWorkType_System_Int32_"></a> IngestionWorkItem\(IngestionWorkType, int\)

```csharp
public IngestionWorkItem(IngestionWorkType Type, int BookId)
```

#### Parameters

`Type` [IngestionWorkType](DndMcpAICsharpFun.Features.Ingestion.IngestionWorkType.md)

`BookId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_IngestionWorkItem_BookId"></a> BookId

```csharp
public int BookId { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_IngestionWorkItem_Type"></a> Type

```csharp
public IngestionWorkType Type { get; init; }
```

#### Property Value

 [IngestionWorkType](DndMcpAICsharpFun.Features.Ingestion.IngestionWorkType.md)

