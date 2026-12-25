# <a id="DndMcpAICsharpFun_Features_Chat_RecentHistory"></a> Class RecentHistory

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

The end of a conversation; <code class="paramref">OlderUserTurns</code> are the user's own among the older ones.

```csharp
public sealed record RecentHistory : IEquatable<RecentHistory>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RecentHistory](DndMcpAICsharpFun.Features.Chat.RecentHistory.md)

#### Implements

[IEquatable<RecentHistory\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Chat_RecentHistory__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_ChatTurn__System_Int32_System_Int32_"></a> RecentHistory\(IReadOnlyList<ChatTurn\>, int, int\)

The end of a conversation; <code class="paramref">OlderUserTurns</code> are the user's own among the older ones.

```csharp
public RecentHistory(IReadOnlyList<ChatTurn> Turns, int Older, int OlderUserTurns)
```

#### Parameters

`Turns` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ChatTurn](DndMcpAICsharpFun.Domain.ChatTurn.md)\>

`Older` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`OlderUserTurns` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Chat_RecentHistory_Older"></a> Older

```csharp
public int Older { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Chat_RecentHistory_OlderUserTurns"></a> OlderUserTurns

```csharp
public int OlderUserTurns { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Chat_RecentHistory_Turns"></a> Turns

```csharp
public IReadOnlyList<ChatTurn> Turns { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ChatTurn](DndMcpAICsharpFun.Domain.ChatTurn.md)\>

