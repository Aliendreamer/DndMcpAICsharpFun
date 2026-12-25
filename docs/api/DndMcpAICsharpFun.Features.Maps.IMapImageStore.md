# <a id="DndMcpAICsharpFun_Features_Maps_IMapImageStore"></a> Interface IMapImageStore

Namespace: [DndMcpAICsharpFun.Features.Maps](DndMcpAICsharpFun.Features.Maps.md)  
Assembly: DndMcpAICsharpFun.dll  

Keeps map pictures. Every call but `IsConfigured` can throw `MapStoreUnavailableException`.

```csharp
public interface IMapImageStore
```

## Properties

### <a id="DndMcpAICsharpFun_Features_Maps_IMapImageStore_IsConfigured"></a> IsConfigured

```csharp
bool IsConfigured { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="DndMcpAICsharpFun_Features_Maps_IMapImageStore_DeleteAsync_DndMcpAICsharpFun_Features_Maps_MapImageRef_System_Threading_CancellationToken_"></a> DeleteAsync\(MapImageRef, CancellationToken\)

Removes both sizes; a picture that is not there is fine.

```csharp
Task DeleteAsync(MapImageRef image, CancellationToken ct)
```

#### Parameters

`image` [MapImageRef](DndMcpAICsharpFun.Features.Maps.MapImageRef.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Maps_IMapImageStore_ListAsync_System_Threading_CancellationToken_"></a> ListAsync\(CancellationToken\)

One entry for each map with a stored picture; objects with other names are skipped.

```csharp
IAsyncEnumerable<StoredMapImage> ListAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [IAsyncEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.iasyncenumerable\-1)<[StoredMapImage](DndMcpAICsharpFun.Features.Maps.StoredMapImage.md)\>

### <a id="DndMcpAICsharpFun_Features_Maps_IMapImageStore_OpenAsync_DndMcpAICsharpFun_Features_Maps_MapImageRef_DndMcpAICsharpFun_Features_Maps_MapImageSize_System_Threading_CancellationToken_"></a> OpenAsync\(MapImageRef, MapImageSize, CancellationToken\)

Null when the picture is not there.

```csharp
Task<Stream?> OpenAsync(MapImageRef image, MapImageSize size, CancellationToken ct)
```

#### Parameters

`image` [MapImageRef](DndMcpAICsharpFun.Features.Maps.MapImageRef.md)

`size` [MapImageSize](DndMcpAICsharpFun.Features.Maps.MapImageSize.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[Stream](https://learn.microsoft.com/dotnet/api/system.io.stream)?\>

### <a id="DndMcpAICsharpFun_Features_Maps_IMapImageStore_SaveAsync_DndMcpAICsharpFun_Features_Maps_MapImageRef_DndMcpAICsharpFun_Features_Maps_MapPicture_System_Threading_CancellationToken_"></a> SaveAsync\(MapImageRef, MapPicture, CancellationToken\)

```csharp
Task SaveAsync(MapImageRef image, MapPicture picture, CancellationToken ct)
```

#### Parameters

`image` [MapImageRef](DndMcpAICsharpFun.Features.Maps.MapImageRef.md)

`picture` [MapPicture](DndMcpAICsharpFun.Features.Maps.MapPicture.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

