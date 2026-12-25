# <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignViewer"></a> Class CampaignViewer

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Access](DndMcpAICsharpFun.Features.Campaigns.Access.md)  
Assembly: DndMcpAICsharpFun.dll  

Who is asking: a campaign role (`Viewer` also stands for a public watcher; <code>null</code> for a
non-member of a private campaign) and whether the account holds the admin role.

```csharp
public sealed record CampaignViewer : IEquatable<CampaignViewer>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CampaignViewer](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignViewer.md)

#### Implements

[IEquatable<CampaignViewer\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignViewer__ctor_System_Nullable_DndMcpAICsharpFun_Domain_CampaignRole__System_Boolean_"></a> CampaignViewer\(CampaignRole?, bool\)

Who is asking: a campaign role (`Viewer` also stands for a public watcher; <code>null</code> for a
non-member of a private campaign) and whether the account holds the admin role.

```csharp
public CampaignViewer(CampaignRole? Role, bool IsAdmin)
```

#### Parameters

`Role` [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)?

`IsAdmin` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignViewer_IsAdmin"></a> IsAdmin

```csharp
public bool IsAdmin { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignViewer_Role"></a> Role

```csharp
public CampaignRole? Role { get; init; }
```

#### Property Value

 [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)?

