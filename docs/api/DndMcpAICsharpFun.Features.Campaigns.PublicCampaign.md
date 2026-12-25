# <a id="DndMcpAICsharpFun_Features_Campaigns_PublicCampaign"></a> Class PublicCampaign

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

A public campaign the user may watch; an archived one stays listed, marked.

```csharp
public sealed record PublicCampaign : IEquatable<PublicCampaign>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PublicCampaign](DndMcpAICsharpFun.Features.Campaigns.PublicCampaign.md)

#### Implements

[IEquatable<PublicCampaign\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_PublicCampaign__ctor_DndMcpAICsharpFun_Domain_CampaignSummary_System_Boolean_"></a> PublicCampaign\(CampaignSummary, bool\)

A public campaign the user may watch; an archived one stays listed, marked.

```csharp
public PublicCampaign(CampaignSummary Campaign, bool IsArchived)
```

#### Parameters

`Campaign` [CampaignSummary](DndMcpAICsharpFun.Domain.CampaignSummary.md)

`IsArchived` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_PublicCampaign_Campaign"></a> Campaign

```csharp
public CampaignSummary Campaign { get; init; }
```

#### Property Value

 [CampaignSummary](DndMcpAICsharpFun.Domain.CampaignSummary.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_PublicCampaign_IsArchived"></a> IsArchived

```csharp
public bool IsArchived { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

