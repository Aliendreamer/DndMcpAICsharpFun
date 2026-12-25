# <a id="DndMcpAICsharpFun_Features_Live_LiveConnections"></a> Class LiveConnections

Namespace: [DndMcpAICsharpFun.Features.Live](DndMcpAICsharpFun.Features.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The open connections and their joined campaigns. The hub registers before it checks access.

```csharp
public sealed class LiveConnections
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LiveConnections](DndMcpAICsharpFun.Features.Live.LiveConnections.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Live_LiveConnections_MaxCampaignsPerConnection"></a> MaxCampaignsPerConnection

Most campaigns one connection may join.

```csharp
public const int MaxCampaignsPerConnection = 20
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Live_LiveConnections_Add_DndMcpAICsharpFun_Features_Live_LiveConnection_"></a> Add\(LiveConnection\)

```csharp
public void Add(LiveConnection connection)
```

#### Parameters

`connection` [LiveConnection](DndMcpAICsharpFun.Features.Live.LiveConnection.md)

### <a id="DndMcpAICsharpFun_Features_Live_LiveConnections_All"></a> All\(\)

```csharp
public IReadOnlyList<LiveConnection> All()
```

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[LiveConnection](DndMcpAICsharpFun.Features.Live.LiveConnection.md)\>

### <a id="DndMcpAICsharpFun_Features_Live_LiveConnections_CampaignGroup_System_Int64_"></a> CampaignGroup\(long\)

```csharp
public static string CampaignGroup(long campaignId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Live_LiveConnections_Get_System_String_"></a> Get\(string\)

```csharp
public LiveConnection? Get(string connectionId)
```

#### Parameters

`connectionId` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [LiveConnection](DndMcpAICsharpFun.Features.Live.LiveConnection.md)?

### <a id="DndMcpAICsharpFun_Features_Live_LiveConnections_In_System_Int64_"></a> In\(long\)

```csharp
public IReadOnlyList<LiveConnection> In(long campaignId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[LiveConnection](DndMcpAICsharpFun.Features.Live.LiveConnection.md)\>

### <a id="DndMcpAICsharpFun_Features_Live_LiveConnections_Remove_System_String_"></a> Remove\(string\)

```csharp
public void Remove(string connectionId)
```

#### Parameters

`connectionId` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Live_LiveConnections_UserGroup_System_Int64_"></a> UserGroup\(long\)

```csharp
public static string UserGroup(long userId)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

