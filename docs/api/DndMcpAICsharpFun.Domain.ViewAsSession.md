# <a id="DndMcpAICsharpFun_Domain_ViewAsSession"></a> Class ViewAsSession

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

One look-only view of the app as another user: who looked (`AdminUserId`), whom (`TargetUserId`),
when, and how it ended. An open row (no `EndedAt`) past the time limit counts as ended by the time limit.
The viewed user reads only their latest date through SQL functions, never this row.

```csharp
public sealed class ViewAsSession
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ViewAsSession](DndMcpAICsharpFun.Domain.ViewAsSession.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Domain_ViewAsSession_AdminUserId"></a> AdminUserId

```csharp
public long AdminUserId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Domain_ViewAsSession_EndReason"></a> EndReason

```csharp
public ViewEndReason? EndReason { get; set; }
```

#### Property Value

 [ViewEndReason](DndMcpAICsharpFun.Domain.ViewEndReason.md)?

### <a id="DndMcpAICsharpFun_Domain_ViewAsSession_EndedAt"></a> EndedAt

```csharp
public DateTimeOffset? EndedAt { get; set; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

### <a id="DndMcpAICsharpFun_Domain_ViewAsSession_Id"></a> Id

```csharp
public long Id { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Domain_ViewAsSession_NoticeDismissedAt"></a> NoticeDismissedAt

```csharp
public DateTimeOffset? NoticeDismissedAt { get; set; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

### <a id="DndMcpAICsharpFun_Domain_ViewAsSession_StartedAt"></a> StartedAt

```csharp
public DateTimeOffset StartedAt { get; set; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

### <a id="DndMcpAICsharpFun_Domain_ViewAsSession_TargetUserId"></a> TargetUserId

```csharp
public long TargetUserId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

