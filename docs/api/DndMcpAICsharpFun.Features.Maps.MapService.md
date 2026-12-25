# <a id="DndMcpAICsharpFun_Features_Maps_MapService"></a> Class MapService

Namespace: [DndMcpAICsharpFun.Features.Maps](DndMcpAICsharpFun.Features.Maps.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class MapService : IMapService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MapService](DndMcpAICsharpFun.Features.Maps.MapService.md)

#### Implements

[IMapService](DndMcpAICsharpFun.Features.Maps.IMapService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Maps_MapService__ctor_DndMcpAICsharpFun_Features_Maps_IMapImageStore_DndMcpAICsharpFun_Features_Maps_MapImages_DndMcpAICsharpFun_Features_Maps_MapLibraryRepository_DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionContext_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Maps_MapService__"></a> MapService\(IMapImageStore, MapImages, MapLibraryRepository, DbSessionContext, ILogger<MapService\>\)

```csharp
public MapService(IMapImageStore store, MapImages images, MapLibraryRepository maps, DbSessionContext session, ILogger<MapService> log)
```

#### Parameters

`store` [IMapImageStore](DndMcpAICsharpFun.Features.Maps.IMapImageStore.md)

`images` [MapImages](DndMcpAICsharpFun.Features.Maps.MapImages.md)

`maps` [MapLibraryRepository](DndMcpAICsharpFun.Features.Maps.MapLibraryRepository.md)

`session` [DbSessionContext](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionContext.md)

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[MapService](DndMcpAICsharpFun.Features.Maps.MapService.md)\>

## Fields

### <a id="DndMcpAICsharpFun_Features_Maps_MapService_NotAllowed"></a> NotAllowed

```csharp
public const string NotAllowed = "You can't change these maps."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Maps_MapService_StoreDown"></a> StoreDown

```csharp
public const string StoreDown = "Maps are not available right now. Try again later."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Maps_MapService_StorageConfigured"></a> StorageConfigured

```csharp
public bool StorageConfigured { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="DndMcpAICsharpFun_Features_Maps_MapService_DeleteAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> DeleteAsync\(long, long, CancellationToken\)

Deletes a map of the user's own, from every campaign too.

```csharp
public Task<bool> DeleteAsync(long userId, long mapId, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`mapId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Maps_MapService_KeepAsync_System_Int64_System_String_DndMcpAICsharpFun_Features_Maps_MapPicture_System_Threading_CancellationToken_"></a> KeepAsync\(long, string, MapPicture, CancellationToken\)

Saves a drawn picture; answers as `UploadAsync` does.

```csharp
public Task<string?> KeepAsync(long userId, string name, MapPicture picture, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`picture` [MapPicture](DndMcpAICsharpFun.Features.Maps.MapPicture.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

### <a id="DndMcpAICsharpFun_Features_Maps_MapService_UploadAsync_System_Int64_System_String_System_Byte___System_Threading_CancellationToken_"></a> UploadAsync\(long, string, byte\[\], CancellationToken\)

Null when the map was saved, else the sentence to show.

```csharp
public Task<string?> UploadAsync(long userId, string name, byte[] file, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`file` [byte](https://learn.microsoft.com/dotnet/api/system.byte)\[\]

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

### <a id="DndMcpAICsharpFun_Features_Maps_MapService_WhyNotAddAsync_System_Int64_System_Threading_CancellationToken_"></a> WhyNotAddAsync\(long, CancellationToken\)

Why this user cannot add a map now (the library is full), without asking for a name; null when they can.
Throws `LookOnlyException` in a look-only view.

```csharp
public Task<string?> WhyNotAddAsync(long userId, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

