# <a id="DndMcpAICsharpFun_Features_Maps_MapEndpoints"></a> Class MapEndpoints

Namespace: [DndMcpAICsharpFun.Features.Maps](DndMcpAICsharpFun.Features.Maps.md)  
Assembly: DndMcpAICsharpFun.dll  

The signed-in routes behind every map picture: a map in the caller's own library, and a map a campaign has.

```csharp
public static class MapEndpoints
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MapEndpoints](DndMcpAICsharpFun.Features.Maps.MapEndpoints.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Maps_MapEndpoints_ImageUrl_System_Int64_System_Int64_DndMcpAICsharpFun_Features_Maps_MapImageSize_"></a> ImageUrl\(long, long, MapImageSize\)

```csharp
public static string ImageUrl(long campaignId, long mapId, MapImageSize size)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`mapId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`size` [MapImageSize](DndMcpAICsharpFun.Features.Maps.MapImageSize.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Maps_MapEndpoints_LibraryImageUrl_System_Int64_DndMcpAICsharpFun_Features_Maps_MapImageSize_"></a> LibraryImageUrl\(long, MapImageSize\)

```csharp
public static string LibraryImageUrl(long mapId, MapImageSize size)
```

#### Parameters

`mapId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`size` [MapImageSize](DndMcpAICsharpFun.Features.Maps.MapImageSize.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

