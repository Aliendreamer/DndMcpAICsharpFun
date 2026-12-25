# <a id="DndMcpAICsharpFun_Features_Live_ILiveAccessCheck"></a> Interface ILiveAccessCheck

Namespace: [DndMcpAICsharpFun.Features.Live](DndMcpAICsharpFun.Features.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

"May this user see this campaign right now?", asked for the connection's own user. Throws when it cannot tell.

```csharp
public interface ILiveAccessCheck
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Live_ILiveAccessCheck_CanSeeAsync_System_Int64_System_Boolean_System_Int64_System_Threading_CancellationToken_"></a> CanSeeAsync\(long, bool, long, CancellationToken\)

```csharp
Task<bool> CanSeeAsync(long userId, bool isAdmin, long campaignId, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`isAdmin` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

