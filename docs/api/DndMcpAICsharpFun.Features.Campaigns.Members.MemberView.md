# <a id="DndMcpAICsharpFun_Features_Campaigns_Members_MemberView"></a> Class MemberView

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Members](DndMcpAICsharpFun.Features.Campaigns.Members.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record MemberView : IEquatable<MemberView>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MemberView](DndMcpAICsharpFun.Features.Campaigns.Members.MemberView.md)

#### Implements

[IEquatable<MemberView\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Members_MemberView__ctor_System_Int64_System_String_DndMcpAICsharpFun_Domain_CampaignRole_DndMcpAICsharpFun_Domain_MembershipStatus_"></a> MemberView\(long, string, CampaignRole, MembershipStatus\)

```csharp
public MemberView(long UserId, string Username, CampaignRole Role, MembershipStatus Status)
```

#### Parameters

`UserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Username` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Role` [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)

`Status` [MembershipStatus](DndMcpAICsharpFun.Domain.MembershipStatus.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Members_MemberView_Role"></a> Role

```csharp
public CampaignRole Role { get; init; }
```

#### Property Value

 [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Members_MemberView_Status"></a> Status

```csharp
public MembershipStatus Status { get; init; }
```

#### Property Value

 [MembershipStatus](DndMcpAICsharpFun.Domain.MembershipStatus.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Members_MemberView_UserId"></a> UserId

```csharp
public long UserId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Members_MemberView_Username"></a> Username

```csharp
public string Username { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

