# <a id="DndMcpAICsharpFun_Features_Admin_Books_BookActionMap"></a> Class BookActionMap

Namespace: [DndMcpAICsharpFun.Features.Admin.Books](DndMcpAICsharpFun.Features.Admin.Books.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public static class BookActionMap
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookActionMap](DndMcpAICsharpFun.Features.Admin.Books.BookActionMap.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookActionMap_From_DndMcpAICsharpFun_Features_Ingestion_IngestionWorkType_"></a> From\(IngestionWorkType\)

The one place an ingestion queue work type is mapped to the admin action it represents.

```csharp
public static BookAction From(IngestionWorkType type)
```

#### Parameters

`type` [IngestionWorkType](DndMcpAICsharpFun.Features.Ingestion.IngestionWorkType.md)

#### Returns

 [BookAction](DndMcpAICsharpFun.Domain.BookAction.md)

