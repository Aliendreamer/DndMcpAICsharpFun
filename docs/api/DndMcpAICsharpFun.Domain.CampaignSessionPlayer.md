# <a id="DndMcpAICsharpFun_Domain_CampaignSessionPlayer"></a> Class CampaignSessionPlayer

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

Who plays in a session. Read by the campaign's members and admins; written by database functions only.

```csharp
public sealed class CampaignSessionPlayer
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CampaignSessionPlayer](DndMcpAICsharpFun.Domain.CampaignSessionPlayer.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Domain_CampaignSessionPlayer_CampaignId"></a> CampaignId

```csharp
public long CampaignId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Domain_CampaignSessionPlayer_SessionId"></a> SessionId

```csharp
public long SessionId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Domain_CampaignSessionPlayer_State"></a> State

```csharp
public AttendanceState State { get; set; }
```

#### Property Value

 [AttendanceState](DndMcpAICsharpFun.Domain.AttendanceState.md)

### <a id="DndMcpAICsharpFun_Domain_CampaignSessionPlayer_UpdatedAt"></a> UpdatedAt

```csharp
public DateTime UpdatedAt { get; set; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

### <a id="DndMcpAICsharpFun_Domain_CampaignSessionPlayer_UserId"></a> UserId

```csharp
public long UserId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

