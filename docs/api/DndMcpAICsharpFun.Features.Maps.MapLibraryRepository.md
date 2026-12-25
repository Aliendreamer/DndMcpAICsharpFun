# <a id="DndMcpAICsharpFun_Features_Maps_MapLibraryRepository"></a> Class MapLibraryRepository

Namespace: [DndMcpAICsharpFun.Features.Maps](DndMcpAICsharpFun.Features.Maps.md)  
Assembly: DndMcpAICsharpFun.dll  

The rows of a user's own maps. Row-level security lets others read a map that a campaign shows them, so every query
here also asks for the owner. A rename or a deletion is told to every campaign that uses the map.

```csharp
public sealed class MapLibraryRepository
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MapLibraryRepository](DndMcpAICsharpFun.Features.Maps.MapLibraryRepository.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Maps_MapLibraryRepository__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__System_TimeProvider_DndMcpAICsharpFun_Features_Live_ILiveAnnouncer_"></a> MapLibraryRepository\(IDbContextFactory<AppDbContext\>, TimeProvider, ILiveAnnouncer?\)

The rows of a user's own maps. Row-level security lets others read a map that a campaign shows them, so every query
here also asks for the owner. A rename or a deletion is told to every campaign that uses the map.

```csharp
public MapLibraryRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time, ILiveAnnouncer? live = null)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`live` [ILiveAnnouncer](DndMcpAICsharpFun.Features.Live.ILiveAnnouncer.md)?

## Fields

### <a id="DndMcpAICsharpFun_Features_Maps_MapLibraryRepository_MaxPerUser"></a> MaxPerUser

```csharp
public const int MaxPerUser = 200
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Maps_MapLibraryRepository_NameMax"></a> NameMax

```csharp
public const int NameMax = 120
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Maps_MapLibraryRepository_NameMissing"></a> NameMissing

```csharp
public const string NameMissing = "Give the map a name."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Maps_MapLibraryRepository_NameTooLong"></a> NameTooLong

```csharp
public const string NameTooLong = "Keep the name to 120 characters."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Maps_MapLibraryRepository_PageSize"></a> PageSize

```csharp
public const int PageSize = 24
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Maps_MapLibraryRepository_TooMany"></a> TooMany

```csharp
public const string TooMany = "A library holds at most 200 maps. Delete one first."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Maps_MapLibraryRepository_AddAsync_System_Int64_DndMcpAICsharpFun_Features_Maps_NewMap_System_Threading_CancellationToken_"></a> AddAsync\(long, NewMap, CancellationToken\)

```csharp
public Task<AddMapResult> AddAsync(long userId, NewMap map, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`map` [NewMap](DndMcpAICsharpFun.Features.Maps.NewMap.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[AddMapResult](DndMcpAICsharpFun.Features.Maps.AddMapResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Maps_MapLibraryRepository_AllImageKeysAsync_System_Threading_CancellationToken_"></a> AllImageKeysAsync\(CancellationToken\)

The picture keys the rows name, for the cleanup of the store. Only in system mode.

```csharp
public Task<IReadOnlySet<Guid>> AllImageKeysAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[Guid](https://learn.microsoft.com/dotnet/api/system.guid)\>\>

### <a id="DndMcpAICsharpFun_Features_Maps_MapLibraryRepository_DeleteAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> DeleteAsync\(long, long, CancellationToken\)

Deletes the map and with it every link to it. The deleted map's picture key (its pictures are the caller's to
remove), or null when nothing was deleted.

```csharp
public Task<Guid?> DeleteAsync(long userId, long mapId, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`mapId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[Guid](https://learn.microsoft.com/dotnet/api/system.guid)?\>

### <a id="DndMcpAICsharpFun_Features_Maps_MapLibraryRepository_GetAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> GetAsync\(long, long, CancellationToken\)

The user's own map, or null.

```csharp
public Task<LibraryMap?> GetAsync(long userId, long mapId, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`mapId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[LibraryMap](DndMcpAICsharpFun.Domain.LibraryMap.md)?\>

### <a id="DndMcpAICsharpFun_Features_Maps_MapLibraryRepository_HasRoomAsync_System_Int64_System_Threading_CancellationToken_"></a> HasRoomAsync\(long, CancellationToken\)

Whether another map fits, so a full library is told before its picture is stored. `AddAsync` checks
the limit again under a lock.

```csharp
public Task<bool> HasRoomAsync(long userId, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Maps_MapLibraryRepository_ImageKeyInUseAsync_System_Guid_System_Threading_CancellationToken_"></a> ImageKeyInUseAsync\(Guid, CancellationToken\)

Whether a row names this picture key. Only in system mode.

```csharp
public Task<bool> ImageKeyInUseAsync(Guid key, CancellationToken ct)
```

#### Parameters

`key` [Guid](https://learn.microsoft.com/dotnet/api/system.guid)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Maps_MapLibraryRepository_ListPageAsync_System_Int64_System_Nullable_System_Int64__System_Threading_CancellationToken_"></a> ListPageAsync\(long, long?, CancellationToken\)

```csharp
public Task<LibraryPage> ListPageAsync(long userId, long? beforeId, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`beforeId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[LibraryPage](DndMcpAICsharpFun.Features.Maps.LibraryPage.md)\>

### <a id="DndMcpAICsharpFun_Features_Maps_MapLibraryRepository_RenameAsync_System_Int64_System_Int64_System_String_System_Threading_CancellationToken_"></a> RenameAsync\(long, long, string, CancellationToken\)

```csharp
public Task<bool> RenameAsync(long userId, long mapId, string name, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`mapId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Maps_MapLibraryRepository_ValidateName_System_String_"></a> ValidateName\(string\)

The sentence telling what to fix, or null when the name is acceptable.

```csharp
public static string? ValidateName(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

