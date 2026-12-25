# <a id="DndMcpAICsharpFun_Features_Auth_UserStatusCache"></a> Class UserStatusCache

Namespace: [DndMcpAICsharpFun.Features.Auth](DndMcpAICsharpFun.Features.Auth.md)  
Assembly: DndMcpAICsharpFun.dll  

Answers "is user N active?" for the per-request checks (cookie, circuits, MCP) over a one-minute cache.
A missing user counts as not active. Status changes made through this process call `Evict`.

```csharp
public class UserStatusCache
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[UserStatusCache](DndMcpAICsharpFun.Features.Auth.UserStatusCache.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Auth_UserStatusCache__ctor_DndMcpAICsharpFun_Features_Auth_UserRepository_ZiggyCreatures_Caching_Fusion_IFusionCache_"></a> UserStatusCache\(UserRepository, IFusionCache\)

Answers "is user N active?" for the per-request checks (cookie, circuits, MCP) over a one-minute cache.
A missing user counts as not active. Status changes made through this process call `Evict`.

```csharp
public UserStatusCache(UserRepository users, IFusionCache cache)
```

#### Parameters

`users` [UserRepository](DndMcpAICsharpFun.Features.Auth.UserRepository.md)

`cache` IFusionCache

## Fields

### <a id="DndMcpAICsharpFun_Features_Auth_UserStatusCache_CacheName"></a> CacheName

```csharp
public const string CacheName = "user-status"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Auth_UserStatusCache_Evict_System_Int64_"></a> Evict\(long\)

```csharp
public void Evict(long userId)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Auth_UserStatusCache_IsActiveAsync_System_Int64_System_Threading_CancellationToken_"></a> IsActiveAsync\(long, CancellationToken\)

```csharp
public virtual Task<bool> IsActiveAsync(long userId, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

