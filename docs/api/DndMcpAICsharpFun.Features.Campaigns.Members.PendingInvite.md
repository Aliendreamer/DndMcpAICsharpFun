# <a id="DndMcpAICsharpFun_Features_Campaigns_Members_PendingInvite"></a> Class PendingInvite

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Members](DndMcpAICsharpFun.Features.Campaigns.Members.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record PendingInvite : IEquatable<PendingInvite>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PendingInvite](DndMcpAICsharpFun.Features.Campaigns.Members.PendingInvite.md)

#### Implements

[IEquatable<PendingInvite\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Members_PendingInvite__ctor_System_Int64_System_String_System_String_DndMcpAICsharpFun_Domain_CampaignRole_System_Boolean_System_DateTime_"></a> PendingInvite\(long, string, string, CampaignRole, bool, DateTime\)

```csharp
public PendingInvite(long CampaignId, string CampaignName, string OwnerUsername, CampaignRole Role, bool IsPublic, DateTime InvitedAt)
```

#### Parameters

`CampaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`CampaignName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`OwnerUsername` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Role` [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)

`IsPublic` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`InvitedAt` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Members_PendingInvite_CampaignId"></a> CampaignId

```csharp
public long CampaignId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Members_PendingInvite_CampaignName"></a> CampaignName

```csharp
public string CampaignName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Members_PendingInvite_InvitedAt"></a> InvitedAt

```csharp
public DateTime InvitedAt { get; init; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Members_PendingInvite_IsPublic"></a> IsPublic

```csharp
public bool IsPublic { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Members_PendingInvite_OwnerUsername"></a> OwnerUsername

```csharp
public string OwnerUsername { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Members_PendingInvite_Role"></a> Role

```csharp
public CampaignRole Role { get; init; }
```

#### Property Value

 [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)

