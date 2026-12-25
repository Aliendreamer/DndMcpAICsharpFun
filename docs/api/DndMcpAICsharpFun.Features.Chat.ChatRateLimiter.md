# <a id="DndMcpAICsharpFun_Features_Chat_ChatRateLimiter"></a> Class ChatRateLimiter

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

Counts chat messages per user, so people who share a network address don't share a limit.

```csharp
public sealed class ChatRateLimiter
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ChatRateLimiter](DndMcpAICsharpFun.Features.Chat.ChatRateLimiter.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Chat_ChatRateLimiter__ctor_System_Int32_System_TimeProvider_"></a> ChatRateLimiter\(int, TimeProvider\)

Counts chat messages per user, so people who share a network address don't share a limit.

```csharp
public ChatRateLimiter(int messagesPerMinute, TimeProvider time)
```

#### Parameters

`messagesPerMinute` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_ChatRateLimiter_TryAcquire_System_Nullable_System_Int64__"></a> TryAcquire\(long?\)

```csharp
public bool TryAcquire(long? userId)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

