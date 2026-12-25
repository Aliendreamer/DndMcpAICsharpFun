# <a id="DndMcpAICsharpFun_Features_Maps_S3MapImageStore"></a> Class S3MapImageStore

Namespace: [DndMcpAICsharpFun.Features.Maps](DndMcpAICsharpFun.Features.Maps.md)  
Assembly: DndMcpAICsharpFun.dll  

Map pictures in an S3-compatible store (SeaweedFS), as <code>{userId}/{imageKey}/full.webp</code> and <code>thumb.webp</code>.

```csharp
public sealed class S3MapImageStore : IMapImageStore, IDisposable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[S3MapImageStore](DndMcpAICsharpFun.Features.Maps.S3MapImageStore.md)

#### Implements

[IMapImageStore](DndMcpAICsharpFun.Features.Maps.IMapImageStore.md), 
[IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Maps_S3MapImageStore__ctor_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Maps_MapOptions__Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Maps_S3MapImageStore__"></a> S3MapImageStore\(IOptions<MapOptions\>, ILogger<S3MapImageStore\>\)

Map pictures in an S3-compatible store (SeaweedFS), as <code>{userId}/{imageKey}/full.webp</code> and <code>thumb.webp</code>.

```csharp
public S3MapImageStore(IOptions<MapOptions> options, ILogger<S3MapImageStore> log)
```

#### Parameters

`options` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[MapOptions](DndMcpAICsharpFun.Features.Maps.MapOptions.md)\>

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[S3MapImageStore](DndMcpAICsharpFun.Features.Maps.S3MapImageStore.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Maps_S3MapImageStore_IsConfigured"></a> IsConfigured

```csharp
public bool IsConfigured { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="DndMcpAICsharpFun_Features_Maps_S3MapImageStore_DeleteAsync_DndMcpAICsharpFun_Features_Maps_MapImageRef_System_Threading_CancellationToken_"></a> DeleteAsync\(MapImageRef, CancellationToken\)

Removes both sizes; a picture that is not there is fine.

```csharp
public Task DeleteAsync(MapImageRef image, CancellationToken ct)
```

#### Parameters

`image` [MapImageRef](DndMcpAICsharpFun.Features.Maps.MapImageRef.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Maps_S3MapImageStore_Dispose"></a> Dispose\(\)

Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.

```csharp
public void Dispose()
```

### <a id="DndMcpAICsharpFun_Features_Maps_S3MapImageStore_ListAsync_System_Threading_CancellationToken_"></a> ListAsync\(CancellationToken\)

One entry for each map with a stored picture; objects with other names are skipped.

```csharp
public IAsyncEnumerable<StoredMapImage> ListAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [IAsyncEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.iasyncenumerable\-1)<[StoredMapImage](DndMcpAICsharpFun.Features.Maps.StoredMapImage.md)\>

### <a id="DndMcpAICsharpFun_Features_Maps_S3MapImageStore_OpenAsync_DndMcpAICsharpFun_Features_Maps_MapImageRef_DndMcpAICsharpFun_Features_Maps_MapImageSize_System_Threading_CancellationToken_"></a> OpenAsync\(MapImageRef, MapImageSize, CancellationToken\)

Null when the picture is not there.

```csharp
public Task<Stream?> OpenAsync(MapImageRef image, MapImageSize size, CancellationToken ct)
```

#### Parameters

`image` [MapImageRef](DndMcpAICsharpFun.Features.Maps.MapImageRef.md)

`size` [MapImageSize](DndMcpAICsharpFun.Features.Maps.MapImageSize.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[Stream](https://learn.microsoft.com/dotnet/api/system.io.stream)?\>

### <a id="DndMcpAICsharpFun_Features_Maps_S3MapImageStore_SaveAsync_DndMcpAICsharpFun_Features_Maps_MapImageRef_DndMcpAICsharpFun_Features_Maps_MapPicture_System_Threading_CancellationToken_"></a> SaveAsync\(MapImageRef, MapPicture, CancellationToken\)

```csharp
public Task SaveAsync(MapImageRef image, MapPicture picture, CancellationToken ct)
```

#### Parameters

`image` [MapImageRef](DndMcpAICsharpFun.Features.Maps.MapImageRef.md)

`picture` [MapPicture](DndMcpAICsharpFun.Features.Maps.MapPicture.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

