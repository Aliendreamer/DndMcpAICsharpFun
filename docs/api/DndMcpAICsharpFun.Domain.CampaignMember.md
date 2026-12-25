# <a id="DndMcpAICsharpFun_Domain_CampaignMember"></a> Class CampaignMember

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

A user's membership of a campaign. The campaign creator holds the single Owner row.

```csharp
public sealed class CampaignMember
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CampaignMember](DndMcpAICsharpFun.Domain.CampaignMember.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Domain_CampaignMember_CampaignId"></a> CampaignId

```csharp
public long CampaignId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Domain_CampaignMember_HeroNeedsYes"></a> HeroNeedsYes

The player took their active hero out or deleted it, so the next one needs the DM's yes.

```csharp
public bool HeroNeedsYes { get; set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Domain_CampaignMember_InvitedAt"></a> InvitedAt

```csharp
public DateTime InvitedAt { get; set; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

### <a id="DndMcpAICsharpFun_Domain_CampaignMember_RespondedAt"></a> RespondedAt

```csharp
public DateTime? RespondedAt { get; set; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)?

### <a id="DndMcpAICsharpFun_Domain_CampaignMember_Role"></a> Role

```csharp
public CampaignRole Role { get; set; }
```

#### Property Value

 [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)

### <a id="DndMcpAICsharpFun_Domain_CampaignMember_Status"></a> Status

```csharp
public MembershipStatus Status { get; set; }
```

#### Property Value

 [MembershipStatus](DndMcpAICsharpFun.Domain.MembershipStatus.md)

### <a id="DndMcpAICsharpFun_Domain_CampaignMember_UserId"></a> UserId

```csharp
public long UserId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

