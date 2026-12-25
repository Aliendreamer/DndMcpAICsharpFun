# <a id="DndMcpAICsharpFun_Features_Maps_IMapService"></a> Interface IMapService

Namespace: [DndMcpAICsharpFun.Features.Maps](DndMcpAICsharpFun.Features.Maps.md)  
Assembly: DndMcpAICsharpFun.dll  

What the pages do to a user's library beyond the rows: everything that also touches the picture store.

```csharp
public interface IMapService
```

## Properties

### <a id="DndMcpAICsharpFun_Features_Maps_IMapService_StorageConfigured"></a> StorageConfigured

```csharp
bool StorageConfigured { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="DndMcpAICsharpFun_Features_Maps_IMapService_DeleteAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> DeleteAsync\(long, long, CancellationToken\)

Deletes a map of the user's own, from every campaign too.

```csharp
Task<bool> DeleteAsync(long userId, long mapId, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`mapId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Maps_IMapService_KeepAsync_System_Int64_System_String_DndMcpAICsharpFun_Features_Maps_MapPicture_System_Threading_CancellationToken_"></a> KeepAsync\(long, string, MapPicture, CancellationToken\)

Saves a drawn picture; answers as `UploadAsync` does.

```csharp
Task<string?> KeepAsync(long userId, string name, MapPicture picture, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`picture` [MapPicture](DndMcpAICsharpFun.Features.Maps.MapPicture.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

### <a id="DndMcpAICsharpFun_Features_Maps_IMapService_UploadAsync_System_Int64_System_String_System_Byte___System_Threading_CancellationToken_"></a> UploadAsync\(long, string, byte\[\], CancellationToken\)

Null when the map was saved, else the sentence to show.

```csharp
Task<string?> UploadAsync(long userId, string name, byte[] file, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`file` [byte](https://learn.microsoft.com/dotnet/api/system.byte)\[\]

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

### <a id="DndMcpAICsharpFun_Features_Maps_IMapService_WhyNotAddAsync_System_Int64_System_Threading_CancellationToken_"></a> WhyNotAddAsync\(long, CancellationToken\)

Why this user cannot add a map now (the library is full), without asking for a name; null when they can.
Throws `LookOnlyException` in a look-only view.

```csharp
Task<string?> WhyNotAddAsync(long userId, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

