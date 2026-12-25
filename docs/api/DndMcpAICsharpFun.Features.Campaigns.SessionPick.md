# <a id="DndMcpAICsharpFun_Features_Campaigns_SessionPick"></a> Class SessionPick

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

The session a saved text goes into (null = none), stored together with the text. Passing no pick leaves the session to
the database: the open one on adding, unchanged on editing.

```csharp
public sealed record SessionPick : IEquatable<SessionPick>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SessionPick](DndMcpAICsharpFun.Features.Campaigns.SessionPick.md)

#### Implements

[IEquatable<SessionPick\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_SessionPick__ctor_System_Nullable_System_Int64__"></a> SessionPick\(long?\)

The session a saved text goes into (null = none), stored together with the text. Passing no pick leaves the session to
the database: the open one on adding, unchanged on editing.

```csharp
public SessionPick(long? SessionId)
```

#### Parameters

`SessionId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_SessionPick_SessionId"></a> SessionId

```csharp
public long? SessionId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

