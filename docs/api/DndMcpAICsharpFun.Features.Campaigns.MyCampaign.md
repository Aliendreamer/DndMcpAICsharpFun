# <a id="DndMcpAICsharpFun_Features_Campaigns_MyCampaign"></a> Class MyCampaign

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

A campaign the user belongs to, with the role they hold in it and whether everyone signed in can read it.

```csharp
public sealed record MyCampaign : IEquatable<MyCampaign>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MyCampaign](DndMcpAICsharpFun.Features.Campaigns.MyCampaign.md)

#### Implements

[IEquatable<MyCampaign\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_MyCampaign__ctor_DndMcpAICsharpFun_Domain_CampaignSummary_DndMcpAICsharpFun_Domain_CampaignRole_System_Boolean_"></a> MyCampaign\(CampaignSummary, CampaignRole, bool\)

A campaign the user belongs to, with the role they hold in it and whether everyone signed in can read it.

```csharp
public MyCampaign(CampaignSummary Campaign, CampaignRole Role, bool IsPublic = false)
```

#### Parameters

`Campaign` [CampaignSummary](DndMcpAICsharpFun.Domain.CampaignSummary.md)

`Role` [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)

`IsPublic` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_MyCampaign_Campaign"></a> Campaign

```csharp
public CampaignSummary Campaign { get; init; }
```

#### Property Value

 [CampaignSummary](DndMcpAICsharpFun.Domain.CampaignSummary.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_MyCampaign_IsPublic"></a> IsPublic

```csharp
public bool IsPublic { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_MyCampaign_Role"></a> Role

```csharp
public CampaignRole Role { get; init; }
```

#### Property Value

 [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)

