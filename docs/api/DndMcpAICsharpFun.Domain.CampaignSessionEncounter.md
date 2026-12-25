# <a id="DndMcpAICsharpFun_Domain_CampaignSessionEncounter"></a> Class CampaignSessionEncounter

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

An encounter of the campaign's list used in a session; it can come back in several. Seen by the Owner and Co-DMs only.

```csharp
public sealed class CampaignSessionEncounter
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CampaignSessionEncounter](DndMcpAICsharpFun.Domain.CampaignSessionEncounter.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Domain_CampaignSessionEncounter_AddedAt"></a> AddedAt

```csharp
public DateTime AddedAt { get; set; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

### <a id="DndMcpAICsharpFun_Domain_CampaignSessionEncounter_CampaignEncounterId"></a> CampaignEncounterId

```csharp
public long CampaignEncounterId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Domain_CampaignSessionEncounter_CampaignId"></a> CampaignId

The campaign of both: the database refuses a pair from two campaigns.

```csharp
public long CampaignId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Domain_CampaignSessionEncounter_SessionId"></a> SessionId

```csharp
public long SessionId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

