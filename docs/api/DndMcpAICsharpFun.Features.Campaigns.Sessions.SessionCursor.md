# <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionCursor"></a> Class SessionCursor

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Sessions](DndMcpAICsharpFun.Features.Campaigns.Sessions.md)  
Assembly: DndMcpAICsharpFun.dll  

Where the next page starts: after this start and id in the newest-first order.

```csharp
public sealed record SessionCursor : IEquatable<SessionCursor>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SessionCursor](DndMcpAICsharpFun.Features.Campaigns.Sessions.SessionCursor.md)

#### Implements

[IEquatable<SessionCursor\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionCursor__ctor_System_DateTime_System_Int64_"></a> SessionCursor\(DateTime, long\)

Where the next page starts: after this start and id in the newest-first order.

```csharp
public SessionCursor(DateTime StartedAt, long Id)
```

#### Parameters

`StartedAt` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

`Id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionCursor_Id"></a> Id

```csharp
public long Id { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_SessionCursor_StartedAt"></a> StartedAt

```csharp
public DateTime StartedAt { get; init; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

