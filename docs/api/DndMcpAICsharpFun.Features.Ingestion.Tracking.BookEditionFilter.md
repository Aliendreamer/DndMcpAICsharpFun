# <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_BookEditionFilter"></a> Class BookEditionFilter

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Tracking](DndMcpAICsharpFun.Features.Ingestion.Tracking.md)  
Assembly: DndMcpAICsharpFun.dll  

Reads the <code>edition</code> filter: "2014", "2024" or an enum name such as "Edition2024"; empty means no filter.

```csharp
public static class BookEditionFilter
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookEditionFilter](DndMcpAICsharpFun.Features.Ingestion.Tracking.BookEditionFilter.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_BookEditionFilter_ToQueryValue_System_Nullable_DndMcpAICsharpFun_Domain_DndVersion__"></a> ToQueryValue\(DndVersion?\)

The short form used in the page URL and the edition selector ("2014"), or empty for no filter.

```csharp
public static string ToQueryValue(DndVersion? edition)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)?

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_BookEditionFilter_TryParse_System_String_System_Nullable_DndMcpAICsharpFun_Domain_DndVersion___"></a> TryParse\(string?, out DndVersion?\)

```csharp
public static bool TryParse(string? text, out DndVersion? edition)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

